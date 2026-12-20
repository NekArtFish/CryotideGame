using UnityEngine;

public class OutpostStorage : MonoBehaviour
{
    public static OutpostStorage Instance;

    public int totalTitanium = 0;
    public int totalQuartz = 0;
    public int totalEtherium = 0;

    public int aurexBalance = 120;
    public int lumexBalance = 350;

    public int emergencyPodTier = 1;
    public int armoryTier = 1;
    public int armorTier = 1;
    public bool sector1Cleared = false;
    public int sector1MineTier = 0;
    public int selectedSector = 1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void InitStorage()
    {
        if (Instance == null)
        {
            GameObject go = new GameObject("OutpostStorageManager");
            go.AddComponent(typeof(OutpostStorage));
        }
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadData();
    }

    public void LoadData()
    {
        totalTitanium = PlayerPrefs.GetInt("totalTitanium", 0);
        totalQuartz = PlayerPrefs.GetInt("totalQuartz", 0);
        totalEtherium = PlayerPrefs.GetInt("totalEtherium", 0);

        aurexBalance = PlayerPrefs.GetInt("aurexBalance", 120);
        lumexBalance = PlayerPrefs.GetInt("lumexBalance", 350);

        emergencyPodTier = PlayerPrefs.GetInt("emergencyPodTier", 1);
        armoryTier = PlayerPrefs.GetInt("armoryTier", 1);
        armorTier = PlayerPrefs.GetInt("armorTier", 1);
        sector1Cleared = PlayerPrefs.GetInt("sector1Cleared", 0) == 1;
        sector1MineTier = PlayerPrefs.GetInt("sector1MineTier", 0);
        selectedSector = PlayerPrefs.GetInt("selectedSector", 1);
    }

    public void SaveData()
    {
        PlayerPrefs.SetInt("totalTitanium", totalTitanium);
        PlayerPrefs.SetInt("totalQuartz", totalQuartz);
        PlayerPrefs.SetInt("totalEtherium", totalEtherium);

        PlayerPrefs.SetInt("aurexBalance", aurexBalance);
        PlayerPrefs.SetInt("lumexBalance", lumexBalance);

        PlayerPrefs.SetInt("emergencyPodTier", emergencyPodTier);
        PlayerPrefs.SetInt("armoryTier", armoryTier);
        PlayerPrefs.SetInt("armorTier", armorTier);
        PlayerPrefs.SetInt("sector1Cleared", sector1Cleared ? 1 : 0);
        PlayerPrefs.SetInt("sector1MineTier", sector1MineTier);
        PlayerPrefs.SetInt("selectedSector", selectedSector);
        PlayerPrefs.Save();
    }

    public float GetEmergencySaveRatio()
    {
        return 0.15f + emergencyPodTier * 0.10f;
    }

    public void DepositRunLoot(int ti, int qu, int et, bool fullExtraction, bool killedBoss)
    {
        if (killedBoss)
        {
            sector1Cleared = true;
            lumexBalance += 150;
        }

        float ratio = fullExtraction ? 1.0f : GetEmergencySaveRatio();
        int savedTi = Mathf.RoundToInt(ti * ratio);
        int savedQu = Mathf.RoundToInt(qu * ratio);
        int savedEt = Mathf.RoundToInt(et * ratio);

        int mineTi = sector1MineTier * 12;
        int mineQu = sector1MineTier * 4;

        totalTitanium += savedTi + mineTi;
        totalQuartz += savedQu + mineQu;
        totalEtherium += savedEt;
        if (fullExtraction) lumexBalance += 50;

        SaveData();
    }

    public void ApplyUpgradesToPlayer()
    {
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.baseDamage = Mathf.RoundToInt(35 * (1f + (armoryTier - 1) * 0.15f));
        }
        if (PlayerHealth.Instance != null)
        {
            PlayerHealth.Instance.maxHp = 200 + (armorTier - 1) * 40;
            PlayerHealth.Instance.currentHp = PlayerHealth.Instance.maxHp;
        }
    }
}
