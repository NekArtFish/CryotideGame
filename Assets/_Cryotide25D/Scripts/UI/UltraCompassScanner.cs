using UnityEngine;

/// <summary>
/// Модуль «Ультра-компас» [TAB]: управляет плавной расширяющейся волной 3D-сканера визора.
/// </summary>
public class UltraCompassScanner : MonoBehaviour
{
    public float scanDuration = 7.5f;
    public float waveExpandSeconds = 3.2f;
    public float scanCooldown = 9.0f;

    public static float ActiveTimer { get; private set; }
    public static float CooldownTimer { get; private set; }
    public static float WaveProgress01 { get; private set; }
    public static float Fade01 { get; private set; }

    private float _rawExpand01;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        ActiveTimer = 0f;
        CooldownTimer = 0f;
        WaveProgress01 = 0f;
        Fade01 = 0f;
    }

    void Update()
    {
        if (ActiveTimer > 0f)
        {
            ActiveTimer -= Time.deltaTime;
            _rawExpand01 = Mathf.Clamp01(_rawExpand01 + Time.deltaTime / Mathf.Max(0.2f, waveExpandSeconds));
            // Плавный киношный разгон и мягкое замедление фронта волны на краю радиуса
            WaveProgress01 = 1f - Mathf.Pow(1f - _rawExpand01, 2.2f);
            Fade01 = Mathf.Clamp01(ActiveTimer / 2.2f);
        }
        else
        {
            _rawExpand01 = 0f;
            WaveProgress01 = 0f;
            Fade01 = 0f;
        }

        if (CooldownTimer > 0f) CooldownTimer -= Time.deltaTime;

        if (CooldownTimer <= 0f && Input.GetKeyDown(KeyCode.Tab))
        {
            ActiveTimer = scanDuration;
            CooldownTimer = scanCooldown;
            _rawExpand01 = 0.01f;
            WaveProgress01 = 0.01f;
            Fade01 = 1f;
        }
    }
}
