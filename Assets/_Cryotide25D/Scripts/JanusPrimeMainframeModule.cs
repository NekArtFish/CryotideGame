using UnityEngine;

/// <summary>
/// Эволюция терминала «Янус»: портативный пульт наверху -> гигантский мейнфрейм «ЯНУС-ПРАЙМ» на Y = -8.0!
/// </summary>
public class JanusPrimeMainframeModule : MonoBehaviour
{
    public static bool IsPrimeOnline => ShelterComplexExpander.SectorZeroOpened;

    private GameObject mainframeRoot;
    private Renderer bigCenterScreen;
    private readonly Renderer[] miniScreens = new Renderer[68];
    private bool spawned;

    void Start() => Invoke(nameof(BuildMainframeVisuals), 0.25f);

    private void BuildMainframeVisuals()
    {
        if (spawned) return;
        spawned = true;

        Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material rackMat = new Material(lit) { color = new Color(0.07f, 0.10f, 0.14f) };
        rackMat.SetFloat("_Metallic", 0.80f);

        // 1. Портативный полевой терминал «Янус-М1» наверху (Y = +4.0, X = +3.5)
        GameObject fieldUnit = GameObject.CreatePrimitive(PrimitiveType.Cube);
        fieldUnit.name = "Janus_M1_FieldUnit";
        fieldUnit.transform.SetParent(transform);
        fieldUnit.transform.position = new Vector3(3.5f, 4.45f, 1.15f);
        fieldUnit.transform.localScale = new Vector3(1.1f, 0.9f, 0.65f);
        fieldUnit.GetComponent<Renderer>().material = JanusVisualPolisher.CreateGlowMat(new Color(0.22f, 0.78f, 1f), 1.3f);

        // 2. Гигантский центральный мейнфрейм «ЯНУС-ПРАЙМ» в центре 4-го яруса (X = 0.0, Y = -8.0, Z = 1.48)
        mainframeRoot = new GameObject("JanusPrime_CenterWall");
        mainframeRoot.transform.SetParent(transform);
        mainframeRoot.transform.position = new Vector3(0f, -6.05f, 1.48f);

        GameObject wallFrame = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(wallFrame.GetComponent<Collider>());
        wallFrame.transform.SetParent(mainframeRoot.transform);
        wallFrame.transform.localPosition = Vector3.zero;
        wallFrame.transform.localScale = new Vector3(7.4f, 3.65f, 0.42f);
        wallFrame.GetComponent<Renderer>().material = rackMat;

        GameObject centerScr = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(centerScr.GetComponent<Collider>());
        centerScr.transform.SetParent(mainframeRoot.transform);
        centerScr.transform.localPosition = new Vector3(0f, 0.15f, -0.24f);
        centerScr.transform.localScale = new Vector3(2.4f, 1.85f, 0.05f);
        bigCenterScreen = centerScr.GetComponent<Renderer>();

        int idx = 0;
        for (int side = -1; 1 >= side; side += 2)
        {
            for (int row = 0; 6 > row; row++)
            {
                for (int col = 0; 6 > col && 68 > idx; col++)
                {
                    if (row == 5 && col > 3) continue;
                    GameObject ms = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    Destroy(ms.GetComponent<Collider>());
                    ms.transform.SetParent(mainframeRoot.transform);
                    float mx = side * (1.52f + col * 0.34f);
                    float my = 1.25f - row * 0.44f;
                    ms.transform.localPosition = new Vector3(mx, my, -0.23f);
                    ms.transform.localScale = new Vector3(0.26f, 0.32f, 0.04f);
                    miniScreens[idx++] = ms.GetComponent<Renderer>();
                }
            }
        }
        UpdateScreens();
    }

    void Update() => UpdateScreens();

    private void UpdateScreens()
    {
        if (bigCenterScreen == null) return;
        Color mainCol = IsPrimeOnline ? new Color(0.14f, 0.90f, 1f) : new Color(0.12f, 0.18f, 0.24f);
        bigCenterScreen.material = JanusVisualPolisher.CreateGlowMat(mainCol, IsPrimeOnline ? 2.5f : 0.35f);

        for (int i = 0; 68 > i; i++)
        {
            if (miniScreens[i] == null) continue;
            bool amberAccent = (i % 7 == 0);
            Color c = IsPrimeOnline
                ? (amberAccent ? new Color(1f, 0.58f, 0.10f) : new Color(0.16f, 0.76f, 0.96f))
                : new Color(0.08f, 0.12f, 0.16f);
            miniScreens[i].material = JanusVisualPolisher.CreateGlowMat(c, IsPrimeOnline ? 1.8f : 0.25f);
        }
    }
}
