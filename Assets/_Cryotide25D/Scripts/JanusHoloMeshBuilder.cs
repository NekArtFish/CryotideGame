using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Собирает голограмму ледника «Янус» по референсу: тёмный скальный хребет, светящаяся бездна и сетка в границах стола.
/// </summary>
public static class JanusHoloMeshBuilder
{
    public static GameObject Build(Vector3 worldCenter, JanusHoloTable.ExpeditionNode[] nodes, out Transform[] markers, out Transform turntable)
    {
        GameObject holoRoot = new GameObject("Janus_3D_Hologram");
        holoRoot.transform.position = worldCenter;

        GameObject turnObj = new GameObject("Holo_Turntable");
        turnObj.transform.SetParent(holoRoot.transform);
        turnObj.transform.localPosition = Vector3.zero;
        turntable = turnObj.transform;

        Shader litShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Shader unlit = Shader.Find("Sprites/Default");

        GameObject modelPrefab = FindGlacierModel();
        if (modelPrefab != null)
        {
            GameObject glacierObj = Object.Instantiate(modelPrefab, turntable);
            glacierObj.name = "Hunyuan_Glacier_3D";
            glacierObj.transform.localPosition = new Vector3(0f, -0.02f, 0f);
            glacierObj.transform.localRotation = Quaternion.Euler(0f, 22f, 0f);

            Bounds b = CalculateBounds(glacierObj);
            float maxSide = Mathf.Max(b.size.x, b.size.z, 0.01f);
            float fitScale = 1.44f / maxSide;
            glacierObj.transform.localScale = new Vector3(fitScale, fitScale * 0.78f, fitScale);

            // Тёмный арктический гранит со снежным отблеском (как на 6-м референсе, без белого «корыта»)
            Material rockMat = new Material(litShader);
            rockMat.color = new Color(0.18f, 0.25f, 0.32f);
            rockMat.SetFloat("_Metallic", 0.15f);
            rockMat.SetFloat("_Smoothness", 0.35f);

            foreach (var r in glacierObj.GetComponentsInChildren<Renderer>())
                r.material = rockMat;
        }

        // Тонкая светящаяся голо-сетка строго в пределах крышки стола (±0.72 м)
        Material gridMat = new Material(unlit) { color = new Color(0.15f, 0.85f, 1f, 0.28f) };
        for (int g = -4; 4 >= g; g++)
        {
            float offset = g * 0.17f;
            MakeLine(turntable, new Vector3(-0.70f, 0.02f, offset), new Vector3(0.70f, 0.02f, offset), 0.003f, gridMat);
            MakeLine(turntable, new Vector3(offset, 0.02f, -0.42f), new Vector3(offset, 0.02f, 0.42f), 0.003f, gridMat);
        }

        // Светящееся подводное ущелье внутри каньона
        GameObject abyssWater = GameObject.CreatePrimitive(PrimitiveType.Cube);
        abyssWater.transform.SetParent(turntable);
        abyssWater.transform.localPosition = new Vector3(0f, 0.04f, -0.02f);
        abyssWater.transform.localScale = new Vector3(0.75f, 0.01f, 0.45f);
        Object.Destroy(abyssWater.GetComponent<Collider>());
        abyssWater.GetComponent<Renderer>().material = new Material(unlit) { color = new Color(0.05f, 0.72f, 0.95f, 0.45f) };

        GameObject abyssLightObj = new GameObject("Abyssal_Rift_Glow");
        abyssLightObj.transform.SetParent(turntable);
        abyssLightObj.transform.localPosition = new Vector3(0f, 0.08f, -0.02f);
        Light riftLight = abyssLightObj.AddComponent<Light>();
        riftLight.type = LightType.Point;
        riftLight.color = new Color(0.08f, 0.88f, 1f);
        riftLight.range = 0.95f;
        riftLight.intensity = 2.2f;
        riftLight.shadows = LightShadows.None;

        markers = new Transform[nodes.Length];
        Material routeMat = new Material(unlit) { color = new Color(1f, 0.58f, 0.10f, 0.98f) };

        for (int i = 0; nodes.Length > i; i++)
        {
            Vector3 nodePos = new Vector3(nodes[i].LocalPos.x, 0.12f, nodes[i].LocalPos.z);
            GameObject pin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pin.transform.SetParent(turntable);
            pin.transform.localPosition = nodePos + Vector3.up * 0.08f;
            Object.Destroy(pin.GetComponent<Collider>());
            pin.GetComponent<Renderer>().material = new Material(unlit);
            markers[i] = pin.transform;

            if (nodes.Length - 1 > i)
            {
                Vector3 p1 = nodePos;
                Vector3 p2 = new Vector3(nodes[i + 1].LocalPos.x, 0.12f, nodes[i + 1].LocalPos.z);
                MakeLine(turntable, p1, p2, 0.010f, routeMat);
            }
        }

        return holoRoot;
    }

    private static void MakeLine(Transform parent, Vector3 p1, Vector3 p2, float thickness, Material mat)
    {
        GameObject seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
        seg.transform.SetParent(parent);
        seg.transform.localPosition = (p1 + p2) * 0.5f;
        seg.transform.localRotation = Quaternion.LookRotation(p2 - p1);
        seg.transform.localScale = new Vector3(thickness, thickness, Vector3.Distance(p1, p2));
        Object.Destroy(seg.GetComponent<Collider>());
        seg.GetComponent<Renderer>().material = mat;
    }

    private static Bounds CalculateBounds(GameObject obj)
    {
        var rends = obj.GetComponentsInChildren<Renderer>();
        if (rends.Length == 0) return new Bounds(Vector3.zero, Vector3.one);
        Bounds b = rends[0].bounds;
        for (int i = 1; rends.Length > i; i++) b.Encapsulate(rends[i].bounds);
        return b;
    }

    private static GameObject FindGlacierModel()
    {
#if UNITY_EDITOR
        string[] guids = AssetDatabase.FindAssets("GlacierModel t:Model");
        if (guids.Length > 0)
            return AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guids[0]));
#endif
        return null;
    }
}
