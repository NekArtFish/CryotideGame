using UnityEngine;

/// <summary>
/// Обыск контейнеров в вылазке (SOLID: только взаимодействие с ящиками RaidLoot_* и выдача лута).
/// </summary>
public class RaidLootContainer : MonoBehaviour
{
    private Transform heroTransform;
    private GameObject nearbyLoot;
    private bool menuOpen;
    private string statusMsg = "";
    private float statusTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (Object.FindFirstObjectByType<ShelterPlayerMover>() == null && Object.FindFirstObjectByType<RaidLootContainer>() == null)
            new GameObject("RaidLootContainer").AddComponent<RaidLootContainer>();
    }

    void Update()
    {
        if (heroTransform == null)
            foreach (var a in Object.FindObjectsByType<Animator>(FindObjectsSortMode.None))
                if (a.isHuman) { heroTransform = a.transform; break; }

        if (statusTimer > 0f) statusTimer -= Time.deltaTime;
        if (heroTransform == null) return;

        nearbyLoot = null;
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            if (go.name.StartsWith("RaidLoot_") && Vector2.Distance(heroTransform.position, go.transform.position) < 2.2f)
            { nearbyLoot = go; break; }

        if (nearbyLoot == null) { menuOpen = false; return; }
        if (Input.GetKeyDown(KeyCode.E)) menuOpen = !menuOpen;
        if (Input.GetKeyDown(KeyCode.Escape)) menuOpen = false;
        if (menuOpen && Input.GetKeyDown(KeyCode.Alpha1)) SearchContainer();
    }

    private void SearchContainer()
    {
        var loop = Object.FindFirstObjectByType<ExpeditionTimeAndStormLoop>();
        if (loop != null) loop.AdvanceActionTime(15f);
        bool hasChip = nearbyLoot.name.Contains("Chip");
        nearbyLoot.name = "Searched_" + nearbyLoot.name;
        if (hasChip && ShelterBanterSystem.Instance != null) ShelterBanterSystem.Instance.UnlockNeuroContour();
        statusMsg = hasChip ? "Найден чип «НЕЙРОКОНТУР» + Бинт! (-15 мин)" : "Контейнер обыскан: Дрова, Бинт и Кофе! (-15 мин)";
        statusTimer = 4.0f;
        menuOpen = false;
    }

    void OnGUI()
    {
        if (statusTimer > 0f) GUI.Box(new Rect(Screen.width * 0.5f - 265f, Screen.height - 165f, 530f, 34f), statusMsg);
        if (menuOpen && nearbyLoot != null)
            GUI.Box(new Rect(Screen.width * 0.5f - 195f, Screen.height * 0.5f - 55f, 390f, 95f),
                $"<b>КОНТЕЙНЕР: {nearbyLoot.name.Replace("RaidLoot_", "")}</b>\n\n[1] Вскрыть и обыскать (-15 мин)\n[Esc] Закрыть");
    }
}
