using UnityEngine;

public class ThalassaBowOpticsModule : MonoBehaviour
{
    private Transform bowRoot;
    private LineRenderer limbCurve, stringFlow;
    private readonly LineRenderer[] camBeams = new LineRenderer[3];
    private readonly LineRenderer[] opticRings = new LineRenderer[3];
    private readonly Transform[] camPods = new Transform[3];
    private Material cyanMat, goldMat, limbMat;

    private Camera _scopeCam;
    private RenderTexture _scopeRT;
    private bool _showScopePip;
    private float _aimDistMeters;
    private GUIStyle _hudStyle;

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

        _scopeRT = new RenderTexture(256, 160, 16);
        var scObj = new GameObject("Thalassa_ScopePiPCam");
        scObj.transform.SetParent(bowRoot, false);
        _scopeCam = scObj.AddComponent<Camera>();
        _scopeCam.targetTexture = _scopeRT;
        _scopeCam.fieldOfView = 10.5f;
        _scopeCam.clearFlags = CameraClearFlags.SolidColor;
        _scopeCam.backgroundColor = new Color(0.02f, 0.03f, 0.05f, 1f);
        _scopeCam.enabled = false;

        HideOptics();
    }

    public void UpdateOptics(Vector3 origin, Vector3 targetWorld, float ratio)
    {
        if (bowRoot == null) return;
        bowRoot.gameObject.SetActive(true);
        Vector3 toTarget = targetWorld - origin;
        _aimDistMeters = toTarget.magnitude;
        float aimDist = Mathf.Clamp(_aimDistMeters, 3.5f, 14.0f);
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

        _showScopePip = (_aimDistMeters > 9.5f || CameraFollow25D.IsFocusBreathActive) && ratio > 0.15f;
        if (_scopeCam != null)
        {
            _scopeCam.enabled = _showScopePip;
            if (_showScopePip)
            {
                Vector3 focusPt = origin + dir * Mathf.Min(_aimDistMeters, 22f);
                _scopeCam.transform.position = new Vector3(focusPt.x, focusPt.y, -7.5f);
                _scopeCam.transform.rotation = Quaternion.identity;
            }
        }

    }

    public void HideOptics()
    {
        _showScopePip = false;
        if (_scopeCam != null) _scopeCam.enabled = false;
        if (bowRoot != null) bowRoot.gameObject.SetActive(false);
    }

    void OnGUI()
    {
        if (!_showScopePip || _scopeRT == null) return;
        _hudStyle ??= new GUIStyle(GUI.skin.label) { fontSize = 10, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
        _hudStyle.normal.textColor = new Color(0.96f, 0.72f, 0.18f);

        Rect box = new(Screen.width - 236f, 58f, 220f, 138f);
        GUI.color = new Color(0.96f, 0.56f, 0.08f, 0.85f);
        GUI.DrawTexture(new Rect(box.x - 1.5f, box.y - 1.5f, box.width + 3f, box.height + 3f), Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.DrawTexture(box, _scopeRT, ScaleMode.StretchToFill, false);

        // Перекрестие внутри PiP-окна визора
        float cx = box.center.x, cy = box.center.y;
        GUI.color = new Color(0.14f, 0.90f, 1f, 0.85f);
        GUI.DrawTexture(new Rect(cx - 14f, cy - 0.5f, 28f, 1f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(cx - 0.5f, cy - 14f, 1f, 28f), Texture2D.whiteTexture);
        GUI.color = new Color(0.02f, 0.04f, 0.06f, 0.88f);
        GUI.DrawTexture(new Rect(box.x, box.y, box.width, 18f), Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(box.x + 6f, box.y, box.width - 12f, 18f), $"ОПТИКА «ТАЛАССЫ» 4X | {_aimDistMeters:F1} М", _hudStyle);

    }

    void OnDestroy() { if (_scopeRT != null) _scopeRT.Release(); }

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
