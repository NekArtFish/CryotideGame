using UnityEngine;

/// <summary>
/// Точка входа модульного 3D-разреза станции TWoM × Deus Ex (наземная станция + бункер SECTOR ZERO).
/// </summary>
public static class ShelterLeftWingCutawayBuilder
{
    public static TwomMaterialLibrary SharedMaterials { get; private set; }

    public static void BuildLeftHalfShowcase(Transform root, Material baseSteelMat, Shader lit)
    {
        SharedMaterials = new TwomMaterialLibrary(lit);
        StationUpperRoomsBuilder.Build(root, SharedMaterials);
        SectorZeroRoomsBuilder.Build(root, SharedMaterials);
    }
}

public class DioramaFireFlicker : MonoBehaviour
{
    public Light targetLight;
    public float baseIntensity = 3.8f;

    private void Update()
    {
        if (targetLight == null) return;
        float boost = SectorZeroBreachModule.HeaterBoosted ? 1.55f : 1.0f;
        float n1 = Mathf.PerlinNoise(Time.time * 4.2f, 1.3f);
        float n2 = Mathf.PerlinNoise(Time.time * 11.5f, 7.1f);
        targetLight.intensity = baseIntensity * boost * (0.86f + n1 * 0.22f + n2 * 0.10f);
    }
}
