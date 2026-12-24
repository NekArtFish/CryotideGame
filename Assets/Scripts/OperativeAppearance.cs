using UnityEngine;

public class OperativeAppearance : MonoBehaviour
{
    [Header("Настройка стиля бойца / отряда")]
    [SerializeField] private Color armorBaseColor = new Color(0.85f, 0.88f, 0.92f); // Арктический белый/серый металл
    [SerializeField][Range(0f, 1f)] private float metallic = 0.75f;
    [SerializeField][Range(0f, 1f)] private float smoothness = 0.65f;

    [Header("Неоновая подсветка (визор / индикаторы)")]
    [SerializeField] private Color glowColor = new Color(0.0f, 0.85f, 1.0f); // Холодный циан
    [SerializeField][Range(0f, 5f)] private float glowIntensity = 2.0f;

    private Material _generatedArmorMaterial;
    private Material _generatedGlowMaterial;

    private void Start()
    {
        ApplyStyleToAllParts();
    }

    [ContextMenu("Применить стиль прямо сейчас")]
    public void ApplyStyleToAllParts()
    {
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null) return;

        // Создаем материал брони под URP
        if (_generatedArmorMaterial == null)
        {
            _generatedArmorMaterial = new Material(urpLit);
        }

        _generatedArmorMaterial.SetColor("_BaseColor", armorBaseColor);
        _generatedArmorMaterial.SetFloat("_Metallic", metallic);
        _generatedArmorMaterial.SetFloat("_Smoothness", smoothness);

        // Применяем ко всем мешам на бойце и его экипировке (кроме объектов с тегом Glow/Visor)
        MeshRenderer[] renderers = GetComponentsInChildren<MeshRenderer>(true);
        foreach (MeshRenderer r in renderers)
        {
            if (r.gameObject.name.ToLower().Contains("visor") || r.gameObject.name.ToLower().Contains("glow"))
            {
                ApplyGlowMaterial(r, urpLit);
            }
            else
            {
                r.sharedMaterial = _generatedArmorMaterial;
            }
        }
    }

    private void ApplyGlowMaterial(MeshRenderer targetRenderer, Shader urpLit)
    {
        if (_generatedGlowMaterial == null)
        {
            _generatedGlowMaterial = new Material(urpLit);
        }

        _generatedGlowMaterial.SetColor("_BaseColor", glowColor);
        _generatedGlowMaterial.EnableKeyword("_EMISSION");
        _generatedGlowMaterial.SetColor("_EmissionColor", glowColor * glowIntensity);

        targetRenderer.sharedMaterial = _generatedGlowMaterial;
    }
}
