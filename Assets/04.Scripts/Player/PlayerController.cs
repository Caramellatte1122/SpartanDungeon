using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[DisallowMultipleComponent]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0f)] private float walkSpeed = 4.5f;
    [SerializeField, Range(1f, 3f)] private float runMultiplier = 1.5f;
    [SerializeField, Min(0f)] private float jumpForce = 5f;
    [SerializeField] private LayerMask groundLayerMask;
    [SerializeField, Min(0.05f)] private float groundCheckDistance = 0.1f;
    [SerializeField, Min(0.1f)] private float groundCheckRadius = 0.2f;

    public event Action<bool> OnMovingStateChanged;

    [Header("Look")]
    [SerializeField] private Transform cameraContainer;
    [SerializeField] private float minXLook = -65f;
    [SerializeField] private float maxXLook = 65f;
    [SerializeField, Min(0.01f)] private float lookSensitivity = 0.15f;

    private bool _isRunning;
    private Vector2 _moveInput;
    private Vector2 _lookInput;
    private float _camPitch;
    private bool _canLook = true;

    private Rigidbody _rb;

    public Action inventory; 

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void FixedUpdate() => Move();

    private void LateUpdate()
    {
        if (_canLook)
            CameraLook();
    }

    // InputSystem Callbacks
    public void OnLookInput(InputAction.CallbackContext ctx) => _lookInput = ctx.ReadValue<Vector2>();

    public void OnMoveInput(InputAction.CallbackContext ctx)
    {
        _moveInput = ctx.phase == InputActionPhase.Canceled ? Vector2.zero : ctx.ReadValue<Vector2>();
    }

    public void OnJumpInput(InputAction.CallbackContext ctx)
    {
        if (ctx.phase == InputActionPhase.Started && IsGrounded())
        {
            _rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            CharacterManager.Instance?.Player?.Condition?.UseStamina(10);
        }
    }

    public void OnRunInput(InputAction.CallbackContext ctx)
    {
        if (ctx.phase == InputActionPhase.Performed && !_isRunning)
        {
            _isRunning = true;
            OnMovingStateChanged?.Invoke(true);
        }
        else if (ctx.phase == InputActionPhase.Canceled)
        {
            _isRunning = false;
            OnMovingStateChanged?.Invoke(false);
        }
    }

    private void Move()
    {
        float speed = _isRunning ? walkSpeed * runMultiplier : walkSpeed;
        Vector3 wishDir = (transform.forward * _moveInput.y) + (transform.right * _moveInput.x);
        Vector3 vel = wishDir * speed;
        vel.y = _rb.velocity.y;
        _rb.velocity = vel;
    }

    private void CameraLook()
    {
        _camPitch += _lookInput.y * lookSensitivity;
        _camPitch = Mathf.Clamp(_camPitch, minXLook, maxXLook);
        if (cameraContainer)
            cameraContainer.localEulerAngles = new Vector3(-_camPitch, 0f, 0f);
        transform.eulerAngles += new Vector3(0f, _lookInput.x * lookSensitivity, 0f);
    }

    private bool IsGrounded()
    {
        Vector3 origin = transform.position + Vector3.up * 0.01f;
        return Physics.CheckSphere(origin, groundCheckRadius, groundLayerMask, QueryTriggerInteraction.Ignore)
               || Physics.Raycast(origin, Vector3.down, groundCheckDistance, groundLayerMask, QueryTriggerInteraction.Ignore);
    }
}