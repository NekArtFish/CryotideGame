using UnityEngine;

/// <summary>
/// Точка эвакуации в вылазке (SOLID: только взаимодействие с гусеничным вездеходом RaidEvac_Snowcat).
/// </summary>
public class RaidEvacSnowcat : MonoBehaviour
{
    private Transform heroTransform, evacAnchor;
    private bool menuOpen;
    private string statusMsg = "";
    private float statusTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (Object.FindFirstObjectByType<ShelterPlayerMover>() == null && Object.FindFirstObjectByType<RaidEvacSnowcat>() == null)
            new GameObject("RaidEvacSnowcat").AddComponent<RaidEvacSnowcat>();
    }

    void Update()
    {
        if (heroTransform == null)
            foreach (var a in Object.FindObjectsByType<Animator>(FindObjectsSortMode.None))
                if (a.isHuman) { heroTransform = a.transform; break; }

        if (evacAnchor == null) { var e = GameObject.Find("RaidEvac_Snowcat"); if (e != null) evacAnchor = e.transform; }
        if (statusTimer > 0f) statusTimer -= Time.deltaTime;
        if (heroTransform == null || evacAnchor == null) return;

        if (Vector2.Distance(heroTransform.position, evacAnchor.position) >= 2.8f) { menuOpen = false; return; }
        if (Input.GetKeyDown(KeyCode.E)) menuOpen = !menuOpen;
        if (Input.GetKeyDown(KeyCode.Escape)) menuOpen = false;
        if (menuOpen && Input.GetKeyDown(KeyCode.Alpha1)) TriggerEvac();
    }

    private void TriggerEvac()
    {
        var loop = Object.FindFirstObjectByType<ExpeditionTimeAndStormLoop>();
        if (loop != null) loop.CompleteRaidReturn();
        statusMsg = "Вездеход запущен: эвакуация на станцию «Аврора-07»!";
        statusTimer = 4.0f;
        menuOpen = false;
    }

    void OnGUI()
    {
        if (statusTimer > 0f) GUI.Box(new Rect(Screen.width * 0.5f - 265f, Screen.height - 205f, 530f, 34f), statusMsg);
        if (menuOpen)
            GUI.Box(new Rect(Screen.width * 0.5f - 195f, Screen.height * 0.5f - 55f, 390f, 95f),
                "<b>ГУСЕНИЧНЫЙ ВЕЗДЕХОД ЭВАКУАЦИИ</b>\n\n[1] Завершить вылазку и вернуться на базу\n[Esc] Закрыть");
    }
}
