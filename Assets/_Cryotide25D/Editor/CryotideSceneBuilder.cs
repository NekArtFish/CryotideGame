using UnityEngine;
using UnityEditor;

public class CryotideSceneBuilder
{
    [MenuItem("Cryotide/1. Собрать Станции Базы (Реактор, Янус, Шлюз)")]
    public static void BuildShelterStations()
    {
        GameObject shelter = GameObject.Find("AURORA_SITE_7");
        if (shelter == null) shelter = new GameObject("AURORA_SITE_7");

        CreateStation(
            shelter.transform, "Reactor_Core", PrimitiveType.Cylinder,
            new Vector3(-6.2f, 0.7f, 0.5f), new Vector3(1.4f, 1.3f, 1.4f),
            "РЕАКТОР ТАЛАССЫ", "[E] Стабилизировать давление (3 сек)", 3f,
            new Color(1f, 0.42f, 0f),
            "Давление Талассы стабилизировано. Температура на базе +18°C."
        );

        CreateStation(
            shelter.transform, "Janus_Terminal", PrimitiveType.Cube,
            new Vector3(1.8f, 3.3f, 0.4f), new Vector3(1.5f, 1.1f, 0.8f),
            "ТЕРМИНАЛ «ЯНУС»", "[E] Установить связь с глубиной (2 сек)", 2f,
            new Color(0f, 0.85f, 1f),
            "ЯНУС: «Связь установлена, Кира. Давление на глубине -5,000 м растёт»."
        );

        CreateStation(
            shelter.transform, "Expedition_Airlock", PrimitiveType.Cube,
            new Vector3(6.8f, 1.0f, 0.2f), new Vector3(0.6f, 2.6f, 2.5f),
            "ГЕРМОШЛЮЗ ВЫЛАЗКИ", "[E] Подготовить снаряжение для рейда (2 сек)", 2f,
            new Color(0.2f, 1f, 0.6f),
            "Шлюз разблокирован. Снаряжение готово к выходу в сектор."
        );

        Debug.Log("✅ Все 3 станции базы AURORA SITE 7 автоматически созданы и настроены!");
    }

    [MenuItem("Cryotide/2. Собрать Боевой Коридор Вылазки (Sector_B7)")]
    public static void BuildSectorB7()
    {
        GameObject old = GameObject.Find("SECTOR_B7");
        if (old != null) Object.DestroyImmediate(old);

        GameObject level = new GameObject("SECTOR_B7");

        CreateBlock(level.transform, "Corridor_Floor", new Vector3(0, -0.25f, 0), new Vector3(26, 0.5f, 5));
        CreateBlock(level.transform, "Corridor_Ceiling", new Vector3(0, 4.5f, 0), new Vector3(26, 0.5f, 5));
        CreateBlock(level.transform, "Corridor_BackWall", new Vector3(0, 2.1f, 2.2f), new Vector3(26, 4.8f, 0.5f));
        CreateBlock(level.transform, "Stealth_Cover", new Vector3(-2.5f, 0.6f, -0.3f), new Vector3(1.6f, 1.2f, 1.2f));
        CreateBlock(level.transform, "Exit_Airlock", new Vector3(-11.5f, 1.3f, 0), new Vector3(0.6f, 2.6f, 2.5f));

        CreateLight(level.transform, "Airlock_BlueLight", new Vector3(-9.5f, 3.2f, -0.5f), new Color(0f, 0.8f, 1f), 14f);
        CreateLight(level.transform, "Alert_RedLight", new Vector3(4.5f, 3.4f, -0.5f), new Color(1f, 0.15f, 0.1f), 18f);

        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = "Aegis_Patrol_Droid";
        enemy.transform.SetParent(level.transform);
        enemy.transform.position = new Vector3(5.5f, 0.95f, 0f);
        enemy.transform.localScale = new Vector3(0.6f, 0.95f, 0.6f);

        GameObject loot = GameObject.CreatePrimitive(PrimitiveType.Cube);
        loot.name = "Aegis_Supply_Crate";
        loot.transform.SetParent(level.transform);
        loot.transform.position = new Vector3(8.5f, 0.45f, 0f);
        loot.transform.localScale = new Vector3(1.1f, 0.9f, 1.1f);

        GameObject hero = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        hero.name = "Kira_Expedition";
        hero.transform.SetParent(level.transform);
        hero.transform.position = new Vector3(-9.5f, 0.9f, 0f);
        hero.transform.localScale = new Vector3(0.5f, 0.9f, 0.5f);

        var controller = hero.AddComponent<ExpeditionHeroController>();
        controller.enemyTarget = enemy.transform;
        controller.lootContainer = loot.transform;

        if (Camera.main != null)
        {
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = new Color(0.02f, 0.04f, 0.08f);
            Camera.main.transform.position = new Vector3(-8f, 2.2f, -11.5f);
            Camera.main.transform.rotation = Quaternion.identity;
        }

        Debug.Log("✅ Боевой коридор SECTOR B7 с лучом «Сизигия» и добычей собран!");
    }

    private static void CreateStation(
        Transform parent, string objName, PrimitiveType type,
        Vector3 pos, Vector3 scale, string title, string hint,
        float duration, Color color, string message)
    {
        Transform existing = parent.Find(objName);
        if (existing != null) Object.DestroyImmediate(existing.gameObject);

        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = objName;
        obj.transform.SetParent(parent);
        obj.transform.localPosition = pos;
        obj.transform.localScale = scale;

        var interact = obj.AddComponent<ShelterInteractable>();
        interact.stationTitle = title;
        interact.actionHint = hint;
        interact.workDuration = duration;
        interact.accentColor = color;
        interact.resultMessage = message;
    }

    private static void CreateBlock(Transform parent, string name, Vector3 pos, Vector3 scale)
    {
        GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cube);
        b.name = name;
        b.transform.SetParent(parent);
        b.transform.localPosition = pos;
        b.transform.localScale = scale;
    }

    private static void CreateLight(Transform parent, string name, Vector3 pos, Color color, float intensity)
    {
        GameObject l = new GameObject(name);
        l.transform.SetParent(parent);
        l.transform.localPosition = pos;
        Light light = l.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.range = 12f;
        light.intensity = intensity;
    }
}
