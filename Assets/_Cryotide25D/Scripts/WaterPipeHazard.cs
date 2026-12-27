using UnityEngine;

/// <summary>
/// Модуль разрушаемой трубы охлаждения: при попадании стрелой заливает пол водой и закорачивает дроида.
/// </summary>
public class WaterPipeHazard : MonoBehaviour
{
    public AegisPatrolEnemy targetDroid;
    private bool isBroken;
    private GameObject waterPuddle;

    public void BreakPipeByArrow()
    {
        if (isBroken) return;
        isBroken = true;

        // Визуально создаём широкую лужу воды на полу под трубой
        waterPuddle = GameObject.CreatePrimitive(PrimitiveType.Cube);
        waterPuddle.name = "Water_Puddle_Active";
        waterPuddle.transform.position = new Vector3(transform.position.x, 0.03f, 0f);
        waterPuddle.transform.localScale = new Vector3(5.5f, 0.06f, 3.2f);
        var rend = waterPuddle.GetComponent<Renderer>();
        if (rend != null) rend.material.color = new Color(0.1f, 0.7f, 1f, 0.85f);

        // Если дроид стоит в зоне разлива — он мгновенно закорачивается
        if (targetDroid != null && targetDroid.gameObject.activeInHierarchy
            && Mathf.Abs(targetDroid.transform.position.x - transform.position.x) < 3.5f)
        {
            targetDroid.DisableByHack();
        }
    }
}
