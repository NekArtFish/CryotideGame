using UnityEngine;

/// <summary>
/// Гигантский центральный мейнфрейм «ЯНУС-ПРАЙМ» в бункере (Y = -8.0): пробуждается после вскрытия SECTOR ZERO.
/// </summary>
public class JanusPrimeMainframeModule : MonoBehaviour
{
    public static bool IsPrimeOnline => ShelterComplexExpander.SectorZeroOpened;

    private GameObject mainframeRoot;
    private Renderer bigCenterScreen;
    private readonly Renderer[] miniScreens = new Renderer[68];
    private Material matBigOn, matBigOff, matMiniCyan, matMiniAmber, matMiniOff;
    private bool lastOnlineState;
    private bool spawned;

    void Start() => Invoke(nameof(BuildMainframeVisuals), 0.25f);

    private void BuildMainframeVisuals()
    {
        if (spawned) return;
        spawned = true;

        Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material rackMat = new Material(lit) { color = new Color(0.07f, 0.10f, 0.14f) };
        rackMat.SetFloat("_Metallic", 0.80f);

        matBigOn = JanusVisualPolisher.CreateGlowMat(new Color(0.14f, 0.90f, 1f), 2.5f);
        matBigOff = JanusVisualPolisher.CreateGlowMat(new Color(0.12f, 0.18f, 0.24f), 0.35f);
        matMiniCyan = JanusVisualPolisher.CreateGlowMat(new Color(0.16f, 0.76f, 0.96f), 1.8f);
        matMiniAmber = JanusVisualPolisher.CreateGlowMat(new Color(1f, 0.58f, 0.10f), 1.8f);
        matMiniOff = JanusVisualPolisher.CreateGlowMat(new Color(0.08f, 0.12f, 0.16f), 0.25f);

        mainframeRoot = new GameObject("JanusPrime_CenterWall");
        mainframeRoot.transform.SetParent(transform);
        mainframeRoot.transform.position = new Vector3(0f, -6.05f, 1.48f);

        GameObject wallFrame = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(wallFrame.GetComponent<Collider>());
        wallFrame.transform.SetParent(mainframeRoot.transform);
        wallFrame.transform.localPosition = Vector3.zero;
        wallFrame.transform.localScale = new Vector3(7.4f, 3.65f, 0.42f);
        wallFrame.GetComponent<Renderer>().sharedMaterial = rackMat;

        GameObject centerScr = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(centerScr.GetComponent<Collider>());
        centerScr.transform.SetParent(mainframeRoot.transform);
        centerScr.transform.localPosition = new Vector3(0f, 0.15f, -0.24f);
        centerScr.transform.localScale = new Vector3(2.4f, 1.85f, 0.05f);
        bigCenterScreen = centerScr.GetComponent<Renderer>();

        int idx = 0;
        for (int side = -1; 1 >= side; side += 2)
            for (int row = 0; 6 > row; row++)
                for (int col = 0; 6 > col && 68 > idx; col++)
                {
                    if (row == 5 && col > 3) continue;
                    GameObject ms = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    Destroy(ms.GetComponent<Collider>());
                    ms.transform.SetParent(mainframeRoot.transform);
                    ms.transform.localPosition = new Vector3(side * (1.52f + col * 0.34f), 1.25f - row * 0.44f, -0.23f);
                    ms.transform.localScale = new Vector3(0.26f, 0.32f, 0.04f);
                    miniScreens[idx++] = ms.GetComponent<Renderer>();
                }
        ApplyScreenMaterials(true);
    }

    void Update()
    {
        if (bigCenterScreen != null && lastOnlineState != IsPrimeOnline)
            ApplyScreenMaterials(false);
    }

    private void ApplyScreenMaterials(bool force)
    {
        lastOnlineState = IsPrimeOnline;
        bigCenterScreen.sharedMaterial = IsPrimeOnline ? matBigOn : matBigOff;
        for (int i = 0; 68 > i; i++)
            if (miniScreens[i] != null)
                miniScreens[i].sharedMaterial = !IsPrimeOnline ? matMiniOff : (i % 7 == 0 ? matMiniAmber : matMiniCyan);
    }
}
