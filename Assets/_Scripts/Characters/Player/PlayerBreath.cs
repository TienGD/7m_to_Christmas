using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerBreath : MonoBehaviour
{
    [Header("Breath Settings")]
    [SerializeField] private float maxBreathDuration = 30f;
    [SerializeField] private float recoveryRate = 8f;

    [Header("UI")]
    [SerializeField] private Image breathBar;

    [Header("Debug View")]
    [SerializeField] private float currentHoldTime;
    [SerializeField] private bool isHoldingInput;
    [SerializeField] private bool isSuffocated;

    // Trả về tỷ lệ ngạt từ 0 (bình thường) đến 1 (đủ thời gian tối đa - chết)
    public event Action<float> OnBreathEffectChanged;
    public event Action OnSuffocated;

    public bool IsHoldingBreath
    {
        get { return isHoldingInput && !isSuffocated; }
    }

    public bool IsSuffocated
    {
        get { return isSuffocated; }
    }

    private void Awake()
    {
        currentHoldTime = 0f;
    }

    private void Start()
    {
        UpdateBreathUI();
        NotifyEffectChanged();
    }

    private void Update()
    {
        if (isSuffocated || maxBreathDuration <= 0f)
        {
            return;
        }

        float previousHoldTime = currentHoldTime;

        if (isHoldingInput)
        {
            currentHoldTime = Mathf.Min(maxBreathDuration, currentHoldTime + Time.deltaTime);
        }
        else if (currentHoldTime > 0f)
        {
            currentHoldTime = Mathf.Max(0f, currentHoldTime - recoveryRate * Time.deltaTime);
        }

        if (!Mathf.Approximately(currentHoldTime, previousHoldTime))
        {
            UpdateBreathUI();
            NotifyEffectChanged();
        }

        if (currentHoldTime >= maxBreathDuration)
        {
            isSuffocated = true;
            isHoldingInput = false;

            if (OnSuffocated != null)
            {
                OnSuffocated.Invoke();
            }
        }
    }

    public void SetHoldingBreath(bool isPressed)
    {
        if (isSuffocated)
        {
            isHoldingInput = false;
            return;
        }

        isHoldingInput = isPressed;
    }

    private void UpdateBreathUI()
    {
        if (breathBar != null && maxBreathDuration > 0f)
        {
            breathBar.fillAmount = currentHoldTime / maxBreathDuration;
        }
    }

    private void NotifyEffectChanged()
    {
        if (OnBreathEffectChanged == null || maxBreathDuration <= 0f)
        {
            return;
        }

        float suffocationRatio = currentHoldTime / maxBreathDuration;
        OnBreathEffectChanged.Invoke(Mathf.Clamp01(suffocationRatio));
    }
}
