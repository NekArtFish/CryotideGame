using UnityEngine;

/// <summary>
/// Модуль хакерского терминала «Эгида»: перк Инженера (+зона взлома), клик мышью/Пробел и выбор протокола.
/// </summary>
public class HackingTerminal : MonoBehaviour
{
    public static bool IsHackingNow = false;
    public AegisPatrolEnemy linkedDroid;

    private HeroLocomotion25D hero;
    private bool isHacking, choosingProtocol, isHacked, isLockedOut;
    private int attemptsLeft = 3;
    private float cursorPos, cursorDir = 1f, statusTimer;
    private string hackStatus = "";

    private float ZoneHalfWidth => 0.14f + (CrewRosterState.Active != null ? CrewRosterState.Active.HackZoneBonus * 0.5f : 0f);

    void Start() { IsHackingNow = false; hero = FindFirstObjectByType<HeroLocomotion25D>(); }

    private bool IsHeroInRange(float maxDistX) =>
        hero != null && 1.6f > Mathf.Abs(hero.transform.position.y - transform.position.y) && maxDistX > Mathf.Abs(hero.transform.position.x - transform.position.x);

    void Update()
    {
        if (statusTimer > 0f) statusTimer -= Time.deltaTime;
        if (hero == null || isHacked || isLockedOut) return;

        if (!isHacking && !choosingProtocol && IsHeroInRange(1.5f) && Input.GetKeyDown(KeyCode.E))
        { isHacking = IsHackingNow = true; cursorPos = 0.05f; }

        if (isHacking)
        {
            if (!IsHeroInRange(1.8f)) { isHacking = IsHackingNow = false; return; }
            float speed = 1.25f + (3 - attemptsLeft) * 0.35f;
            cursorPos += cursorDir * Time.deltaTime * speed;
            if (cursorPos >= 1f) { cursorPos = 1f; cursorDir = -1f; }
            if (0f >= cursorPos) { cursorPos = 0f; cursorDir = 1f; }

            if (Input.GetKeyDown(KeyCode.Space)) TryConfirmHack();
        }
        else if (choosingProtocol)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.E)) ApplyProtocol(true);
            else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Q)) ApplyProtocol(false);
        }
    }

    private void TryConfirmHack()
    {
        isHacking = false;
        float half = ZoneHalfWidth;
        if (cursorPos >= 0.5f - half && 0.5f + half >= cursorPos) choosingProtocol = true;
        else HandleHackMistake();
    }

    private void HandleHackMistake()
    {
        attemptsLeft--;
        if (attemptsLeft > 0)
        {
            AegisHealthAndAlertHUD.ApplyDamage(8f);
            isHacking = true;
            hackStatus = $"⚡ ОШИБКА ДОСТУПА (-8% HP)! Попыток осталось: {attemptsLeft}";
            statusTimer = 1.8f;
        }
        else
        {
            IsHackingNow = false; isLockedOut = true;
            if (linkedDroid != null) linkedDroid.TriggerAlarmFromTerminal();
            hackStatus = "🔒 ТЕРМИНАЛ ЗАБЛОКИРОВАН! ПОДНЯТА ТРЕВОГА!";
            statusTimer = 2.2f;
        }
    }

    private void ApplyProtocol(bool pacifist)
    {
        choosingProtocol = IsHackingNow = false;
        isHacked = true;
        if (linkedDroid != null && linkedDroid.gameObject.activeInHierarchy) linkedDroid.DisableByHack();

        if (pacifist)
        {
            SquadAndThreatState.SquadMorale = Mathf.Min(100f, SquadAndThreatState.SquadMorale + 3f);
            hackStatus = "🕊️ ПРОТОКОЛ «ТИШИНА»: Контур мягко усыплён без тревоги";
        }
        else
        {
            SquadAndThreatState.SquadMorale = Mathf.Max(0f, SquadAndThreatState.SquadMorale - 4f);
            if (SectorParanoiaAndBodies.Instance != null) SectorParanoiaAndBodies.Instance.RegisterDownedDroid(linkedDroid);
            hackStatus = "⚡ ПРОТОКОЛ «ПЕРЕГРУЗКА»: Схема сожжена (+паранойя)";
        }
        statusTimer = 1.8f;
    }

    void OnGUI()
    {
        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = Color.white;

        if (IsHeroInRange(1.5f) && !isHacked && !isHacking && !choosingProtocol)
        {
            Rect r = new Rect(Screen.width * 0.5f - 185, Screen.height - 135, 370, 44);
            GUI.color = isLockedOut ? new Color(0.55f, 0.1f, 0.1f, 0.96f) : new Color(0.08f, 0.28f, 0.38f, 0.96f);
            GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
            if (GUI.Button(r, isLockedOut ? "ТЕРМИНАЛ «ЭГИДА» — ЗАБЛОКИРОВАН" : $"ТЕРМИНАЛ «ЭГИДА» (Попыток: {attemptsLeft}/3)\n[E / КЛИК] Подключиться к контуру", st) && !isLockedOut)
            { isHacking = IsHackingNow = true; cursorPos = 0.05f; }
        }

        if (isHacking || choosingProtocol)
        {
            Rect win = new Rect(Screen.width * 0.5f - 210, Screen.height * 0.5f - 75, 420, 125);
            GUI.color = new Color(0.07f, 0.09f, 0.12f, 0.98f); GUI.DrawTexture(win, Texture2D.whiteTexture); GUI.color = Color.white;

            if (isHacking)
            {
                float half = ZoneHalfWidth;
                float barW = win.width - 48f;
                GUI.Label(new Rect(win.x, win.y + 10, win.width, 28), $"ВЗЛОМ (Попыток: {attemptsLeft}/3) — [ПРОБЕЛ / КЛИК] в зелёной зоне!", st);
                Rect barRect = new Rect(win.x + 24, win.y + 52, barW, 28);
                GUI.color = new Color(0.18f, 0.22f, 0.26f, 1f); GUI.DrawTexture(barRect, Texture2D.whiteTexture);
                GUI.color = new Color(0.18f, 0.85f, 0.42f, 1f); GUI.DrawTexture(new Rect(win.x + 24 + barW * (0.5f - half), win.y + 52, barW * (half * 2f), 28), Texture2D.whiteTexture);
                GUI.color = new Color(1f, 0.88f, 0.15f, 1f); GUI.DrawTexture(new Rect(win.x + 20 + barW * cursorPos, win.y + 46, 8, 40), Texture2D.whiteTexture);
                GUI.color = Color.white;
                if (GUI.Button(barRect, "", GUIStyle.none)) TryConfirmHack();
            }
            else
            {
                GUI.Label(new Rect(win.x, win.y + 8, win.width, 26), "ДОСТУП ПОЛУЧЕН — ВЫБЕРИТЕ ПРОТОКОЛ:", st);
                GUI.color = new Color(0.15f, 0.55f, 0.42f, 1f);
                if (GUI.Button(new Rect(win.x + 18, win.y + 44, 185, 62), "[1 / E] ПАЦИФИЗМ\nМягкое отключение")) ApplyProtocol(true);
                GUI.color = new Color(0.68f, 0.25f, 0.14f, 1f);
                if (GUI.Button(new Rect(win.x + 217, win.y + 44, 185, 62), "[2 / Q] АГРЕССИЯ\nВыжечь схему (шум)")) ApplyProtocol(false);
                GUI.color = Color.white;
            }
        }

        if (statusTimer > 0f && hero != null && Camera.main != null)
        {
            Vector3 sp = Camera.main.WorldToScreenPoint(hero.transform.position + Vector3.up * 2.2f);
            if (sp.z > 0f)
            {
                Rect tr = new Rect(sp.x - 195f, Screen.height - sp.y - 16f, 390f, 28f);
                GUI.color = new Color(0.06f, 0.08f, 0.11f, 0.96f); GUI.DrawTexture(tr, Texture2D.whiteTexture); GUI.color = Color.white;
                GUI.Label(tr, hackStatus, st);
            }
        }
    }
}
