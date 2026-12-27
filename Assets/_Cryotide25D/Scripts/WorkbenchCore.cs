using UnityEngine;

/// <summary>
/// Базовый каркас Оружейного Верстака: определяет подход игрока.
/// </summary>
public class WorkbenchCore : MonoBehaviour
{
    public bool IsPlayerNear { get; private set; }
    private Transform player;

    void Start()
    {
        var mover = FindFirstObjectByType<ShelterPlayerMover>();
        if (mover != null) player = mover.transform;
    }

    void Update()
    {
        if (player == null) return;
        IsPlayerNear = (Mathf.Abs(player.position.x - transform.position.x) < 1.6f
                     && Mathf.Abs(player.position.y - transform.position.y) < 1.6f);
    }
}
