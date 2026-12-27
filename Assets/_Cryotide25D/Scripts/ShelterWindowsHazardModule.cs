using UnityEngine;

/// <summary>
/// Интерактивные панорамные окна наземного этажа (+2): трескаются или выбиваются мародёрами, усиливая холод.
/// </summary>
public class ShelterWindowsHazardModule : MonoBehaviour
{
    public enum WindowState { Intact = 0, Cracked = 1, Broken = 2 }

    public static readonly WindowState[] States = { WindowState.Intact, WindowState.Intact, WindowState.Intact };
    private readonly Renderer[] winRenderers = new Renderer[3];
    private Transform hero;
    private string toastMsg = "";
    private float toastTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetWindows()
    {
        for (int i = 0; 3 > i; i++) States[i] = WindowState.Intact;
    }

    public void RegisterWindowRenderer(int index, Renderer rend)
    {
        if (index >= 0 && 3 > index) { winRenderers[index] = rend; RefreshWindowVisual(index); }
    }

    public static string TriggerMarauderStoneAttack()
    {
        int idx = Random.Range(0, 3);
        float roll = Random.value;
        if (roll > 0.42f && States[idx] != WindowState.Broken)
        {
            States[idx] = WindowState.Broken;
            return $"💥 Мародёры не пробили шлюз, но КАМНЕМ ВЫБИЛИ ОКНО №{idx + 1} на верхнем этаже! Сильная утечка тепла!";
        }
        if (States[idx] == WindowState.Intact)
        {
            States[idx] = WindowState.Cracked;
            return $"🪨 Мародёры закидали камнями верхний этаж — ОКНО №{idx + 1} ТРЕСНУЛО (утечка тепла)!";
        }
        return "🛡️ Мародёры закидали окна камнями, но армированное стекло выдержало удар!";
    }

    void Start()
    {
        var mover = FindFirstObjectByType<ShelterPlayerMover>();
        if (mover != null) hero = mover.transform;
    }

    void Update()
    {
        if (toastTimer > 0f) toastTimer -= Time.deltaTime;

        float heatLeak = 0f;
        for (int i = 0; 3 > i; i++)
        {
            RefreshWindowVisual(i);
            if (States[i] == WindowState.Cracked) heatLeak += 0.18f;
            else if (States[i] == WindowState.Broken) heatLeak += 0.45f;
        }
        if (heatLeak > 0f) ShelterState.Temperature = Mathf.Max(-35f, ShelterState.Temperature - heatLeak * Time.deltaTime);

        if (hero == null || 2.0f > Mathf.Abs(hero.transform.position.y - 3.2f))
        {
            for (int i = 0; 3 > i; i++)
            {
                if (States[i] == WindowState.Intact) continue;
                float wx = -12.5f + i * 3.8f;
                if (1.8f > Mathf.Abs(hero.transform.position.x - wx) && Input.GetKeyDown(KeyCode.E))
                {
                    if (!ExpeditionBagData.TryConsumeScrap(2f)) { toastMsg = "⚠️ Нужно 2.0 кг титанового лома для заварки окна!"; toastTimer = 2.6f; }
                    else { States[i] = WindowState.Intact; RefreshWindowVisual(i); toastMsg = $"🔧 Окно №{i + 1} заварено титановой пластиной (-2 кг лома)!"; toastTimer = 2.8f; }
                }
            }
        }
    }

    private void RefreshWindowVisual(int i)
    {
        if (winRenderers[i] == null) return;
        Color col = States[i] == WindowState.Intact ? new Color(0.32f, 0.56f, 0.74f)
            : (States[i] == WindowState.Cracked ? new Color(0.85f, 0.62f, 0.22f) : new Color(0.85f, 0.18f, 0.15f));
        winRenderers[i].material = JanusVisualPolisher.CreateGlowMat(col, States[i] == WindowState.Broken ? 1.8f : 1.1f);
    }

    void OnGUI()
    {
        if (hero == null || Camera.main == null) return;
        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        st.normal.textColor = Color.white;

        if (2.0f > Mathf.Abs(hero.transform.position.y - 3.2f))
        {
            for (int i = 0; 3 > i; i++)
            {
                if (States[i] == WindowState.Intact) continue;
                float wx = -12.5f + i * 3.8f;
                if (1.8f > Mathf.Abs(hero.transform.position.x - wx))
                {
                    Vector3 sp = Camera.main.WorldToScreenPoint(new Vector3(wx, 4.8f, 1.5f));
                    if (sp.z > 0f)
                    {
                        Rect r = new Rect(Mathf.Clamp(sp.x - 190f, 14f, Screen.width - 394f), Screen.height - sp.y - 16f, 380f, 28f);
                        GUI.color = new Color(0.45f, 0.14f, 0.10f, 0.96f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
                        string stateTxt = States[i] == WindowState.Broken ? "ВЫБИТО" : "ТРЕСНУЛО";
                        GUI.Label(r, $"🪟 ОКНО №{i + 1} ({stateTxt}) — ЗАВАРИТЬ (2 кг лома) [E]", st);
                    }
                }
            }
        }

        if (toastTimer > 0f)
        {
            Rect tr = new Rect(Screen.width * 0.5f - 280f, 82f, 560f, 28f);
            GUI.color = new Color(0.10f, 0.34f, 0.24f, 0.96f); GUI.DrawTexture(tr, Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Label(tr, toastMsg, st);
        }
    }
}
