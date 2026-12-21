using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class BreathScreenEffect : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerBreath playerBreath;
    [SerializeField] private Volume globalVolume;

    [Header("Blur Settings (Depth Of Field - Gaussian)")]
    [Tooltip("Khoảng cách từ Camera (Z = -10) tới mặt phẳng game 2D (Z = 0).")]
    [SerializeField] private float cameraToSceneDistance = 10f;
    [Range(0.5f, 1.5f)]
    [SerializeField] private float maxBlurRadius = 1.5f;

    [Header("Vignette Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float maxVignetteIntensity = 0.65f;

    [Header("Response Curve (Trục X: tiến độ ngạt 0..1 | Trục Y: độ mờ 0..1)")]
    [SerializeField]
    private AnimationCurve effectCurve = new AnimationCurve(
        new Keyframe(0f, 0f),
        new Keyframe(0.35f, 0.05f),
        new Keyframe(0.75f, 0.45f),
        new Keyframe(1f, 1f)
    );

    private DepthOfField depthOfField;
    private Vignette vignette;

    private void Awake()
    {
        if (globalVolume == null)
        {
            globalVolume = GetComponent<Volume>();
        }

        if (globalVolume == null || globalVolume.profile == null)
        {
            Debug.LogError("BreathScreenEffect thiếu Global Volume hoặc Volume Profile!", this);
            return;
        }

        globalVolume.profile.TryGet(out depthOfField);
        globalVolume.profile.TryGet(out vignette);

        if (depthOfField == null)
        {
            Debug.LogWarning("Volume Profile chưa có Depth Of Field!", this);
        }

        if (vignette == null)
        {
            Debug.LogWarning("Volume Profile chưa có Vignette!", this);
        }

        ApplyEffect(0f);
    }

    private void OnEnable()
    {
        if (playerBreath != null)
        {
            playerBreath.OnBreathEffectChanged += HandleBreathEffectChanged;
        }
    }

    private void OnDisable()
    {
        if (playerBreath != null)
        {
            playerBreath.OnBreathEffectChanged -= HandleBreathEffectChanged;
        }
    }

    private void HandleBreathEffectChanged(float suffocationRatio)
    {
        float curveValue = effectCurve.Evaluate(Mathf.Clamp01(suffocationRatio));
        ApplyEffect(curveValue);
    }

    private void ApplyEffect(float intensity)
    {
        bool hasEffect = intensity > 0.001f;

        if (depthOfField != null)
        {
            depthOfField.active = hasEffect;

            if (hasEffect)
            {
                depthOfField.mode.value = DepthOfFieldMode.Gaussian;
                depthOfField.gaussianStart.value = Mathf.Lerp(cameraToSceneDistance + 2f, 0f, intensity);
                depthOfField.gaussianEnd.value = Mathf.Lerp(cameraToSceneDistance + 8f, 0.5f, intensity);
                depthOfField.gaussianMaxRadius.value = Mathf.Lerp(0.5f, maxBlurRadius, intensity);
            }
        }

        if (vignette != null)
        {
            vignette.active = hasEffect;
            vignette.intensity.value = Mathf.Lerp(0f, maxVignetteIntensity, intensity);
        }
    }
}