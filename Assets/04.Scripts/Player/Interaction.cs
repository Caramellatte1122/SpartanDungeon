using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public class Interaction : MonoBehaviour
{
    [Header("General")]
    [SerializeField, Min(0.01f)] private float checkRate = 0.05f;
    [SerializeField, Min(0.1f)] private float maxCheckDistance = 3.5f;
    [SerializeField] private LayerMask layerMask;
    [SerializeField] private QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide;

    [Header("UI & Camera Alignment")]
    [SerializeField] private TextMeshProUGUI promptText;
    [SerializeField] private Camera cam;
    [SerializeField] private bool useCrosshairPosition = true;
    [SerializeField] private RectTransform crosshair;

    [Header("Raycast Settings")]
    [SerializeField] private bool useSphereCast = false;
    [SerializeField, Min(0f)] private float sphereRadius = 0.12f;

    private float _nextCheckTime;
    private GameObject _currentGO;
    private IInteractable _current;

    private void Start()
    {
        if (promptText) promptText.gameObject.SetActive(false);
        if (cam == null) cam = Camera.main;
    }

    private void Update()
    {
        if (Time.time < _nextCheckTime) return;

        _nextCheckTime = Time.time + checkRate;

        if (cam == null) return;

        Vector2 screenPoint;

        if (useCrosshairPosition && crosshair != null)
            screenPoint = RectTransformUtility.WorldToScreenPoint(null, crosshair.position);
        else
            screenPoint = cam.ViewportToScreenPoint(new Vector3(0.5f, 0.5f));

        Ray ray = cam.ScreenPointToRay(screenPoint);
        bool hitAny;
        RaycastHit hit;
        if (useSphereCast && sphereRadius > 0f)
            hitAny = Physics.SphereCast(ray, sphereRadius, out hit, maxCheckDistance, layerMask, triggerInteraction);
        else
            hitAny = Physics.Raycast(ray, out hit, maxCheckDistance, layerMask, triggerInteraction);

        if (hitAny)
        {
            if (hit.collider.gameObject != _currentGO)
            {
                _currentGO = hit.collider.gameObject;
                _current = hit.collider.GetComponent<IInteractable>();
                UpdatePrompt();
            }
        }
        else
            ClearPrompt();

#if UNITY_EDITOR
        Debug.DrawRay(ray.origin, ray.direction * maxCheckDistance, hitAny ? Color.green : Color.red, checkRate);
#endif
    }

    private void UpdatePrompt()
    {
        if (!promptText || _current == null)
        {
            ClearPrompt();
            return;
        }

        string prompt = _current.GetInteractPrompt();
        if (string.IsNullOrEmpty(prompt)) { ClearPrompt(); return; }
        promptText.text = prompt;
        promptText.gameObject.SetActive(true);
    }

    private void ClearPrompt()
    {
        _currentGO = null;
        _current = null;
        if (promptText) promptText.gameObject.SetActive(false);
    }

    public void OnInteractInput(InputAction.CallbackContext ctx)
    {
        if (ctx.phase == InputActionPhase.Started && _current != null)
        {
            _current.OnInteract();
            ClearPrompt();
        }
    }
}