using UnityEngine;

/// <summary>
/// Строительный набор 3D-разреза TWoM × Deus Ex: коробки отсеков, окна с метелью,
/// конусный свет и независимые межотсековые переборки с раздвижными дверями (порталы).
/// </summary>
public static class TwomArchitectureKit
{
    public static GameObject MakeBox(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.position = pos;
        go.transform.localScale = scale;
        var col = go.GetComponent<Collider>();
        if (col != null) { if (Application.isPlaying) Object.Destroy(col); else Object.DestroyImmediate(col); }

        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    public static ShelterBulkheadDoor BuildBulkheadDoor(
        Transform parent, string doorId, string leftRoomId, string rightRoomId,
        float x, float baseY, TwomMaterialLibrary mats, bool locked = false)
    {
        GameObject portal = new GameObject($"Portal_{doorId}");
        portal.transform.SetParent(parent);
        portal.transform.position = new Vector3(x, baseY, 0f);

        MakeBox(portal.transform, "TopHeader", new Vector3(x, baseY + 3.18f, 0.55f), new Vector3(0.30f, 1.24f, 2.55f), mats.CutawayBlack);
        MakeBox(portal.transform, "HeaderTrim", new Vector3(x, baseY + 2.54f, 0.55f), new Vector3(0.34f, 0.08f, 2.60f), mats.DarkSteel);
        MakeBox(portal.transform, "BackJamb", new Vector3(x, baseY + 1.30f, 1.56f), new Vector3(0.30f, 2.52f, 0.42f), mats.CutawayBlack);
        MakeBox(portal.transform, "FrontJamb", new Vector3(x, baseY + 1.30f, -0.46f), new Vector3(0.28f, 2.52f, 0.44f), mats.CutawayBlack);
        MakeBox(portal.transform, "Threshold", new Vector3(x, baseY + 0.03f, 0.55f), new Vector3(0.34f, 0.05f, 2.40f), mats.DarkSteel);

        GameObject leaf = MakeBox(portal.transform, "DoorLeaf", new Vector3(x, baseY + 1.28f, 0.55f), new Vector3(0.12f, 2.46f, 1.58f), mats.DarkSteel);
        GameObject windowSlit = MakeBox(leaf.transform, "DoorSlit", Vector3.zero, new Vector3(1.12f, 0.24f, 0.34f), locked ? mats.AmberGlow : mats.CyanGlow);
        windowSlit.transform.localPosition = new Vector3(0f, 0.22f, 0f);

        MakeBox(portal.transform, "Status_L", new Vector3(x - 0.18f, baseY + 2.72f, 0.55f), new Vector3(0.03f, 0.10f, 0.42f), locked ? mats.AmberGlow : mats.CyanGlow);
        MakeBox(portal.transform, "Status_R", new Vector3(x + 0.18f, baseY + 2.72f, 0.55f), new Vector3(0.03f, 0.10f, 0.42f), locked ? mats.AmberGlow : mats.CyanGlow);

        ShelterBulkheadDoor door = portal.AddComponent<ShelterBulkheadDoor>();
        door.doorId = doorId;
        door.leftRoomId = leftRoomId;
        door.rightRoomId = rightRoomId;
        door.doorX = x;
        door.floorY = baseY;
        door.doorLeaf = leaf.transform;
        door.isLocked = locked;
        return door;
    }
    public static void Build3DPortholeWindow(Transform parent, string name, float x, float y, float w, float h, TwomMaterialLibrary mats)
    {
        float zWall = 1.72f;
        MakeBox(parent, $"{name}_Glass", new Vector3(x, y, zWall + 0.02f), new Vector3(w, h, 0.04f), mats.FrostedGlass);
        MakeBox(parent, $"{name}_FrameTop", new Vector3(x, y + h * 0.5f + 0.08f, zWall - 0.05f), new Vector3(w + 0.32f, 0.18f, 0.24f), mats.CutawayBlack);
        MakeBox(parent, $"{name}_FrameBot", new Vector3(x, y - h * 0.5f - 0.08f, zWall - 0.06f), new Vector3(w + 0.36f, 0.20f, 0.28f), mats.DarkSteel);
        MakeBox(parent, $"{name}_FrameL", new Vector3(x - w * 0.5f - 0.08f, y, zWall - 0.05f), new Vector3(0.18f, h + 0.16f, 0.24f), mats.CutawayBlack);
        MakeBox(parent, $"{name}_FrameR", new Vector3(x + w * 0.5f + 0.08f, y, zWall - 0.05f), new Vector3(0.18f, h + 0.16f, 0.24f), mats.CutawayBlack);
        MakeBox(parent, $"{name}_MullionV", new Vector3(x, y, zWall - 0.01f), new Vector3(0.09f, h, 0.10f), mats.DarkSteel);
        MakeBox(parent, $"{name}_MullionH", new Vector3(x, y + 0.12f, zWall - 0.01f), new Vector3(w, 0.08f, 0.10f), mats.DarkSteel);

        GameObject snowGo = new GameObject($"{name}_BlizzardSnow");
        snowGo.transform.SetParent(parent);
        snowGo.transform.position = new Vector3(x, y + h * 0.36f, zWall - 0.015f);
        ParticleSystem bps = snowGo.AddComponent<ParticleSystem>();
        var bmain = bps.main;
        bmain.startLifetime = new ParticleSystem.MinMaxCurve(0.42f, 0.68f);
        bmain.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.15f);
        bmain.startSize = new ParticleSystem.MinMaxCurve(0.025f, 0.055f);
        bmain.startColor = new Color(0.82f, 0.92f, 1.0f, 0.65f);
        bmain.maxParticles = 40;
        var bem = bps.emission;
        bem.rateOverTime = 24f;
        var bshape = bps.shape;
        bshape.shapeType = ParticleSystemShapeType.Box;
        bshape.scale = new Vector3(w * 0.88f, 0.12f, 0.02f);
        var bvel = bps.velocityOverLifetime;
        bvel.enabled = true;
        bvel.x = new ParticleSystem.MinMaxCurve(0.65f, 1.25f);
        bvel.y = new ParticleSystem.MinMaxCurve(-1.45f, -2.15f);
        bvel.z = new ParticleSystem.MinMaxCurve(0f, 0f);
        snowGo.GetComponent<ParticleSystemRenderer>().sharedMaterial = mats.SoftParticle;
    }

    public static Light AddPointLight(Transform parent, string name, Vector3 pos, Color color, float range, float intensity, bool shadows)
    {
        GameObject lgo = new GameObject(name);
        lgo.transform.SetParent(parent);
        lgo.transform.position = pos;
        Light l = lgo.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = color;
        l.range = range;
        l.intensity = intensity;
        l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
        return l;
    }

    public static Light AddSpotLight(Transform parent, string name, Vector3 pos, Quaternion rot, Color color, float range, float angle, float intensity, bool shadows)
    {
        GameObject lgo = new GameObject(name);
        lgo.transform.SetParent(parent);
        lgo.transform.position = pos;
        lgo.transform.rotation = rot;
        Light l = lgo.AddComponent<Light>();
        l.type = LightType.Spot;
        l.color = color;
        l.range = range;
        l.spotAngle = angle;
        l.intensity = intensity;
        l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
        return l;
    }
}
/// <summary>
/// Умная дверь отсека-портала: связывает два соседних отсека и автоматически
/// раздвигается при приближении бойца на том же этаже.
/// </summary>
public class ShelterBulkheadDoor : MonoBehaviour
{
    public string doorId;
    public string leftRoomId;
    public string rightRoomId;
    public float doorX;
    public float floorY;
    public Transform doorLeaf;
    public bool isLocked;

    private Transform hero;
    private float openAmount;

    private void Start()
    {
        if (doorLeaf == null) doorLeaf = transform.Find("DoorLeaf");
        if (Mathf.Approximately(doorX, 0f) && Mathf.Abs(transform.position.x) > 0.1f)
            doorX = transform.position.x;
        if (Mathf.Approximately(floorY, 0f) && Mathf.Abs(transform.position.y) > 0.1f)
            floorY = transform.position.y;

        var mover = FindFirstObjectByType<ShelterPlayerMover>();
        if (mover != null) hero = mover.transform;
    }

    private void Update()
    {
        if (doorLeaf == null) doorLeaf = transform.Find("DoorLeaf");
        if (doorLeaf == null) return;
        if (hero == null)
        {
            var mover = FindFirstObjectByType<ShelterPlayerMover>();
            if (mover != null) hero = mover.transform;
        }

        bool shouldOpen = false;
        if (!isLocked && hero != null)
        {
            bool sameFloor = 2.1f > Mathf.Abs(hero.position.y - floorY);
            bool closeX = 2.35f > Mathf.Abs(hero.position.x - doorX);
            shouldOpen = sameFloor && closeX;
        }

        float target = shouldOpen ? 1f : 0f;
        openAmount = Mathf.MoveTowards(openAmount, target, Time.deltaTime * 3.8f);

        Vector3 lp = doorLeaf.localPosition;
        lp.z = Mathf.Lerp(0.55f, 1.52f, openAmount);
        doorLeaf.localPosition = lp;

        Vector3 ls = doorLeaf.localScale;
        ls.z = Mathf.Lerp(1.58f, 0.16f, openAmount);
        doorLeaf.localScale = ls;
    }
}
