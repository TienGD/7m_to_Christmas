using UnityEngine;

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

    public bool IsExhausted { get; private set; }

    private bool isRunning;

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

        currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);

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