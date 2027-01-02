using UnityEngine;

/// <summary>
/// Модуль 2.2: Визуализация лука «Сизигия» — прицельный луч, 3 кольца фокусировки + 4-й финальный маркер на кончике.
/// </summary>
public class BowAimVisualizer : MonoBehaviour
{
    private LineRenderer aimLine;
    private LineRenderer shotFlash;
    private LineRenderer[] focusRings = new LineRenderer[4];
    private float flashTimer;

    void Awake()
    {
        Shader unlit = Shader.Find("Sprites/Default");

        aimLine = CreateLine("Bow_AimLine", unlit, 0.045f, 0.045f);
        aimLine.enabled = false;

        shotFlash = CreateLine("Bow_ShotFlash", unlit, 0.14f, 0.08f);
        shotFlash.enabled = false;

        for (int i = 0; 4 > i; i++)
        {
            focusRings[i] = CreateLine($"Syzygy_Ring_{i}", unlit, 0.035f, 0.035f);
            focusRings[i].loop = true;
            focusRings[i].positionCount = 24;
            focusRings[i].enabled = false;
        }
    }

    private LineRenderer CreateLine(string objName, Shader shader, float wStart, float wEnd)
    {
        GameObject go = new GameObject(objName);
        go.transform.SetParent(transform);
        var lr = go.AddComponent<LineRenderer>();
        lr.material = new Material(shader);
        lr.startWidth = wStart;
        lr.endWidth = wEnd;
        return lr;
    }

    public void DrawAim(Vector3[] points, int count, float chargeRatio, bool hasTarget)
    {
        aimLine.enabled = true;
        aimLine.positionCount = count;
        Color col = (chargeRatio >= 0.85f || hasTarget) ? new Color(0.15f, 0.95f, 1f) : new Color(1f, 0.72f, 0.12f);
        aimLine.startColor = aimLine.endColor = col;

        for (int i = 0; count > i; i++) aimLine.SetPosition(i, points[i]);

        Vector3 segDir = (points[1] - points[0]).normalized;
        float[] steps = { 0.25f, 0.52f, 0.78f, 1.0f };

        for (int i = 0; 4 > i; i++)
        {
            bool isTip = (i == 3);
            Vector3 center = isTip ? points[count - 1] : Vector3.Lerp(points[0], points[1], steps[i]);
            float radius = isTip
                ? Mathf.Lerp(0.32f, 0.16f, chargeRatio)
                : Mathf.Lerp(0.50f, 0.08f, chargeRatio) * (1.15f - i * 0.2f);

            focusRings[i].enabled = true;
            focusRings[i].startColor = focusRings[i].endColor = isTip && hasTarget ? Color.red : col;

            // Последний кружок всегда смотрит прямо в камеру, чтобы его идеально было видно на цели!
            Quaternion rot = isTip ? Quaternion.identity : Quaternion.LookRotation(segDir);
            for (int s = 0; 24 > s; s++)
            {
                float a = (s / 24f) * Mathf.PI * 2f;
                Vector3 local = new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, 0f);
                focusRings[i].SetPosition(s, center + rot * local);
            }
        }
    }

    public void HideAim()
    {
        aimLine.enabled = false;
        for (int i = 0; 4 > i; i++) focusRings[i].enabled = false;
    }

    public void FlashShot(Vector3[] points, int count, bool isSyzygy)
    {
        shotFlash.enabled = true;
        shotFlash.positionCount = count;
        shotFlash.startColor = isSyzygy ? Color.cyan : Color.yellow;
        shotFlash.endColor = isSyzygy ? new Color(0.2f, 1f, 0.8f) : Color.white;
        for (int i = 0; count > i; i++) shotFlash.SetPosition(i, points[i]);
        flashTimer = 0.22f;
    }

    void Update()
    {
        if (flashTimer > 0f)
        {
            flashTimer -= Time.unscaledDeltaTime;
            if (0f >= flashTimer) shotFlash.enabled = false;
        }
    }
}
