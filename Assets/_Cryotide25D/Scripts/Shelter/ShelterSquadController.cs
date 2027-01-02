using System.Collections.Generic;
using UnityEngine;

public class ShelterSquadController : MonoBehaviour
{
    public static ShelterSquadController Instance { get; private set; }

    [System.Serializable]
    public class SquadMemberEntry
    {
        public string heroId;
        public GameObject root;
        public ShelterPlayerMover mover;
        public Vector3 homePos;
    }

    public List<SquadMemberEntry> members = new List<SquadMemberEntry>();
    private GameObject selectionRing;
    private Material ringMat;
    private readonly List<RoomShadeZone> roomZones = new List<RoomShadeZone>();
    private readonly float[] idleWanderTimers = new float[4];

    private class RoomShadeZone
    {
        public float minX, maxX, floorY;
        public Renderer shadeRenderer;
        public float currentAlpha;
    }

    void Awake()
    {
        Instance = this;
        BuildSelectionRing();
        BuildRoomShadeZones();
    }

    void Start()
    {
        PurgeLegacyBots();

        for (int i = 0; i < idleWanderTimers.Length; i++)
            idleWanderTimers[i] = Random.Range(2.5f, 6.0f);

        SwitchToMember(CrewRosterState.ActiveIndex);
    }

    private void PurgeLegacyBots()
    {
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            if (go == null) continue;
            string n = go.name;
            if ((n.Contains("NPC") || n.Contains("CrewMember") || n.Contains("Bot") || n.Contains("Worker"))
                && go.GetComponentInParent<ShelterPlayerMover>() == null)
            {
                Object.Destroy(go);
            }
        }
    }


    public void SwitchToMember(int index)
    {
        if (members.Count == 0) return;
        int clamped = Mathf.Clamp(index, 0, members.Count - 1);

        for (int i = 0; i < members.Count; i++)
        {
            var m = members[i];
            if (m.root == null || m.mover == null) continue;
            m.mover.IsControlledByPlayer = (i == clamped);
        }

        var activeMember = members[clamped];
        if (activeMember.root != null && Camera.main != null)
        {
            var rig = Camera.main.GetComponent<ShelterCameraRig>();
            if (rig != null) rig.target = activeMember.root.transform;
        }

        if (ringMat != null && CrewRosterState.Active != null)
        {
            Color c = CrewRosterState.Active.SuitTint;
            ringMat.color = c;
            ringMat.SetColor("_EmissionColor", c * 3.0f);
        }
    }

    void Update()
    {
        int activeIdx = Mathf.Clamp(CrewRosterState.ActiveIndex, 0, Mathf.Max(0, members.Count - 1));

        if (selectionRing != null && members.Count > activeIdx && members[activeIdx].root != null)
        {
            Vector3 p = members[activeIdx].root.transform.position;
            selectionRing.transform.position = new Vector3(p.x, p.y + 0.03f, p.z);
            selectionRing.transform.Rotate(0f, 35f * Time.deltaTime, 0f);
        }

        for (int i = 0; i < members.Count; i++)
        {
            if (i == activeIdx) continue;
            var m = members[i];
            if (m.root == null || m.mover == null || m.mover.IsControlledByPlayer) continue;

            idleWanderTimers[i] -= Time.deltaTime;
            if (idleWanderTimers[i] <= 0f)
            {
                idleWanderTimers[i] = Random.Range(5.5f, 11.0f);
                float offsetX = Random.Range(-2.4f, 2.4f);
                float targetX = Mathf.Clamp(m.homePos.x + offsetX, -14.5f, 14.5f);
                m.mover.SetAutonomousTarget(new Vector3(targetX, m.homePos.y, -0.55f));
            }
        }

        UpdateRoomShading();
    }

    private void BuildSelectionRing()
    {
        selectionRing = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        selectionRing.name = "ActiveOperative_Ring";
        selectionRing.transform.SetParent(transform);
        selectionRing.transform.localScale = new Vector3(0.85f, 0.008f, 0.85f);
        Object.Destroy(selectionRing.GetComponent<Collider>());

        Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        ringMat = new Material(sh);
        ringMat.color = new Color(0.2f, 0.9f, 1f, 0.65f);
        ringMat.EnableKeyword("_EMISSION");
        ringMat.SetColor("_EmissionColor", new Color(0.2f, 0.9f, 1f) * 2.5f);
        selectionRing.GetComponent<Renderer>().sharedMaterial = ringMat;
    }

    private void BuildRoomShadeZones()
    {
        // Только реальные подземные/наземные ярусы (без крыши Y=8.0) и точные стены (-15.6, -7.8, 0.0, +7.8, +15.6)
        float[] floors = { -8.0f, -4.0f, 0.0f, 4.0f };
        float[] xSplits = { -15.6f, -7.8f, 0.0f, 7.8f, 15.6f };

        Shader spriteShader = Shader.Find("Sprites/Default");

        foreach (float fy in floors)
        {
            for (int s = 0; s < xSplits.Length - 1; s++)
            {
                float x0 = xSplits[s];
                float x1 = xSplits[s + 1];
                float midX = (x0 + x1) * 0.5f;
                float width = (x1 - x0);

                GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                quad.name = $"RoomShade_Y{fy}_S{s}";
                quad.transform.SetParent(transform);
                quad.transform.position = new Vector3(midX, fy + 1.98f, -1.35f);
                quad.transform.localScale = new Vector3(width, 3.76f, 1f);
                Object.Destroy(quad.GetComponent<Collider>());

                Material m = new Material(spriteShader);
                m.color = new Color(0.02f, 0.04f, 0.07f, 0.58f);

                var rend = quad.GetComponent<Renderer>();
                rend.sharedMaterial = m;

                roomZones.Add(new RoomShadeZone
                {
                    minX = x0,
                    maxX = x1,
                    floorY = fy,
                    shadeRenderer = rend,
                    currentAlpha = 0.58f
                });
            }
        }
    }

    private void UpdateRoomShading()
    {
        foreach (var z in roomZones)
        {
            bool occupied = false;
            foreach (var m in members)
            {
                if (m.root == null) continue;
                Vector3 p = m.root.transform.position;
                if (Mathf.Abs(p.y - (z.floorY + 0.22f)) < 1.8f && p.x >= z.minX && p.x <= z.maxX)
                {
                    occupied = true;
                    break;
                }
            }

            float targetAlpha = occupied ? 0.0f : 0.58f;
            z.currentAlpha = Mathf.MoveTowards(z.currentAlpha, targetAlpha, Time.deltaTime * 2.2f);
            if (z.shadeRenderer != null)
            {
                Color c = z.shadeRenderer.sharedMaterial.color;
                c.a = z.currentAlpha;
                z.shadeRenderer.sharedMaterial.color = c;
                z.shadeRenderer.enabled = z.currentAlpha > 0.01f;
            }
        }
    }
}
