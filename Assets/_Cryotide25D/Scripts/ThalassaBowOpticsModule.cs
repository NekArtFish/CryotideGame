using UnityEngine;

/// <summary>
/// Дальний оптический туннель лука «Таласса»: 3 микрокамеры проецируют крупные сужающиеся кольца
/// на всю дистанцию прицела (2.2м -> 5.2м -> 8.5м) с тактическим приближением камеры при натяжении.
/// </summary>
public class ThalassaBowOpticsModule : MonoBehaviour
{
    private Transform bowRoot;
    private LineRenderer limbCurve, stringFlow;
    private readonly LineRenderer[] camBeams = new LineRenderer[3];
    private readonly LineRenderer[] opticRings = new LineRenderer[3];
    private readonly Transform[] camPods = new Transform[3];
    private Material cyanMat, goldMat, limbMat;
    private Camera mainCam;
    private float baseCamZ;
    private bool camCached;

    void Awake()
    {
        Shader unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default");
        cyanMat = new Material(unlit) { color = new Color(0.16f, 0.92f, 1.0f, 0.96f) };
        goldMat = new Material(unlit) { color = new Color(1.0f, 0.72f, 0.16f, 0.98f) };
        limbMat = new Material(unlit) { color = new Color(0.10f, 0.13f, 0.17f, 1f) };

        bowRoot = new GameObject("Thalassa_Bow3D").transform;
        bowRoot.SetParent(transform, false);

        limbCurve = CreateLine("Bow_CarbonLimbs", 16, 0.055f, 0.055f, limbMat);
        stringFlow = CreateLine("Bow_ThalassaString", 12, 0.024f, 0.024f, cyanMat);

        for (int i = 0; i < 3; i++)
        {
            bool isCenter = (i == 2);
            var pod = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            pod.name = $"Bow_MicroCam_{i}"; pod.transform.SetParent(bowRoot, false);
            pod.transform.localScale = Vector3.one * (isCenter ? 0.085f : 0.068f);
            Destroy(pod.GetComponent<Collider>());
            pod.GetComponent<Renderer>().sharedMaterial = isCenter ? goldMat : cyanMat;
            camPods[i] = pod.transform;

            camBeams[i] = CreateLine($"Bow_CamBeam_{i}", 2, 0.018f, 0.008f, isCenter ? goldMat : cyanMat);
            opticRings[i] = CreateLine($"Bow_OpticRing_{i}", 36, isCenter ? 0.032f : 0.024f, isCenter ? 0.032f : 0.024f, isCenter ? goldMat : cyanMat);
            opticRings[i].loop = true;
        }
        HideOptics();
    }

    public void UpdateOptics(Vector3 origin, Vector3 targetWorld, float ratio)
    {
        if (bowRoot == null) return;
        bowRoot.gameObject.SetActive(true);
        Vector3 toTarget = targetWorld - origin;
        float aimDist = Mathf.Clamp(toTarget.magnitude, 3.5f, 12.0f);
        Vector3 dir = toTarget.sqrMagnitude > 0.001f ? toTarget.normalized : transform.forward;
        Vector3 up = Vector3.Cross(dir, Vector3.forward).normalized;
        if (Vector3.Dot(up, Vector3.up) < 0f) up = -up;

        bowRoot.position = origin;
        float bend = 0.24f + ratio * 0.16f;
        Vector3 topTip = origin + up * 0.68f - dir * bend;
        Vector3 botTip = origin - up * 0.68f - dir * bend;
        Vector3 pullMid = origin - dir * (0.08f + ratio * 0.40f);

        for (int i = 0; i < 16; i++)
        {
            float t = i / 15f;
            limbCurve.SetPosition(i, (1f - t) * (1f - t) * topTip + 2f * (1f - t) * t * (origin + dir * 0.10f) + t * t * botTip);
        }

        float pulse = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * (6f + ratio * 18f));
        stringFlow.startColor = stringFlow.endColor = new Color(0.16f, 0.94f, 1f, Mathf.Lerp(0.4f, 1f, ratio) * pulse);
        for (int i = 0; i < 12; i++)
        {
            float t = i / 11f;
            stringFlow.SetPosition(i, (1f - t) * (1f - t) * topTip + 2f * (1f - t) * t * pullMid + t * t * botTip);
        }

        Vector3[] cams = { botTip + up * 0.06f, topTip - up * 0.06f, origin + dir * 0.08f };
        float focus = Mathf.Lerp(1.65f, 1.0f, ratio);
        float[] dists = { aimDist * 0.26f, aimDist * 0.62f, aimDist * 0.98f };
        float[] radii = { 0.62f * focus, 0.36f * focus, 0.16f * focus };

        for (int i = 0; i < 3; i++)
        {
            camPods[i].position = cams[i];
            Vector3 rc = origin + dir * dists[i];
            Vector3 edge = (i == 0) ? (rc - up * radii[i]) : (rc + up * radii[i]);
            camBeams[i].SetPosition(0, cams[i]);
            camBeams[i].SetPosition(1, edge);
            DrawTiltedRing(opticRings[i], rc, dir, radii[i]);
        }

        ApplyAimZoom(dir, ratio);
    }

    private void ApplyAimZoom(Vector3 dir, float ratio)
    {
        if (mainCam == null) mainCam = Camera.main;
        if (mainCam == null) return;
        Vector3 p = mainCam.transform.position;
        if (!camCached) { baseCamZ = p.z; camCached = true; }
        p.z = Mathf.Lerp(baseCamZ, baseCamZ + 3.4f, ratio);
        mainCam.transform.position = p + dir * (1.2f * Time.unscaledDeltaTime * ratio);
    }

    public void HideOptics()
    {
        if (bowRoot != null) bowRoot.gameObject.SetActive(false);
        if (camCached && mainCam != null) { Vector3 p = mainCam.transform.position; p.z = baseCamZ; mainCam.transform.position = p; camCached = false; }
    }

    private static void DrawTiltedRing(LineRenderer lr, Vector3 center, Vector3 forward, float radius)
    {
        Vector3 tiltedNormal = (forward + Vector3.back * 0.45f).normalized;
        Vector3 right = Vector3.Cross(Vector3.up, tiltedNormal).normalized;
        if (right.sqrMagnitude < 0.01f) right = Vector3.forward;
        Vector3 up = Vector3.Cross(tiltedNormal, right).normalized;
        for (int s = 0; s < 36; s++) { float a = (s / 36f) * Mathf.PI * 2f; lr.SetPosition(s, center + (right * Mathf.Cos(a) + up * Mathf.Sin(a)) * radius); }
    }

    private LineRenderer CreateLine(string objName, int count, float w0, float w1, Material mat)
    {
        var go = new GameObject(objName); go.transform.SetParent(bowRoot, false);
        var lr = go.AddComponent<LineRenderer>();
        lr.material = mat; lr.positionCount = count; lr.startWidth = w0; lr.endWidth = w1;
        lr.useWorldSpace = true; lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return lr;
    }
}
