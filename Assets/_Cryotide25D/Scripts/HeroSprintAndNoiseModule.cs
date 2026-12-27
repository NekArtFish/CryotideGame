using UnityEngine;

/// <summary>
/// Модульный компонент спринта [Shift]: расход выносливости и визуальные круги шума при беге (TWoM).
/// </summary>
public class HeroSprintAndNoiseModule : MonoBehaviour
{
    public float Stamina { get; private set; } = 100f;
    public bool IsSprinting { get; private set; }
    public float NoiseRadius { get; private set; }

    private LineRenderer noiseRing;
    private HeroLocomotion25D loco;

    void Start()
    {
        loco = GetComponent<HeroLocomotion25D>();
        GameObject ringObj = new GameObject("Hero_SprintNoiseRing");
        ringObj.transform.SetParent(transform);
        ringObj.transform.localPosition = new Vector3(0f, 0.05f, 0f);
        noiseRing = ringObj.AddComponent<LineRenderer>();
        noiseRing.useWorldSpace = false; noiseRing.loop = true;
        noiseRing.startWidth = noiseRing.endWidth = 0.045f;
        noiseRing.material = new Material(Shader.Find("Sprites/Default"));
        noiseRing.positionCount = 24;
        noiseRing.enabled = false;
    }

    public float GetSpeedMultiplier(float inputX)
    {
        bool moving = Mathf.Abs(inputX) > 0.1f;
        bool wantSprint = moving && Input.GetKey(KeyCode.LeftShift) && loco != null && !loco.IsCrouching && !SectorParanoiaAndBodies.IsDraggingBody;

        if (wantSprint && Stamina > 2f)
        {
            IsSprinting = true;
            float weightFactor = StormAndWeightSystem.Instance != null ? (1f + StormAndWeightSystem.Instance.CurrentWeight * 0.04f) : 1f;
            Stamina = Mathf.Max(0f, Stamina - 28f * weightFactor * Time.deltaTime);
            NoiseRadius = 5.5f;
            DrawNoiseWave();
            return 1.42f;
        }

        IsSprinting = false;
        Stamina = Mathf.Min(100f, Stamina + 18f * Time.deltaTime);
        NoiseRadius = moving && (loco == null || !loco.IsCrouching) ? 1.8f : 0f;
        if (noiseRing != null) noiseRing.enabled = false;
        return 1f;
    }

    private void DrawNoiseWave()
    {
        if (noiseRing == null) return;
        noiseRing.enabled = true;
        float t = Mathf.Repeat(Time.time * 2.4f, 1f);
        float r = 0.4f + t * 2.4f;
        noiseRing.startColor = noiseRing.endColor = new Color(0.95f, 0.85f, 0.45f, (1f - t) * 0.65f);
        for (int i = 0; 24 > i; i++)
        {
            float a = i * Mathf.PI * 2f / 24f;
            noiseRing.SetPosition(i, new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r));
        }
    }
}

