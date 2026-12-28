using System;
using UnityEngine;

/// <summary>
/// Контроллер узлов и слоёв тактического стола «Янус»: вращение ЛКМ, сдвиг ПКМ, зум и слои в стиле Blindspot.
/// </summary>
public class JanusHoloTable : MonoBehaviour
{
    public enum HoloLayerMode
    {
        Topography = 0,
        TacticalLinks = 1,
        ThalassaScan = 2
    }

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
        public string[] ExpectedLoot;
        public Vector3 LocalPos;
    }

    public static readonly ExpeditionNode[] Nodes =
    {
        new ExpeditionNode
        {
            Name = "SECTOR B7",
            Coords = "72.418 N  18.602 E",
            ShortTag = "Abandoned outpost\nPossible supplies",
            Description = "Заброшенный аванпост «Эгиды». Патрули, камеры и ИК-барьеры. Высокий шанс найти узлы лука «Сизигия» и топливо.",
            DangerBars = 3,
            RadiationRisk = "LOW (0.12 mSv)",
            PressureHazard = "SURFACE (-34°C)",
            StormWindow = "04:40 ДО БУРИ",
            SceneName = "Sector_B7",
            ExpectedLoot = new[] { "ТИТАН", "ДИЗЕЛЬ", "СХЕМЫ", "ПАЙКИ" },
            LocalPos = new Vector3(-0.48f, 0.24f, 0.16f)
        },
        new ExpeditionNode
        {
            Name = "ABYSSAL DOCK",
            Coords = "72.310 N  18.775 E",
            ShortTag = "Submersible access\nHigh-value salvage",
            Description = "Затопленный док до Коллапса. Концентрированная «Таласса» в крио-капсулах. Экстремальное давление и фон.",
            DangerBars = 4,
            RadiationRisk = "MODERATE (0.85 mSv)",
            PressureHazard = "EXTREME (SUBMERSIBLE)",
            StormWindow = "03:15 ДО БУРИ",
            SceneName = "Abyssal_Dock",
            ExpectedLoot = new[] { "ТАЛАССА", "ЯДРО", "ЧИПЫ", "ПОЛИМЕР" },
            LocalPos = new Vector3(0.02f, 0.06f, -0.18f)
        },
        new ExpeditionNode
        {
            Name = "RELAY 04",
            Coords = "72.228 N  18.211 E",
            ShortTag = "Comms relay\nRestore network",
            Description = "Ретранслятор на хребте. Восстановление сигнала снимет помехи «Ультра-компаса» и откроет частоты эфира.",
            DangerBars = 2,
            RadiationRisk = "MINIMAL (0.04 mSv)",
            PressureHazard = "GALE WIND (-41°C)",
            StormWindow = "05:10 ДО БУРИ",
            SceneName = "Relay_04",
            ExpectedLoot = new[] { "ПЛАТЫ", "ДЕШИФР.", "КАБЕЛЬ", "БАТАРЕИ" },
            LocalPos = new Vector3(0.48f, 0.22f, 0.12f)
        }
    };

    public Action<int> OnNodeClicked;

    private Vector3 anchorWorld;
    private bool hasCustomAnchor;
    public Vector3 HoloCenterWorld => hasCustomAnchor ? anchorWorld : new Vector3(transform.position.x, transform.position.y + 1.10f, transform.position.z);

    private GameObject holoRoot;
    private Transform turntable;
    private Transform[] nodeMarkers;
    private GameObject layerTacticalObj;
    private GameObject layerThalassaObj;
    private JanusTableHoloButton[] dockButtons;

    private GUIStyle cachedDepthStyle;
    private GUIStyle cachedCardBtn;
    private int selectedIndex = 0;
    private HoloLayerMode activeLayer = HoloLayerMode.Topography;
    private float targetZoom = 1.0f;
    private float currentZoom = 1.0f;
    private Vector3 panOffset = Vector3.zero;

    public HoloLayerMode ActiveLayer => activeLayer;

    public void SetAnchor(Vector3 worldCenter)
    {
        anchorWorld = worldCenter;
        hasCustomAnchor = true;
        if (holoRoot != null) holoRoot.transform.position = HoloCenterWorld;
    }

    public void SetVisible(bool active)
    {
        if (active && holoRoot == null)
        {
            holoRoot = JanusHoloMeshBuilder.Build(
                HoloCenterWorld, Nodes, out nodeMarkers, out turntable,
                out layerTacticalObj, out layerThalassaObj, out dockButtons);

            if (dockButtons != null)
            {
                for (int i = 0; dockButtons.Length > i; i++)
                {
                    int layerIdx = i;
                    dockButtons[i].OnPressed = () => SetLayer((HoloLayerMode)layerIdx);
                }
            }
        }

        if (holoRoot != null)
        {
            holoRoot.SetActive(active);
            targetZoom = currentZoom = 1.0f;
            panOffset = Vector3.zero;
            if (turntable != null) turntable.localRotation = Quaternion.identity;
            holoRoot.transform.position = HoloCenterWorld;
            SetLayer(activeLayer);
        }

        if (active && !JanusTacticalUI.IsOpen)
        {
            var ui = GetComponent<JanusTacticalUI>() ?? FindFirstObjectByType<JanusTacticalUI>(FindObjectsInactive.Include);
            if (ui != null) ui.SyncOpenedExternally(this);
        }
    }

    public void SetLayer(HoloLayerMode mode)
    {
        activeLayer = mode;
        if (layerTacticalObj != null) layerTacticalObj.SetActive(mode == HoloLayerMode.TacticalLinks);
        if (layerThalassaObj != null) layerThalassaObj.SetActive(mode == HoloLayerMode.ThalassaScan);

        if (dockButtons != null)
        {
            for (int i = 0; dockButtons.Length > i; i++)
            {
                if (dockButtons[i] != null)
                    dockButtons[i].SetSelected(i == (int)mode);
            }
        }
    }

    public void SelectNode(int idx) => selectedIndex = Mathf.Clamp(idx, 0, Nodes.Length - 1);
    void Update()
    {
        if (holoRoot == null || !holoRoot.activeSelf || nodeMarkers == null) return;

        bool overUI = JanusTacticalUI.IsPointerOverUI();
        if (!overUI && Mathf.Abs(Input.mouseScrollDelta.y) > 0.01f)
            targetZoom = Mathf.Clamp(targetZoom + Input.mouseScrollDelta.y * 0.18f, 0.85f, 2.30f);

        currentZoom = Mathf.Lerp(currentZoom, targetZoom, Time.unscaledDeltaTime * 10f);
        holoRoot.transform.localScale = Vector3.one * currentZoom;

        if (turntable != null && !overUI)
        {
            if (Input.GetMouseButton(0))
            {
                float dragX = Input.GetAxis("Mouse X");
                if (Mathf.Abs(dragX) > 0.001f)
                    turntable.Rotate(Vector3.up, -dragX * 165f * Time.unscaledDeltaTime, Space.World);
            }
            else if (Input.GetMouseButton(1))
            {
                panOffset.x = Mathf.Clamp(panOffset.x + Input.GetAxis("Mouse X") * 0.85f * Time.unscaledDeltaTime, -0.60f, 0.60f);
                panOffset.z = Mathf.Clamp(panOffset.z + Input.GetAxis("Mouse Y") * 0.85f * Time.unscaledDeltaTime, -0.32f, 0.32f);
            }
        }

        holoRoot.transform.position = HoloCenterWorld + panOffset;

        for (int i = 0; Nodes.Length > i; i++)
        {
            if (nodeMarkers[i] == null) continue;
            bool sel = (i == selectedIndex);
            float pulse = sel ? (1.22f + Mathf.Sin(Time.unscaledTime * 6f) * 0.14f) : 0.85f;
            nodeMarkers[i].localScale = new Vector3(0.015f * pulse, 0.18f * pulse, 0.015f * pulse);
        }
    }

    void OnGUI()
    {
        if (holoRoot == null || !holoRoot.activeSelf || Camera.main == null || nodeMarkers == null) return;

        if (cachedDepthStyle == null)
        {
            cachedDepthStyle = new GUIStyle(GUI.skin.label) { fontSize = 10, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleRight };
            cachedDepthStyle.normal.textColor = new Color(0.75f, 0.95f, 1f, 0.95f);
        }
        if (cachedCardBtn == null)
            cachedCardBtn = new GUIStyle(GUI.skin.label) { fontSize = 10, fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperLeft, padding = new RectOffset(6, 4, 4, 4) };

        GUI.depth = 5;
        Transform scaleAnchor = holoRoot.transform.Find("Holo_Turntable/Janus_DepthScale_Anchor");
        if (scaleAnchor != null)
        {
            string[] depths = { "0 m", "-500 m", "-1,000 m", "-2,000 m", "-4,000 m", "-6,000 m" };
            for (int d = 0; depths.Length > d; d++)
            {
                Vector3 wp = scaleAnchor.TransformPoint(new Vector3(-0.015f, -d * 0.048f, 0f));
                Vector3 sp = Camera.main.WorldToScreenPoint(wp);
                if (sp.z > 0f) GUI.Label(new Rect(sp.x - 68f, Screen.height - sp.y - 9f, 64f, 18f), depths[d], cachedDepthStyle);
            }
        }

        Rect[] rects = new Rect[Nodes.Length];
        for (int i = 0; Nodes.Length > i; i++)
        {
            if (nodeMarkers[i] == null) continue;
            Vector3 sp = Camera.main.WorldToScreenPoint(nodeMarkers[i].position + Vector3.up * 0.15f);
            if (0f > sp.z) continue;
            rects[i] = new Rect(sp.x - 70f, Screen.height - sp.y - 30f, 144f, 58f);
        }

        for (int pass = 0; 3 > pass; pass++)
            for (int i = 0; rects.Length > i; i++)
                for (int j = i + 1; rects.Length > j; j++)
                    if (rects[i].Overlaps(rects[j]))
                    {
                        float shiftY = (rects[i].y >= rects[j].y) ? 32f : -32f;
                        rects[i].y += shiftY;
                        rects[j].y -= shiftY;
                    }

        for (int i = 0; Nodes.Length > i; i++)
        {
            if (rects[i].width <= 0f) continue;
            bool sel = (i == selectedIndex);

            GUI.color = sel ? new Color(0.95f, 0.55f, 0.08f, 0.97f) : new Color(0.04f, 0.12f, 0.18f, 0.95f);
            GUI.DrawTexture(rects[i], Texture2D.whiteTexture);

            GUI.color = Color.white;
            cachedCardBtn.normal.textColor = sel ? Color.black : new Color(0.85f, 0.98f, 1f);
            string label = $"{(sel ? "▲ " : "△ ")}{Nodes[i].Name}\n{Nodes[i].Coords}\n{Nodes[i].ShortTag}";

            if (GUI.Button(rects[i], label, cachedCardBtn))
            {
                selectedIndex = i;
                OnNodeClicked?.Invoke(i);
            }
        }
    }
}
