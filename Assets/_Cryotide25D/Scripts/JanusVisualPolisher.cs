using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Визуальный полировщик стола «Янус»: ночной полумрак штаба, чистый аквариум глубин и URP Bloom.
/// </summary>
public class JanusVisualPolisher : MonoBehaviour
{
    private GameObject decorRoot;
    private GameObject hiddenRubble;
    private Color savedAmbient;
    private bool hasSavedAmbient;

    public void ApplyCinematicLook(Vector3 holoCenter)
    {
        var rubble = GameObject.Find("Rubble_Block_B1");
        if (rubble != null && rubble.activeSelf) { hiddenRubble = rubble; hiddenRubble.SetActive(false); }

        if (!hasSavedAmbient) { savedAmbient = RenderSettings.ambientLight; hasSavedAmbient = true; }
        RenderSettings.ambientLight = new Color(0.01f, 0.02f, 0.04f);

        var mover = FindFirstObjectByType<ShelterPlayerMover>();
        if (mover != null)
        {
            Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Material suitMat = new Material(lit) { color = new Color(0.05f, 0.07f, 0.10f) };
            suitMat.SetFloat("_Smoothness", 0.35f);
            foreach (var r in mover.GetComponentsInChildren<Renderer>()) r.material = suitMat;
        }

        if (Camera.main != null && Camera.main.TryGetComponent<UniversalAdditionalCameraData>(out var camData))
            camData.renderPostProcessing = true;

        transform.localScale = new Vector3(1.85f, 0.42f, 0.90f);
        transform.position = new Vector3(transform.position.x, 3.02f, transform.position.z);

        if (decorRoot != null) { decorRoot.SetActive(true); return; }

        decorRoot = new GameObject("Janus_Cinematic_Rig");
        SetupPostProcessingVolume(decorRoot.transform);

        Shader litShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material hullMat = new Material(litShader) { color = new Color(0.015f, 0.022f, 0.035f) };
        hullMat.SetFloat("_Metallic", 0.88f); hullMat.SetFloat("_Smoothness", 0.78f);
        if (TryGetComponent<Renderer>(out var mainRend)) mainRend.material = hullMat;

        // Тонкая неоновая рамка по дну аквариума (3.34f), чтобы переднее стекло было чистым!
        Material neonCyan = CreateGlowMat(new Color(0.10f, 0.78f, 1f), 1.45f);
        Vector3 botCenter = new Vector3(transform.position.x, 3.34f, transform.position.z);
        CreateWorldBox(decorRoot.transform, botCenter + new Vector3(0f, 0f, 0.42f), new Vector3(1.78f, 0.004f, 0.004f), neonCyan);
        CreateWorldBox(decorRoot.transform, botCenter + new Vector3(0f, 0f, -0.42f), new Vector3(1.78f, 0.004f, 0.004f), neonCyan);
        CreateWorldBox(decorRoot.transform, botCenter + new Vector3(0.89f, 0f, 0f), new Vector3(0.004f, 0.004f, 0.84f), neonCyan);
        CreateWorldBox(decorRoot.transform, botCenter + new Vector3(-0.89f, 0f, 0f), new Vector3(0.004f, 0.004f, 0.84f), neonCyan);

        Material darkSteel = new Material(litShader) { color = new Color(0.02f, 0.028f, 0.04f) };
        Material arcticSkyGlass = CreateGlowMat(new Color(0.02f, 0.06f, 0.11f), 0.35f);
        Material horizonGlow = CreateGlowMat(new Color(0.05f, 0.14f, 0.22f), 0.45f);
        Material amberBeacon = CreateGlowMat(new Color(1f, 0.48f, 0.06f), 2.4f);

        float wallZ = 1.34f, baseX = transform.position.x + 0.6f;
        CreateWorldBox(decorRoot.transform, new Vector3(baseX, 3.25f, wallZ), new Vector3(6.8f, 1.0f, 0.08f), darkSteel);
        CreateWorldBox(decorRoot.transform, new Vector3(baseX, 5.15f, wallZ), new Vector3(6.8f, 0.5f, 0.10f), darkSteel);

        for (int w = -2; 2 >= w; w++)
        {
            float wx = baseX + w * 1.15f;
            CreateWorldBox(decorRoot.transform, new Vector3(wx, 4.30f, wallZ), new Vector3(1.02f, 1.12f, 0.04f), arcticSkyGlass);
            CreateWorldBox(decorRoot.transform, new Vector3(wx, 3.92f, wallZ - 0.01f), new Vector3(1.02f, 0.24f, 0.04f), horizonGlow);
            CreateWorldBox(decorRoot.transform, new Vector3(wx - 0.56f, 4.30f, wallZ - 0.03f), new Vector3(0.12f, 1.25f, 0.12f), darkSteel);
            CreateWorldBox(decorRoot.transform, new Vector3(wx - 0.56f, 4.78f, wallZ - 0.09f), new Vector3(0.03f, 0.10f, 0.03f), amberBeacon);
        }

        GameObject rimObj = new GameObject("Janus_Holo_RimOnKira");
        rimObj.transform.SetParent(decorRoot.transform);
        rimObj.transform.position = holoCenter + new Vector3(0.1f, 0.45f, 0.1f);
        Light rim = rimObj.AddComponent<Light>();
        rim.type = LightType.Point; rim.color = new Color(0.18f, 0.85f, 1f); rim.range = 2.4f; rim.intensity = 1.6f; rim.shadows = LightShadows.None;
    }

    private void SetupPostProcessingVolume(Transform parent)
    {
        GameObject volObj = new GameObject("Janus_PostFX_Volume");
        volObj.transform.SetParent(parent);
        var vol = volObj.AddComponent<Volume>();
        vol.isGlobal = true; vol.priority = 50f;
        var profile = ScriptableObject.CreateInstance<VolumeProfile>();

        var bloom = profile.Add<Bloom>(true);
        bloom.threshold.Override(0.95f); bloom.intensity.Override(1.15f); bloom.scatter.Override(0.62f);

        var vignette = profile.Add<Vignette>(true);
        vignette.intensity.Override(0.42f); vignette.smoothness.Override(0.50f);

        var tone = profile.Add<Tonemapping>(true);
        tone.mode.Override(TonemappingMode.ACES);
        vol.profile = profile;
    }

    public static Material CreateGlowMat(Color baseCol, float emissionIntensity)
    {
        Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material m = new Material(lit) { color = baseCol };
        m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", baseCol * emissionIntensity);
        return m;
    }

    public void HideCinematicLook()
    {
        if (decorRoot != null) decorRoot.SetActive(false);
        if (hiddenRubble != null) { hiddenRubble.SetActive(true); hiddenRubble = null; }
        if (hasSavedAmbient) { RenderSettings.ambientLight = savedAmbient; hasSavedAmbient = false; }
    }

    private void CreateWorldBox(Transform parent, Vector3 worldPos, Vector3 worldScale, Material mat)
    {
        GameObject bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bar.transform.SetParent(parent); bar.transform.position = worldPos; bar.transform.localScale = worldScale;
        Destroy(bar.GetComponent<Collider>()); bar.GetComponent<Renderer>().material = mat;
    }
}
