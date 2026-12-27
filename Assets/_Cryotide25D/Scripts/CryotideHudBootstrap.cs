using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Гарантированный инициализатор всех систем 5-уровневой базы, разведки Frostpunk и мейнфрейма ЯНУС-ПРАЙМ.
/// </summary>
public static class CryotideHudBootstrap
{
    private static bool subscribed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InitBootstrap()
    {
        if (!subscribed) { subscribed = true; SceneManager.sceneLoaded += OnSceneLoaded; }
        EnsureAllSystems();
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => EnsureAllSystems();

    public static void EnsureAllSystems()
    {
        if (Object.FindFirstObjectByType<DevCheatOverlay>() == null)
        {
            var dev = new GameObject("Cryotide_DevCheatOverlay");
            Object.DontDestroyOnLoad(dev);
            dev.AddComponent<DevCheatOverlay>();
        }

        if (Object.FindFirstObjectByType<ShelterPlayerMover>() != null)
        {
            if (Object.FindFirstObjectByType<ShelterComplexExpander>() == null)
                new GameObject("Shelter_ComplexExpander").AddComponent<ShelterComplexExpander>();
            if (Object.FindFirstObjectByType<OperativeVitalsSystem>() == null)
                new GameObject("Shelter_OperativeVitals").AddComponent<OperativeVitalsSystem>();
            if (Object.FindFirstObjectByType<SectorZeroBreachModule>() == null)
                new GameObject("Shelter_SectorZeroBreach").AddComponent<SectorZeroBreachModule>();
            if (Object.FindFirstObjectByType<BlueprintGridAndSolarisModule>() == null)
                new GameObject("Shelter_BlueprintSolaris").AddComponent<BlueprintGridAndSolarisModule>();
            if (Object.FindFirstObjectByType<FrostpunkReconModule>() == null)
                new GameObject("Shelter_FrostpunkRecon").AddComponent<FrostpunkReconModule>();
            if (Object.FindFirstObjectByType<JanusPrimeMainframeModule>() == null)
                new GameObject("Shelter_JanusPrimeMainframe").AddComponent<JanusPrimeMainframeModule>();
            if (Object.FindFirstObjectByType<CrewSquadSwitcherHUD>() == null)
                new GameObject("CrewSquad_HUD").AddComponent<CrewSquadSwitcherHUD>();
            if (Object.FindFirstObjectByType<ShelterCrisisAndDictaphoneHUD>() == null)
                new GameObject("Shelter_CrisisHUD").AddComponent<ShelterCrisisAndDictaphoneHUD>();
            if (Object.FindFirstObjectByType<ShelterAutomationModule>() == null)
                new GameObject("Shelter_AutoHUD").AddComponent<ShelterAutomationModule>();
            if (Object.FindFirstObjectByType<ShelterNightWatchSystem>() == null)
                new GameObject("Shelter_WatchHUD").AddComponent<ShelterNightWatchSystem>();
            if (Object.FindFirstObjectByType<ShelterFinaleController>() == null)
                new GameObject("Shelter_FinaleHUD").AddComponent<ShelterFinaleController>();
            if (Object.FindFirstObjectByType<ShelterFurnitureAndWings>() == null)
                new GameObject("Shelter_Furniture").AddComponent<ShelterFurnitureAndWings>();

            if (Object.FindFirstObjectByType<PolarTraderStation>() == null)
            {
                var tr = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                tr.name = "Polar_Trader_NPC";
                tr.transform.position = new Vector3(11.8f, 0.90f, -0.35f);
                tr.transform.localScale = new Vector3(0.75f, 0.9f, 0.75f);
                tr.GetComponent<Collider>().isTrigger = true;
                tr.GetComponent<Renderer>().material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard")) { color = new Color(0.58f, 0.36f, 0.14f) };
                tr.AddComponent<PolarTraderStation>();
            }
        }
    }
}
