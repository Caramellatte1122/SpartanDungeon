using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider))]
[DisallowMultipleComponent]
public class JumpPad : MonoBehaviour
{
    [Header("Jump Impulse")]
    [Tooltip("위로 가할 순간 힘의 크기")]
    [SerializeField, Min(0f)] private float upImpulse = 12f;

    [Tooltip("앞으로도 같은 크기의 힘을 주어 사선 발사(sqrt(2배 합성))")]
    [SerializeField] private bool forwardSameAsUp = true;

    [Tooltip("forwardSameAsUp이 꺼져있을 때, 패드의 전방 방향으로 추가로 밀어줄 힘")]
    [SerializeField] private float forwardImpulse = 0f;

    [Header("Pad Motion: 부드럽게")]
    [SerializeField] private Vector3 padMoveOffset = new Vector3(0f, 0.35f, 0f);
    [SerializeField, Min(0.01f)] private float riseDuration = 0.12f;
    [SerializeField, Min(0f)] private float holdUpTime = 0.08f;
    [SerializeField, Min(0.01f)] private float returnDuration = 0.35f;
    [SerializeField, Min(0f)] private float activateDelay = 0.02f;

    [Header("Safety")]
    [SerializeField, Min(0f)] private float hitCooldown = 0.05f;

    [Header("Visual")]
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private bool useColorChange = true;
    [SerializeField] private Color idleColor = Color.white;
    [SerializeField] private Color activeColor = Color.yellow;
    [SerializeField] private bool useEmission = true;
    [SerializeField, Range(0f, 5f)] private float emissionIntensity = 2f;

    private Vector3 _originalPos;
    private bool _isMoving;
    private float _lastHitTime;
    private MaterialPropertyBlock _mpb;

    private void Awake()
    {
        var col = GetComponent<Collider>();
        col.isTrigger = false;
        _originalPos = transform.position;
        if (targetRenderer == null)
            targetRenderer = GetComponentInChildren<Renderer>();
        if (targetRenderer != null)
        {
            _mpb = new MaterialPropertyBlock();
            if (useEmission)
            {
                var mat = targetRenderer.material;
                mat.EnableKeyword("_EMISSION");
            }
            SetPadVisual(false);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (Time.time - _lastHitTime < hitCooldown) return;
        _lastHitTime = Time.time;

        var rb = collision.rigidbody ?? collision.gameObject.GetComponent<Rigidbody>();
        if (rb == null || rb.isKinematic) return;

        float fwd = forwardSameAsUp ? upImpulse : forwardImpulse;
        Vector3 impulse = (transform.up * upImpulse) + (transform.forward * fwd);

        var v = rb.velocity;
        if (v.y < 0f) { v.y = 0f; rb.velocity = v; }
        rb.AddForce(impulse, ForceMode.Impulse);

        SetPadVisual(true);
        if (!_isMoving) StartCoroutine(MovePadOnce());
    }

    private IEnumerator MovePadOnce()
    {
        _isMoving = true;
        if (activateDelay > 0f) yield return new WaitForSeconds(activateDelay);

        Vector3 upTarget = _originalPos + padMoveOffset;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.0001f, riseDuration);
            transform.position = Vector3.Lerp(_originalPos, upTarget, t);
            yield return null;
        }

        if (holdUpTime > 0f) yield return new WaitForSeconds(holdUpTime);

        t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.0001f, returnDuration);
            transform.position = Vector3.Lerp(upTarget, _originalPos, t);
            yield return null;
        }

        transform.position = _originalPos;
        SetPadVisual(false);
        _isMoving = false;
    }

    private void SetPadVisual(bool active)
    {
        if (!useColorChange || targetRenderer == null) return;
        Color main = active ? activeColor : idleColor;
        Color emis = Color.black;
        if (useEmission)
            emis = main * Mathf.GammaToLinearSpace(emissionIntensity);

        targetRenderer.GetPropertyBlock(_mpb);
        _mpb.SetColor("_Color", main);
        _mpb.SetColor("_EmissionColor", emis);
        targetRenderer.SetPropertyBlock(_mpb);
    }
}