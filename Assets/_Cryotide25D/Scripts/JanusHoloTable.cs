using System;
using UnityEngine;

/// <summary>
/// Контроллер узлов тактического стола «Янус»: вращающийся 3D-макет (авто + ЛКМ), кликабельные метки в пределах стола.
/// </summary>
public class JanusHoloTable : MonoBehaviour
{
    public struct ExpeditionNode
    {
        public string Name;
        public string Coords;
        public string ShortTag;
        public string Description;
        public int DangerBars;
        public string RadiationRisk;
        public string PressureHazard;
        public string StormWindow;
        public string SceneName;
        public Vector3 LocalPos;
    }

    public static readonly ExpeditionNode[] Nodes =
    {
        new ExpeditionNode
        {
            Name = "SECTOR B7",
            Coords = "72.418 N  18.602 E",
            ShortTag = "Abandoned outpost\nPossible supplies",
            Description = "Заброшенный аванпост «Эгиды». Патрули, турели и ИК-барьеры. Высокий шанс найти детали лука.",
            DangerBars = 3,
            RadiationRisk = "LOW (0.12 mSv)",
            PressureHazard = "SURFACE (-34°C)",
            StormWindow = "04:40 ДО БУРИ",
            SceneName = "Sector_B7",
            LocalPos = new Vector3(-0.34f, 0.24f, 0.14f)
        },
        new ExpeditionNode
        {
            Name = "ABYSSAL DOCK",
            Coords = "72.310 N  18.775 E",
            ShortTag = "Submersible access\nHigh-value salvage",
            Description = "Затопленный док до Коллапса. Ценные ячейки реактора Талассы. Экстремальное давление.",
            DangerBars = 4,
            RadiationRisk = "MODERATE (0.85 mSv)",
            PressureHazard = "EXTREME (SUBMERSIBLE)",
            StormWindow = "03:15 ДО БУРИ",
            SceneName = "Sector_B7",
            LocalPos = new Vector3(-0.02f, 0.06f, -0.06f)
        },
        new ExpeditionNode
        {
            Name = "RELAY 04",
            Coords = "72.228 N  18.211 E",
            ShortTag = "Comms relay\nRestore network",
            Description = "Ретранслятор на хребте. Восстановление сигнала снимет помехи «Ультра-компаса» в рейдах.",
            DangerBars = 2,
            RadiationRisk = "MINIMAL (0.04 mSv)",
            PressureHazard = "GALE WIND (-41°C)",
            StormWindow = "05:10 ДО БУРИ",
            SceneName = "Sector_B7",
            LocalPos = new Vector3(0.35f, 0.22f, 0.10f)
        }
    };

    public Action<int> OnNodeClicked;
    public Vector3 HoloCenterWorld => transform.position + Vector3.up * 0.50f;

    private GameObject holoRoot;
    private Transform turntable;
    private Transform[] nodeMarkers;
    private int selectedIndex = 0;

    public void SetVisible(bool active)
    {
        if (active && holoRoot == null)
            holoRoot = JanusHoloMeshBuilder.Build(HoloCenterWorld, Nodes, out nodeMarkers, out turntable);

        if (holoRoot != null)
        {
            holoRoot.SetActive(active);
            holoRoot.transform.position = HoloCenterWorld;
        }
    }

    public void SelectNode(int idx) => selectedIndex = Mathf.Clamp(idx, 0, Nodes.Length - 1);

    void Update()
    {
        if (holoRoot == null || !holoRoot.activeSelf || nodeMarkers == null) return;

        if (turntable != null)
        {
            bool overRightCard = Input.mousePosition.x > Screen.width * 0.70f;
            if (Input.GetMouseButton(0) && !overRightCard)
            {
                float dragX = Input.GetAxis("Mouse X");
                turntable.Rotate(Vector3.up, -dragX * 160f * Time.unscaledDeltaTime, Space.World);
            }
            else
            {
                turntable.Rotate(Vector3.up, 7.5f * Time.unscaledDeltaTime, Space.World);
            }
        }

        for (int i = 0; Nodes.Length > i; i++)
        {
            if (nodeMarkers[i] == null) continue;
            bool sel = (i == selectedIndex);
            float pulse = sel ? (1.25f + Mathf.Sin(Time.unscaledTime * 6f) * 0.2f) : 0.85f;
            nodeMarkers[i].localScale = new Vector3(0.035f * pulse, 0.22f * pulse, 0.035f * pulse);
            var rend = nodeMarkers[i].GetComponent<Renderer>();
            if (rend != null) rend.material.color = sel ? new Color(1f, 0.65f, 0.1f, 1f) : new Color(0.55f, 0.95f, 1f, 1f);
        }
    }

    void OnGUI()
    {
        if (holoRoot == null || !holoRoot.activeSelf || Camera.main == null || nodeMarkers == null) return;

        GUI.depth = 0;
        Vector3 depthAnchor = Camera.main.WorldToScreenPoint(HoloCenterWorld + new Vector3(-0.88f, 0.22f, -0.35f));
        if (depthAnchor.z > 0f)
        {
            float dx = depthAnchor.x - 75f;
            float dy = Screen.height - depthAnchor.y;
            GUIStyle depthStyle = new GUIStyle(GUI.skin.label) { fontSize = 10, fontStyle = FontStyle.Bold };
            depthStyle.normal.textColor = new Color(0.75f, 0.95f, 1f, 0.95f);
            string[] depths = { "0 m  ────", "-500 m  ──", "-1,000 m ─", "-2,000 m ─", "-4,000 m ─", "-6,000 m ─" };
            for (int d = 0; depths.Length > d; d++)
                GUI.Label(new Rect(dx, dy + d * 18f, 85, 18), depths[d], depthStyle);
        }

        GUIStyle cardBtn = new GUIStyle(GUI.skin.label) { fontSize = 10, fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperLeft, padding = new RectOffset(6, 4, 4, 4) };
        for (int i = 0; Nodes.Length > i; i++)
        {
            if (nodeMarkers[i] == null) continue;
            Vector3 sp = Camera.main.WorldToScreenPoint(nodeMarkers[i].position + Vector3.up * 0.18f);
            if (0f > sp.z) continue;
            float gy = Screen.height - sp.y;
            bool sel = (i == selectedIndex);

            Rect boxRect = new Rect(sp.x - 74, gy - 28, 152, 54);
            GUI.color = sel ? new Color(0.95f, 0.55f, 0.08f, 0.96f) : new Color(0.04f, 0.12f, 0.18f, 0.94f);
            GUI.DrawTexture(boxRect, Texture2D.whiteTexture);

            GUI.color = Color.white;
            cardBtn.normal.textColor = sel ? Color.black : new Color(0.85f, 0.98f, 1f);
            string label = $"{(sel ? "▲ " : "△ ")}{Nodes[i].Name}\n{Nodes[i].Coords}\n{Nodes[i].ShortTag}";

            if (GUI.Button(boxRect, label, cardBtn))
            {
                selectedIndex = i;
                OnNodeClicked?.Invoke(i);
            }
        }
    }
}
