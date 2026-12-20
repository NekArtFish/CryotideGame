using UnityEngine;

public class ResourceInventory : MonoBehaviour
{
    public static ResourceInventory Instance;

    public int titaniumOre = 0;
    public int quartzRaw = 0;
    public int etheriumIsotope = 0;
    public float magnetRadius = 6.5f;

    void Awake() => Instance = this;

    public void AddResource(OreType type, int amount, Vector3 pickupPos)
    {
        if (type == OreType.Titanium)
        {
            titaniumOre += amount;
            DamagePopup.CreateText(pickupPos, "+" + amount + " Титан", new Color(0.3f, 0.75f, 1f));
        }
        else if (type == OreType.Quartz)
        {
            quartzRaw += amount;
            DamagePopup.CreateText(pickupPos, "+" + amount + " Кварц", new Color(1f, 0.85f, 0.2f));
        }
        else if (type == OreType.Etherium)
        {
            etheriumIsotope += amount;
            DamagePopup.CreateText(pickupPos, "+" + amount + " Эфириум", new Color(0.85f, 0.35f, 1f));
        }
    }

    void OnGUI()
    {
        float boxW = 240f;
        float x = Screen.width - boxW - 25f;

        GUI.Box(new Rect(x, 20f, boxW, 115f), "");

        GUIStyle titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold };
        titleStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(x + 15f, 25f, 210f, 28f), "РЮКЗАК ВЫЛАЗКИ:", titleStyle);

        GUIStyle itemStyle = new GUIStyle(GUI.skin.label) { fontSize = 17, fontStyle = FontStyle.Bold };

        itemStyle.normal.textColor = new Color(0.35f, 0.8f, 1f);
        GUI.Label(new Rect(x + 15f, 55f, 210f, 25f), "Титан: " + titaniumOre, itemStyle);

        itemStyle.normal.textColor = new Color(1f, 0.85f, 0.25f);
        GUI.Label(new Rect(x + 15f, 80f, 210f, 25f), "Кварц: " + quartzRaw, itemStyle);

        itemStyle.normal.textColor = new Color(0.85f, 0.4f, 1f);
        GUI.Label(new Rect(x + 15f, 105f, 210f, 25f), "Эфириум: " + etheriumIsotope, itemStyle);
    }
}
