using System;
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class PlayerCondition : MonoBehaviour
{
    [SerializeField] public UICondition uiCondition;

    private Condition health => uiCondition ? uiCondition.health : null;
    private Condition stamina => uiCondition ? uiCondition.stamina : null;

    public event Action onTakeDamage;

    [Header("Stamina Draining system while running")]
    [SerializeField, Min(0f)] private float subtractRate = 10f;
    [SerializeField, Min(0.05f)] private float subtractInterval = 0.5f;

    private Coroutine _drainCoroutine;
    private bool _lockStamina;
    public bool IsStaminaLocked => _lockStamina;
    private Coroutine _staminaFreezeCoroutine;

    private void Update()
    {
        if (stamina != null)
            stamina.Add(stamina.Passive * Time.deltaTime);

        if (health != null && health.Current < 0f)
            Die();
    }

    public void Heal(float amount) => health?.Add(amount);

    public void UseStamina(float amount)
    {
        if (_lockStamina && amount > 0f) return;
        stamina?.Subtract(amount);
    }

    public void FreezeStamina(float duration)
    {
        if (_staminaFreezeCoroutine != null) StopCoroutine(_staminaFreezeCoroutine);
        _staminaFreezeCoroutine = StartCoroutine(FreezeStaminaCoroutine(duration));
    }

    private IEnumerator FreezeStaminaCoroutine(float duration)
    {
        _lockStamina = true;
        yield return new WaitForSeconds(duration);
        _lockStamina = false;
    }

    public void Bind(PlayerController controller)
    {
        if (controller == null) return;
        controller.OnMovingStateChanged += HandleRunningState;
    }

    private void HandleRunningState(bool isRunning)
    {
        if (isRunning)
        {
            if (_drainCoroutine == null)
                _drainCoroutine = StartCoroutine(DrainStaminaWhileRunning());
        }
        else if (_drainCoroutine != null)
        {
            StopCoroutine(_drainCoroutine);
            _drainCoroutine = null;
        }
    }

    private IEnumerator DrainStaminaWhileRunning()
    {
        while (true)
        {
            if (!_lockStamina)
            {
                UseStamina(subtractRate);
                if (stamina != null && stamina.Current <= 0f)
                {
                    _drainCoroutine = null;
                    yield break;
                }
            }
            yield return new WaitForSeconds(subtractInterval);
        }
    }

    public void Die()
    {
        Debug.Log("Player Dies");
    }
}