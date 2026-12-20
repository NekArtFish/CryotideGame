using UnityEngine;
using UnityEngine.SceneManagement;

public class OutpostBaseUI : MonoBehaviour
{
    public static OutpostBaseUI Instance;
    public static bool isBaseOpen = false;

    void Awake()
    {
        Instance = this;
        isBaseOpen = false;
    }

    void Start()
    {
        if (OutpostStorage.Instance != null)
        {
            OutpostStorage.Instance.ApplyUpgradesToPlayer();
        }
    }

    public static void OpenBase()
    {
        isBaseOpen = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene("OutpostBase");
    }

    void OnGUI()
    {
        if (PlayerHealth.Instance != null && !PlayerHealth.Instance.isDead && !ExtractionPod.isExtracted && !ExtractionPod.isMissedPod)
        {
            if (GUI.Button(new Rect(Screen.width - 175f, 145f, 150f, 34f), "На Аванпост"))
            {
                OpenBase();
            }
        }
    }
}
