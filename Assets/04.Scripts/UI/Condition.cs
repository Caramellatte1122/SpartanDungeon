using System;
using UnityEngine;
using UnityEngine.UI;

public class Condition : MonoBehaviour
{
    [SerializeField, Min(0f)] private float maxValue = 100f;
    [SerializeField, Min(0f)] private float startValue = 100f;
    [SerializeField, Min(0f)] private float passiveValue = 0f;
    [SerializeField] private Image uiBar;

    public float Current { get; private set; }
    public float Max => maxValue;
    public float Passive => passiveValue;

    public event Action<float, float> OnChanged; // (current, max)

    private void Awake()
    {
        Current = Mathf.Clamp(startValue, 0f, maxValue);
        RefreshUI();
    }

    public void Add(float amount) => Set(Current + amount);
    public void Subtract(float amount) => Set(Current - amount);

    public void Set(float value)
    {
        float prev = Current;
        Current = Mathf.Clamp(value, 0f, maxValue);
        if (!Mathf.Approximately(prev, Current))
        {
            OnChanged?.Invoke(Current, maxValue);
            RefreshUI();
        }
    }

    public float GetPercentage() => maxValue > 0f ? Current / maxValue : 0f;

    private void RefreshUI()
    {
        if (uiBar != null)
            uiBar.fillAmount = GetPercentage();
    }
}
