using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Собирает вращающуюся 3D-голограмму ледника на столе «Янус»: тёмный базальт без пересвета и привязанные маяки.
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
            glacierObj.transform.localPosition = new Vector3(0f, 0.14f, 0f);
            glacierObj.transform.localRotation = Quaternion.Euler(0f, 35f, 0f);

            Bounds b = CalculateBounds(glacierObj);
            float maxSide = Mathf.Max(b.size.x, b.size.z, 0.01f);
            glacierObj.transform.localScale = Vector3.one * (1.58f / maxSide);

            Material mat = new Material(litShader);
            mat.color = new Color(0.18f, 0.28f, 0.36f);
            mat.SetFloat("_Metallic", 0.08f);
            mat.SetFloat("_Smoothness", 0.15f);
            mat.SetFloat("_EnvironmentReflections", 0f);

            foreach (var r in glacierObj.GetComponentsInChildren<Renderer>())
                r.material = mat;
        }

        // Бирюзовое свечение из глубины подводного ущелья
        GameObject abyssLightObj = new GameObject("Abyssal_Rift_Glow");
        abyssLightObj.transform.SetParent(turntable);
        abyssLightObj.transform.localPosition = new Vector3(-0.04f, 0.12f, -0.08f);
        Light riftLight = abyssLightObj.AddComponent<Light>();
        riftLight.type = LightType.Point;
        riftLight.color = new Color(0.05f, 0.95f, 1f);
        riftLight.range = 1.35f;
        riftLight.intensity = 2.6f;

        // Мягкий боковой свет для теней на скалах и постройках дока
        GameObject rimLightObj = new GameObject("Glacier_Rim_Light");
        rimLightObj.transform.SetParent(holoRoot.transform);
        rimLightObj.transform.localPosition = new Vector3(-1.1f, 0.55f, -0.8f);
        Light rimLight = rimLightObj.AddComponent<Light>();
        rimLight.type = LightType.Point;
        rimLight.color = new Color(0.78f, 0.92f, 1f);
        rimLight.range = 3.8f;
        rimLight.intensity = 1.3f;

        markers = new Transform[nodes.Length];
        Material routeMat = new Material(unlit) { color = new Color(1f, 0.62f, 0.1f, 0.98f) };

        for (int i = 0; nodes.Length > i; i++)
        {
            Vector3 nodePos = new Vector3(nodes[i].LocalPos.x, 0.16f, nodes[i].LocalPos.z);
            GameObject pin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pin.transform.SetParent(turntable);
            pin.transform.localPosition = nodePos + Vector3.up * 0.10f;
            Object.Destroy(pin.GetComponent<Collider>());
            pin.GetComponent<Renderer>().material = new Material(unlit);
            markers[i] = pin.transform;

            if (nodes.Length - 1 > i)
            {
                Vector3 p1 = nodePos;
                Vector3 p2 = new Vector3(nodes[i + 1].LocalPos.x, 0.16f, nodes[i + 1].LocalPos.z);
                GameObject seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                seg.transform.SetParent(turntable);
                seg.transform.localPosition = (p1 + p2) * 0.5f;
                seg.transform.localRotation = Quaternion.LookRotation(p2 - p1);
                seg.transform.localScale = new Vector3(0.014f, 0.014f, Vector3.Distance(p1, p2));
                Object.Destroy(seg.GetComponent<Collider>());
                seg.GetComponent<Renderer>().material = routeMat;
            }
        }

        return holoRoot;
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
