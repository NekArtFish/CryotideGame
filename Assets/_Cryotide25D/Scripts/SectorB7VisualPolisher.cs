using UnityEngine;

/// <summary>
/// Визуальный полировщик SECTOR B7 строго в каноне This War of Mine:
/// суровый бетон в разрезе, приглушённая палитра и защита 3D-Киры при переходе из убежища.
/// </summary>
public class SectorB7VisualPolisher : MonoBehaviour
{
    void Awake() => ApplyArcticAtmosphere();
    void Start() => ApplyArcticAtmosphere();

    public void ApplyArcticAtmosphere()
    {
        // При переходе с базы гарантируем, что активна именно наша 3D-Кира, а не капсула-заглушка
        Transform kira = transform.Find("Kira_Expedition");
        if (kira != null && !kira.gameObject.activeSelf)
            kira.gameObject.SetActive(true);

        foreach (var dl in FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (dl.type == LightType.Directional) dl.intensity = 0.08f;

        if (Camera.main != null)
        {
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = new Color(0.035f, 0.038f, 0.042f);
        }

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.055f, 0.062f, 0.070f);
        RenderSettings.fogDensity = 0.014f;

        Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

        Material cutSectionWall = new Material(lit) { color = new Color(0.06f, 0.065f, 0.072f) };
        cutSectionWall.SetFloat("_Smoothness", 0.12f);

        Material concreteFloor = new Material(lit) { color = new Color(0.18f, 0.19f, 0.21f) };
        concreteFloor.SetFloat("_Metallic", 0.08f); concreteFloor.SetFloat("_Smoothness", 0.32f);

        Material rustedSteel = new Material(lit) { color = new Color(0.22f, 0.20f, 0.19f) };
        rustedSteel.SetFloat("_Metallic", 0.55f); rustedSteel.SetFloat("_Smoothness", 0.35f);

        Material exitSteel = new Material(lit) { color = new Color(0.24f, 0.34f, 0.38f) };
        exitSteel.SetFloat("_Metallic", 0.6f); exitSteel.SetFloat("_Smoothness", 0.45f);

        Material bulkheadIron = new Material(lit) { color = new Color(0.32f, 0.24f, 0.18f) };
        bulkheadIron.SetFloat("_Metallic", 0.65f); bulkheadIron.SetFloat("_Smoothness", 0.38f);

        Material frostIcicle = new Material(lit) { color = new Color(0.48f, 0.56f, 0.62f) };
        frostIcicle.SetFloat("_Smoothness", 0.72f);

        foreach (var r in GetComponentsInChildren<Renderer>(true))
        {
            if (r is LineRenderer) continue;

            string n = r.gameObject.name;
            if (n.Contains("Floor") || n.Contains("Stairs")) r.material = concreteFloor;
            else if (n.Contains("Wall") || n.Contains("Ceiling") || n.Contains("BackWall")) r.material = cutSectionWall;
            else if (n.Contains("Cover") || n.Contains("Tripwire")) r.material = rustedSteel;
            else if (n.Contains("Exit_Airlock") || n.Contains("Exit_Submersible")) r.material = exitSteel;
            else if (n.Contains("Bulkhead") || n.Contains("Terminal")) r.material = bulkheadIron;
        }

        foreach (var l in GetComponentsInChildren<Light>(true))
        {
            string n = l.gameObject.name;
            if (n.Contains("Entry")) { l.color = new Color(0.68f, 0.78f, 0.86f); l.intensity = 9.5f; l.range = 15f; }
            else if (n.Contains("Mid")) { l.color = new Color(0.75f, 0.42f, 0.32f); l.intensity = 6.5f; l.range = 13f; }
            else if (n.Contains("Upper")) { l.color = new Color(0.86f, 0.72f, 0.52f); l.intensity = 10f; l.range = 16f; }
            else if (n.Contains("AltExit")) { l.color = new Color(0.62f, 0.76f, 0.74f); l.intensity = 9f; l.range = 14f; }
        }

        if (Application.isPlaying && transform.Find("Arctic_Icicle") == null)
        {
            for (float x = -11f; 31f >= x; x += 2.8f)
            {
                if (x > 6.8f && 11.2f > x) continue;
                CreateIcicle(new Vector3(x, 3.45f, -0.88f), frostIcicle);
                CreateIcicle(new Vector3(x + 1.1f, 7.82f, -0.88f), frostIcicle);
            }
        }
    }

    private void CreateIcicle(Vector3 pos, Material mat)
    {
        GameObject spike = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        spike.name = "Arctic_Icicle";
        spike.transform.SetParent(transform);
        spike.transform.position = pos;
        spike.transform.localScale = new Vector3(0.04f, Random.Range(0.12f, 0.26f), 0.04f);
        Destroy(spike.GetComponent<Collider>());
        spike.GetComponent<Renderer>().material = mat;
    }
}
