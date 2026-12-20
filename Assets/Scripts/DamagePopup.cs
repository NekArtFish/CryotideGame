using UnityEngine;

public class DamagePopup : MonoBehaviour
{
    private string icon;
    private string numberText;
    private Color baseColor;
    private Color pulseColor;
    private int baseFontSize;
    private bool isCritHit;
    private ElementType elementType;
    private float lifeTime = 0.9f;
    private float timer = 0f;
    private Vector3 velocity;

    public static void Create(Vector3 worldPos, int damage, bool isCrit, ElementType elem)
    {
        GameObject obj = new GameObject("WoWDmgPopup");
        obj.transform.position = worldPos + Vector3.up * 1.15f;
        DamagePopup popup = (DamagePopup)obj.AddComponent(typeof(DamagePopup));

        popup.elementType = elem;
        popup.isCritHit = isCrit;
        popup.numberText = isCrit ? damage + "!" : damage.ToString();
        popup.baseFontSize = isCrit ? 34 : 22;
        popup.lifeTime = isCrit ? 1.1f : 0.85f;

        float sideDrift = Random.Range(-1.4f, 1.4f);
        popup.velocity = new Vector3(sideDrift, isCrit ? 3.8f : 2.5f, Random.Range(-0.5f, 0.5f));

        if (elem == ElementType.Fire)
        {
            popup.icon = "🔥 ";
            popup.baseColor = new Color(1f, 0.18f, 0.08f);
            popup.pulseColor = new Color(1f, 0.78f, 0.12f);
        }
        else if (elem == ElementType.Cryo)
        {
            popup.icon = "❄️ ";
            popup.baseColor = new Color(0.15f, 0.85f, 1f);
            popup.pulseColor = new Color(0.8f, 0.98f, 1f);
        }
        else if (elem == ElementType.Toxic)
        {
            popup.icon = "☠️ ";
            popup.baseColor = new Color(0.25f, 0.95f, 0.15f);
            popup.pulseColor = new Color(0.75f, 1f, 0.3f);
        }
        else if (elem == ElementType.Lightning)
        {
            popup.icon = "⚡ ";
            popup.baseColor = new Color(0.55f, 0.4f, 1f);
            popup.pulseColor = new Color(0.85f, 0.8f, 1f);
        }
        else if (isCrit)
        {
            popup.icon = "💥 ";
            popup.baseColor = new Color(1f, 0.85f, 0.1f);
            popup.pulseColor = new Color(1f, 0.98f, 0.6f);
        }
        else
        {
            popup.icon = "";
            popup.baseColor = Color.white;
            popup.pulseColor = Color.white;
        }
    }

    public static void CreateText(Vector3 worldPos, string customText, Color textColor)
    {
        GameObject obj = new GameObject("WoWTextPopup");
        obj.transform.position = worldPos + Vector3.up * 1.4f;
        DamagePopup popup = (DamagePopup)obj.AddComponent(typeof(DamagePopup));

        popup.icon = "";
        popup.numberText = customText;
        popup.baseFontSize = 20;
        popup.lifeTime = 0.85f;
        popup.isCritHit = false;
        popup.elementType = ElementType.None;
        popup.baseColor = textColor;
        popup.pulseColor = textColor;
        popup.velocity = new Vector3(Random.Range(-0.8f, 0.8f), 2.4f, 0f);
    }

    void Update()
    {
        timer += Time.deltaTime;
        transform.position += velocity * Time.deltaTime;
        velocity.y = Mathf.Lerp(velocity.y, 0.4f, 5f * Time.deltaTime);

        if (timer >= lifeTime) Destroy(gameObject);
    }

    void OnGUI()
    {
        if (Camera.main == null) return;
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);
        if (screenPos.z < 0f) return;

        float guiY = Screen.height - screenPos.y;
        float progress = timer / lifeTime;

        float popScale = 1f;
        if (isCritHit && progress < 0.2f)
        {
            popScale = Mathf.Lerp(1.45f, 1f, progress / 0.2f);
        }

        // Эффект живого "дыхания" стихии
        float breath = elementType != ElementType.None ? (Mathf.Sin(Time.time * 24f) + 1f) * 0.5f : 0f;
        float breathScale = 1f + breath * 0.12f;

        int finalSize = Mathf.RoundToInt(baseFontSize * popScale * breathScale);
        GUIStyle style = new GUIStyle(GUI.skin.label)
        {
            fontSize = finalSize,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };

        float alpha = progress > 0.65f ? 1f - ((progress - 0.65f) / 0.35f) : 1f;
        string fullText = icon + numberText;
        Rect rect = new Rect(screenPos.x - 100f, guiY - 28f, 200f, 56f);

        // Тёплое свечение (аура стихии)
        if (elementType != ElementType.None)
        {
            GUIStyle glowStyle = new GUIStyle(style);
            Color glowCol = pulseColor;
            glowCol.a = alpha * 0.45f;
            glowStyle.normal.textColor = glowCol;
            GUI.Label(new Rect(rect.x - 1f, rect.y - 1f, rect.width, rect.height), fullText, glowStyle);
            GUI.Label(new Rect(rect.x + 1f, rect.y + 1f, rect.width, rect.height), fullText, glowStyle);
        }

        // Чёткая чёрная тень
        GUIStyle shadowStyle = new GUIStyle(style);
        shadowStyle.normal.textColor = new Color(0f, 0f, 0f, alpha * 0.95f);
        GUI.Label(new Rect(rect.x + 2f, rect.y + 2f, rect.width, rect.height), fullText, shadowStyle);

        // Основной живой цвет с переливом
        Color mainCol = Color.Lerp(baseColor, pulseColor, breath * 0.65f);
        mainCol.a = alpha;
        style.normal.textColor = mainCol;
        GUI.Label(rect, fullText, style);
    }
}
