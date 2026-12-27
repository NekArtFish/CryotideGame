using UnityEngine;

/// <summary>
/// Единый круговой индикатор действия в духе This War of Mine: рисует заполняющееся кольцо над объектом при удержании [E].
/// </summary>
public class RadialActionRing : MonoBehaviour
{
    public static RadialActionRing Instance { get; private set; }

    private bool isDrawing;
    private Vector3 targetWorldPos;
    private float progress;
    private string iconTag;
    private Color ringColor;
    private Texture2D dotTex;

    void Awake()
    {
        Instance = this;
        dotTex = new Texture2D(1, 1);
        dotTex.SetPixel(0, 0, Color.white);
        dotTex.Apply();
    }

    public static void Show(Vector3 worldPos, float ratio, string tag, Color color)
    {
        if (Instance == null)
        {
            var go = new GameObject("RadialActionRing_UI");
            Instance = go.AddComponent<RadialActionRing>();
        }
        Instance.isDrawing = true;
        Instance.targetWorldPos = worldPos;
        Instance.progress = Mathf.Clamp01(ratio);
        Instance.iconTag = tag;
        Instance.ringColor = color;
    }

    public static void Hide()
    {
        if (Instance != null) Instance.isDrawing = false;
    }

    void OnGUI()
    {
        if (!isDrawing || Camera.main == null) return;
        Vector3 sp = Camera.main.WorldToScreenPoint(targetWorldPos + Vector3.up * 0.95f);
        if (0f > sp.z) return;

        float cx = sp.x;
        float cy = Screen.height - sp.y;
        float radius = 24f;
        int segments = 36;

        // Тёмная круглая подложка и фоновое кольцо
        for (int i = 0; segments > i; i++)
        {
            float angle = (i / (float)segments) * Mathf.PI * 2f - Mathf.PI * 0.5f;
            float px = cx + Mathf.Cos(angle) * radius;
            float py = cy + Mathf.Sin(angle) * radius;

            bool filled = (i / (float)segments) <= progress;
            GUI.color = filled ? ringColor : new Color(0.08f, 0.12f, 0.16f, 0.78f);
            GUI.DrawTexture(new Rect(px - 3f, py - 3f, 6f, 6f), dotTex);
        }

        // Иконка/ключ [E] строго в центре кольца
        GUI.color = Color.white;
        GUIStyle centerStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 13,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };
        GUI.Label(new Rect(cx - 22f, cy - 16f, 44f, 32f), iconTag, centerStyle);
    }
}
