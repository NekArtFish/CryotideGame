using UnityEngine;

/// <summary>
/// Визуальный полировщик стола «Янус»: неоновая рама, окна бункера перед задней стеной и мягкий свет без пересвета.
/// </summary>
public class JanusVisualPolisher : MonoBehaviour
{
    private GameObject decorRoot;
    private GameObject hiddenRubble;

    public void ApplyCinematicLook(Vector3 holoCenter)
    {
        // Временно скрываем жёлтый блок завала справа, чтобы не мешал обзору штаба за столом
        var rubble = GameObject.Find("Rubble_Block_B1");
        if (rubble != null && rubble.activeSelf)
        {
            hiddenRubble = rubble;
            hiddenRubble.SetActive(false);
        }

        if (decorRoot != null) { decorRoot.SetActive(true); return; }

        decorRoot = new GameObject("Janus_Cinematic_Rig");
        Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Shader unlit = Shader.Find("Sprites/Default");

        // 1. Тёмно-графитовый бронекорпус стола
        Material hullMat = new Material(lit) { color = new Color(0.04f, 0.06f, 0.08f) };
        hullMat.SetFloat("_Metallic", 0.85f);
        hullMat.SetFloat("_Smoothness", 0.72f);
        var mainRend = GetComponent<Renderer>();
        if (mainRend != null) mainRend.material = hullMat;

        // 2. Тонкая бирюзовая неоновая рамка по периметру крышки стола (в мировых координатах стола)
        Material neonCyan = new Material(unlit) { color = new Color(0.15f, 0.92f, 1f, 0.95f) };
        Vector3 topCenter = transform.position + Vector3.up * 0.38f;
        CreateWorldBox(decorRoot.transform, topCenter + new Vector3(0f, 0f, 0.45f), new Vector3(1.88f, 0.016f, 0.016f), neonCyan);
        CreateWorldBox(decorRoot.transform, topCenter + new Vector3(0f, 0f, -0.45f), new Vector3(1.88f, 0.016f, 0.016f), neonCyan);
        CreateWorldBox(decorRoot.transform, topCenter + new Vector3(0.93f, 0f, 0f), new Vector3(0.016f, 0.016f, 0.90f), neonCyan);
        CreateWorldBox(decorRoot.transform, topCenter + new Vector3(-0.93f, 0f, 0f), new Vector3(0.016f, 0.016f, 0.90f), neonCyan);

        // 3. Панорамные бронированные окна бункера строго перед BackWall (Z = 1.34f)
        Material darkSteel = new Material(lit) { color = new Color(0.05f, 0.07f, 0.10f) };
        Material arcticSkyGlass = new Material(unlit) { color = new Color(0.05f, 0.14f, 0.22f, 1f) };
        Material horizonGlow = new Material(unlit) { color = new Color(0.16f, 0.34f, 0.46f, 1f) };
        Material amberBeacon = new Material(unlit) { color = new Color(1f, 0.55f, 0.1f, 1f) };

        float wallZ = 1.34f;
        float baseX = transform.position.x + 0.6f;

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

        // 4. Мягкий направленный свет (intensity = 2.6f), чтобы выделить грани скал без белого пересвета!
        GameObject lightObj = new GameObject("Janus_Glacier_KeyLight");
        lightObj.transform.SetParent(decorRoot.transform);
        lightObj.transform.position = holoCenter + new Vector3(-0.8f, 1.4f, -1.0f);
        lightObj.transform.LookAt(holoCenter);
        Light spot = lightObj.AddComponent<Light>();
        spot.type = LightType.Spot;
        spot.spotAngle = 70f;
        spot.range = 6f;
        spot.intensity = 2.6f;
        spot.color = new Color(0.75f, 0.92f, 1f);
    }

    public void HideCinematicLook()
    {
        if (decorRoot != null) decorRoot.SetActive(false);
        if (hiddenRubble != null)
        {
            hiddenRubble.SetActive(true);
            hiddenRubble = null;
        }
    }

    private void CreateWorldBox(Transform parent, Vector3 worldPos, Vector3 worldScale, Material mat)
    {
        GameObject bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bar.transform.SetParent(parent);
        bar.transform.position = worldPos;
        bar.transform.localScale = worldScale;
        Destroy(bar.GetComponent<Collider>());
        bar.GetComponent<Renderer>().material = mat;
    }
}
