
using UnityEngine;
using UnityEngine.UI;

public class PlayerStamina : MonoBehaviour
{
    [Header("Stamina")]
    public float maxStamina = 100f;
    public float currentStamina = 100f;

    [Header("Stamina Settings")]
    public float drainRate = 20f;
    public float recoveryRate = 15f;

    [Header("Threshold")]
    public float slowThreshold = 30f;
    public float recoveryThreshold = 25f;

    [Header("UI")]
    [SerializeField] private Image staminaBar;

    public bool IsExhausted { get; private set; }

    private bool isRunning;

    private void Start()
    {
        currentStamina = Mathf.Clamp(
            currentStamina, 0f, maxStamina
        );

        UpdateStaminaUI();
    }

    private void Update()
    {
        if (isRunning && !IsExhausted)
        {
            currentStamina -= drainRate * Time.deltaTime;
        }
        else
        {
            currentStamina += recoveryRate * Time.deltaTime;
        }

        currentStamina = Mathf.Clamp(
            currentStamina, 0f, maxStamina
        );

        // Cập nhật UI
        UpdateStaminaUI();

        // Kiệt sức
        if (currentStamina <= 0f)
        {
            IsExhausted = true;
        }

        // Hồi phục đủ thể lực
        if (IsExhausted && currentStamina >= recoveryThreshold)
        {
            IsExhausted = false;
        }
    }

    private void UpdateStaminaUI()
    {
        if (staminaBar != null && maxStamina > 0f)
        {
            staminaBar.fillAmount = currentStamina / maxStamina;
        }
    }

    public void SetRunning(bool value)
    {
        isRunning = value && !IsExhausted;
    }

    public float GetRunSpeed(float runSpeed, float exhaustedSpeed)
    {
        if (currentStamina >= slowThreshold)
        {
            return runSpeed;
        }

        float ratio = currentStamina / slowThreshold;

        return Mathf.Lerp(exhaustedSpeed, runSpeed, ratio);
    }
}
