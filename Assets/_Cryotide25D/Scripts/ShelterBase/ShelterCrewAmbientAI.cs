using System.Collections.Generic;
using UnityEngine;

public class ShelterCrewAmbientAI : MonoBehaviour
{
    private class Npc { public int idx; public GameObject go; public Animator anim; public Vector2 goal; public float wait, zLane; }
    private readonly List<Npc> npcs = new List<Npc>();
    private ShelterPlayerMover player;
    private int lastActive = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Boot()
    {
        if (FindFirstObjectByType<ShelterPlayerMover>() == null || FindFirstObjectByType<ShelterCrewAmbientAI>() != null) return;
        new GameObject("ShelterCrewAmbientAI").AddComponent<ShelterCrewAmbientAI>();
    }

    private void Update()
    {
        if (player == null) player = FindFirstObjectByType<ShelterPlayerMover>();
        if (player == null || CrewRosterState.Roster == null || CrewRosterState.Roster.Count <= 1) return;
        if (npcs.Count == 0) SpawnDummies();
        if (lastActive != CrewRosterState.ActiveIndex) SwapActiveAndDummy(CrewRosterState.ActiveIndex);
        for (int i = 0; i < npcs.Count; i++) TickNpc(npcs[i]);
    }

    private void SpawnDummies()
    {
        lastActive = CrewRosterState.ActiveIndex;
        var animSrc = player.GetComponentInChildren<Animator>();
        if (animSrc == null) return;
        for (int i = 0; i < CrewRosterState.Roster.Count; i++)
        {
            var op = CrewRosterState.Roster[i];
            var clone = Instantiate(animSrc.gameObject);
            clone.name = "CrewAmbient_" + op.DisplayName;
            foreach (var r in clone.GetComponentsInChildren<Renderer>()) r.material.color = op.SuitTint;
            float lane = -0.15f + (i % 3) * 0.28f;
            var n = new Npc { idx = i, go = clone, anim = clone.GetComponent<Animator>(), goal = PickSpot(i * 3 + 1), wait = 1.2f + i * 2.1f, zLane = lane };
            clone.transform.position = new Vector3(n.goal.x, n.goal.y + 0.05f, lane);
            clone.SetActive(i != lastActive);
            npcs.Add(n);
        }
    }

    private void SwapActiveAndDummy(int newIdx)
    {
        var oldNpc = npcs.Find(n => n.idx == lastActive);
        var newNpc = npcs.Find(n => n.idx == newIdx);
        if (oldNpc != null && newNpc != null)
        {
            Vector3 oldPlayerPos = player.transform.position;
            player.transform.position = new Vector3(newNpc.go.transform.position.x, newNpc.go.transform.position.y, -0.60f);
            oldNpc.go.transform.position = new Vector3(oldPlayerPos.x, oldPlayerPos.y, oldNpc.zLane);
            oldNpc.go.SetActive(true);
            newNpc.go.SetActive(false);
        }
        lastActive = newIdx;
    }

    private void TickNpc(Npc n)
    {
        if (!n.go.activeSelf) return;
        if (n.wait > 0f) { n.wait -= Time.deltaTime; SetAnim(n.anim, 0f); return; }

        Vector3 p = n.go.transform.position;
        float curY = Mathf.Round(p.y / 4f) * 4f;
        Vector3 step = new Vector3(n.goal.x, n.goal.y + 0.05f, n.zLane);
        if (!Mathf.Approximately(curY, n.goal.y))
        {
            float nextY = n.goal.y > curY ? curY + 4f : curY - 4f;
            ShelterLayoutConfig.ResolveStairEndpoints(curY, nextY, p.x, n.goal.x, out float inX, out float outX);
            if (Mathf.Abs(p.x - inX) > 0.22f && Mathf.Abs(p.y - (curY + 0.05f)) < 0.25f) step = new Vector3(inX, curY + 0.05f, n.zLane);
            else if (Mathf.Abs(p.z - 0.98f) > 0.12f && Mathf.Abs(p.y - (curY + 0.05f)) < 0.25f)
            {
                if (IsStairBusy(n, curY, nextY)) { SetAnim(n.anim, 0f); return; }
                step = new Vector3(inX, curY + 0.05f, 0.98f);
            }
            else step = new Vector3(outX, nextY + 0.05f, 0.98f);
        }

        Vector3 next = Vector3.MoveTowards(p, step, (2.15f + (n.idx % 3) * 0.2f) * Time.deltaTime);
        Vector3 dir = next - p; dir.y = 0f;
        if (dir.sqrMagnitude > 0.0001f) n.go.transform.rotation = Quaternion.Slerp(n.go.transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 10f);
        n.go.transform.position = next;
        SetAnim(n.anim, dir.magnitude / Mathf.Max(0.001f, Time.deltaTime));

        if (Vector2.Distance(new Vector2(next.x, next.y), new Vector2(n.goal.x, n.goal.y + 0.05f)) < 0.22f)
        { n.wait = Random.Range(4.5f, 9.5f); n.goal = PickSpot(n.idx + Time.frameCount); }
    }

    private bool IsStairBusy(Npc self, float yA, float yB)
    {
        float minY = Mathf.Min(yA, yB) - 0.2f, maxY = Mathf.Max(yA, yB) + 0.3f;
        for (int i = 0; i < npcs.Count; i++)
            if (npcs[i] != self && npcs[i].go.activeSelf && npcs[i].go.transform.position.z > 0.72f &&
                npcs[i].go.transform.position.y >= minY && npcs[i].go.transform.position.y <= maxY) return true;
        return false;
    }

    private Vector2 PickSpot(int seed)
    {
        Vector2[] upper = { ShelterLayoutConfig.RoomBoiler, ShelterLayoutConfig.RoomBunks, ShelterLayoutConfig.RoomCargo, ShelterLayoutConfig.RoomRadio, ShelterLayoutConfig.RoomUpperMed };
        Vector2[] deep = { ShelterLayoutConfig.RoomHydro, ShelterLayoutConfig.RoomWorkshop, ShelterLayoutConfig.RoomJanus, new Vector2(-11.35f, -4f) };
        bool open = ShelterComplexExpander.SectorZeroOpened;
        int total = upper.Length + (open ? deep.Length : 0);
        int k = Mathf.Abs(seed) % total;
        return k < upper.Length ? upper[k] : deep[k - upper.Length];
    }

    private void SetAnim(Animator a, float spd) { if (a == null || a.runtimeAnimatorController == null) return; foreach (var p in a.parameters) { if (p.type == AnimatorControllerParameterType.Float) a.SetFloat(p.name, spd); else if (p.type == AnimatorControllerParameterType.Bool) a.SetBool(p.name, spd > 0.1f); } }
}
