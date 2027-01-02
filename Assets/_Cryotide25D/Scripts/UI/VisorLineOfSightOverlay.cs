using UnityEngine;
using UnityEngine.Rendering;

namespace Cryotide25D.UI
{
    public class VisorLineOfSightOverlay : MonoBehaviour
    {
        public static int ScannerTier = 1;

        private HeroLocomotion25D _hero;
        private Material _pulseMat;
        private MeshRenderer _quadRenderer;
        private MaterialPropertyBlock _mpb;

        private float _lastClipY = 999f;
        private Vector4 _lastStairWin = new(999f, 0f, 0f, 0f);

        private void Start()
        {
            _hero = FindFirstObjectByType(typeof(HeroLocomotion25D)) as HeroLocomotion25D;
            var sh = Shader.Find("Cryotide/TopoPulse");
            if (sh == null) return;

            _pulseMat = new Material(sh);
            _mpb = new MaterialPropertyBlock();

            var cam = Camera.main;
            if (cam != null)
            {
                cam.depthTextureMode |= DepthTextureMode.Depth;
                var oldChildren = cam.GetComponentsInChildren(typeof(MeshRenderer), true);
                for (int i = 0; i < oldChildren.Length; i++)
                    if (oldChildren[i].gameObject.name == "Cryotide_TopoPulse_Pass")
                        Destroy(oldChildren[i].gameObject);

                var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                quad.name = "Cryotide_TopoPulse_Pass";
                Destroy(quad.GetComponent(typeof(Collider)));
                quad.transform.SetParent(cam.transform, false);
                quad.transform.localPosition = new Vector3(0f, 0f, cam.nearClipPlane + 0.05f);
                quad.transform.localScale = new Vector3(4f, 4f, 1f);
                _quadRenderer = quad.GetComponent(typeof(MeshRenderer)) as MeshRenderer;
                _quadRenderer.material = _pulseMat;
                _quadRenderer.shadowCastingMode = ShadowCastingMode.Off;
                _quadRenderer.receiveShadows = false;
                _quadRenderer.enabled = false;
            }
        }

        private void LateUpdate()
        {
            if (_hero == null)
            {
                _hero = FindFirstObjectByType(typeof(HeroLocomotion25D)) as HeroLocomotion25D;
                if (_hero == null) return;
            }
            if (_pulseMat == null || _quadRenderer == null) return;

            bool scanActive = UltraCompassScanner.ActiveTimer > 0f;
            _quadRenderer.enabled = scanActive;
            if (!scanActive) return;

            Vector3 origin = _hero.transform.position + Vector3.up * 1.25f;
            float maxR = GetTierRadius();
            float waveR = maxR * Mathf.Clamp01(UltraCompassScanner.WaveProgress01);

            float clipY = 999f;
            Vector4 stairWin = new(999f, 0f, 0f, 0f);
            if (ScannerTier == 1)
                VisorOcclusionSolver.ComputeCeilingAndStairOpening(origin, _hero.transform, out clipY, out stairWin);

            _lastClipY = clipY;
            _lastStairWin = stairWin;
            VisorHoloTagsHUD.DrawDebugRays(origin, maxR, clipY, stairWin);

            ApplyShaderParams(origin, waveR, maxR, clipY, stairWin);
        }

        private void ApplyShaderParams(Vector3 origin, float waveR, float maxR, float clipY, Vector4 stairWin)
        {
            Vector4 origVec = new(origin.x, origin.y, origin.z, 1f);
            _pulseMat.SetVector("_Origin", origVec);
            _pulseMat.SetFloat("_WaveRadius", waveR);
            _pulseMat.SetFloat("_MaxRadius", maxR);
            _pulseMat.SetFloat("_Fade", UltraCompassScanner.Fade01);
            _pulseMat.SetFloat("_ClipAboveY", clipY);
            _pulseMat.SetVector("_StairWindow", stairWin);

            _mpb ??= new MaterialPropertyBlock();
            _quadRenderer.GetPropertyBlock(_mpb);
            _mpb.SetVector("_Origin", origVec);
            _mpb.SetFloat("_WaveRadius", waveR);
            _mpb.SetFloat("_MaxRadius", maxR);
            _mpb.SetFloat("_Fade", UltraCompassScanner.Fade01);
            _mpb.SetFloat("_ClipAboveY", clipY);
            _mpb.SetVector("_StairWindow", stairWin);
            _quadRenderer.SetPropertyBlock(_mpb);
        }

        private float GetTierRadius() => ScannerTier == 1 ? 15f : (ScannerTier == 2 ? 30f : 65f);

        void OnDestroy() { if (_pulseMat != null) Destroy(_pulseMat); }

        void OnGUI()
        {
            float waveR = GetTierRadius() * Mathf.Clamp01(UltraCompassScanner.WaveProgress01);
            VisorHoloTagsHUD.DrawHUD(_hero, ScannerTier, waveR, _lastClipY, _lastStairWin);
        }
    }
}
