using UnityEngine;

public class SolarisSubstationModule : MonoBehaviour
{
    public static bool OverdriveSystemsMode { get; private set; }
    private Transform player;
    private Renderer[] cellGlows;
    private float nextScan;

    private void Start()
    {
        var list = new System.Collections.Generic.List<Renderer>();
        foreach (var r in GetComponentsInChildren<Renderer>())
            if (r.name.StartsWith("Sub_CellGlow_")) list.Add(r);
        cellGlows = list.ToArray();
        ApplyVisualTint();
    }

    private void Update()
    {
        if (Time.time >= nextScan)
        {
            nextScan = Time.time + 0.6f;
            var mover = FindFirstObjectByType<ShelterPlayerMover>();
            player = mover != null ? mover.transform : null;
        }
        if (player == null) return;
        float dist = Vector2.Distance(new Vector2(player.position.x, player.position.y), new Vector2(transform.position.x, transform.position.y + 1f));
        if (dist <= 2.35f && Input.GetKeyDown(KeyCode.E))
            ToggleCircuitMode();
    }

    private void ToggleCircuitMode()
    {
        OverdriveSystemsMode = !OverdriveSystemsMode;
        ApplyVisualTint();
        SectorZeroBreachModule.DiscoverRubbleClue(OverdriveSystemsMode
            ? "Контур «Солярис-Буфер»: ФОРСАЖ СИСТЕМ (+скорость гидропоники и Януса)"
            : "Контур «Солярис-Буфер»: ОБОГРЕВ ЯРУСОВ (-охлаждение подземных отсеков)");
    }

    private void ApplyVisualTint()
    {
        if (cellGlows == null) return;
        Color c = OverdriveSystemsMode ? new Color(0.14f, 0.78f, 1f) : new Color(0.96f, 0.56f, 0.08f);
        foreach (var r in cellGlows)
        {
            if (r == null) continue;
            r.material.color = c;
            if (r.material.HasProperty("_EmissionColor")) r.material.SetColor("_EmissionColor", c * 1.6f);
        }
    }

    private void OnGUI()
    {
        if (player == null || Camera.main == null) return;
        Vector3 anchor = transform.position + new Vector3(0f, 2.55f, -0.5f);
        float dist = Vector2.Distance(new Vector2(player.position.x, player.position.y), new Vector2(transform.position.x, transform.position.y + 1f));
        if (dist > 4.2f) return;

        Vector3 sp = Camera.main.WorldToScreenPoint(anchor);
        if (sp.z <= 0f) return;
        float guiY = Screen.height - sp.y;
        string modeText = OverdriveSystemsMode ? "ФОРСАЖ СИСТЕМ" : "ОБОГРЕВ ЯРУСОВ";
        GUI.color = OverdriveSystemsMode ? new Color(0.14f, 0.78f, 1f) : new Color(0.96f, 0.56f, 0.08f);
        GUI.Label(new Rect(sp.x - 115f, guiY - 22f, 230f, 20f), $"◆ СОЛЯРИС-БУФЕР [{modeText}]");
        if (dist <= 2.35f && GUI.Button(new Rect(sp.x - 85f, guiY, 170f, 22f), "[E] ПЕРЕКЛЮЧИТЬ КОНТУР"))
            ToggleCircuitMode();
        GUI.color = Color.white;
    }
}
