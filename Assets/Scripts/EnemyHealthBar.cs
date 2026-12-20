using UnityEngine;

public class EnemyHealthBar : MonoBehaviour
{
    private BugEnemy bug;
    private int maxHp;

    void Start()
    {
        bug = (BugEnemy)GetComponent(typeof(BugEnemy));
        if (bug != null) maxHp = bug.hp;
    }

    void OnGUI()
    {
        if (bug == null || bug.hp <= 0 || bug.hp >= maxHp) return;
        if (SectorBoss.isVictory || (PlayerHealth.Instance != null && PlayerHealth.Instance.isDead)) return;
        if (Camera.main == null) return;

        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 1.1f);
        if (screenPos.z < 0f) return;

        float guiY = Screen.height - screenPos.y;
        float barW = 46f;
        float barH = 6f;

        GUI.Box(new Rect(screenPos.x - barW / 2f, guiY, barW, barH), "");
        Color old = GUI.color;
        GUI.color = bug.isAcidBomber ? new Color(0.2f, 0.95f, 0.15f) : Color.red;
        float fill = Mathf.Clamp01((float)bug.hp / maxHp);
        GUI.Box(new Rect(screenPos.x - barW / 2f + 1f, guiY + 1f, (barW - 2f) * fill, barH - 2f), "");
        GUI.color = old;
    }
}
