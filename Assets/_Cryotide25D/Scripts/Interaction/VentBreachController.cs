using System;
using UnityEngine;

namespace Cryotide25D.Interaction
{
    public class VentBreachController : MonoBehaviour
    {
        [SerializeField] private int screwCount = 4;
        [SerializeField] private float baseSecondsPerScrew = 3.2f;
        [SerializeField] private Transform grateCover;

        public bool IsInspected { get; private set; }
        public bool IsBreached { get; private set; }
        public bool IsInspecting => _isInspecting;
        public bool IsQuietWorking => _isWorking && !_activeForce;
        public bool IsForceWorking => _isWorking && _activeForce;
        public int RemovedScrews { get; private set; }
        public int TotalScrews => Mathf.Max(1, screwCount);

        public float QuietProgress01 => Mathf.Clamp01((RemovedScrews + _quietScrewFraction) / TotalScrews);
        public float ForceProgress01 => _forceProgress01;
        public float InspectProgress01 => _inspectProgress01;

        public event Action<string> OnOperativeComment;
        public event Action<float, Vector3> OnNoiseEmitted;
        public event Action OnGrateOpened;

        private bool _isWorking, _isInspecting, _activeForce;
        private float _quietScrewFraction, _forceProgress01, _inspectProgress01;
        private BreachOutcome _outcome;

        public void SetGrateCover(Transform cover) => grateCover = cover;

        public void StartInspect(string operativeId)
        {
            if (IsInspected || IsBreached || _isWorking || _isInspecting) return;
            _isInspecting = true;
        }

        public void StartBreach(BreachToolKind tool, string operativeId, int workbenchTier = 1)
        {
            if (!IsInspected || IsBreached || _isWorking || _isInspecting) return;
            _activeForce = tool == BreachToolKind.MilitaryCrowbar || tool == BreachToolKind.ExosuitGrip;
            var cat = _activeForce ? BreachCategory.Force : BreachCategory.Mechanics;
            _outcome = BreachEfficiencyResolver.Evaluate(cat, tool, operativeId, workbenchTier);
            if (_outcome.SpeedMultiplier <= 0.01f) return;
            _isWorking = true;
        }

        public void CancelWork() { _isWorking = false; _isInspecting = false; }

        private void Update()
        {
            if (!_isWorking && !_isInspecting) return;
            if (Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f || Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f)
            {
                CancelWork();
                return;
            }

            if (_isInspecting)
            {
                _inspectProgress01 = Mathf.Clamp01(_inspectProgress01 + Time.deltaTime / 1.2f);
                if (_inspectProgress01 >= 1f)
                {
                    _isInspecting = false; IsInspected = true;
                    OnOperativeComment?.Invoke($"Винтов: {TotalScrews}. Выберите способ вскрытия.");
                }
                return;
            }

            float stepDur = baseSecondsPerScrew / _outcome.SpeedMultiplier;
            OnNoiseEmitted?.Invoke(_outcome.NoiseRadius, transform.position);

            if (_activeForce)
            {
                _forceProgress01 = Mathf.Clamp01(_forceProgress01 + Time.deltaTime / stepDur);
                if (_forceProgress01 >= 1f) FinishBreach();
            }
            else
            {
                _quietScrewFraction += Time.deltaTime / stepDur;
                if (_quietScrewFraction >= 1f)
                {
                    _quietScrewFraction = 0f;
                    RemovedScrews++;
                    if (RemovedScrews >= TotalScrews) FinishBreach();
                }
            }
        }

        private void FinishBreach()
        {
            _isWorking = false; IsBreached = true;
            if (grateCover != null) grateCover.gameObject.SetActive(false);
            OnGrateOpened?.Invoke();
        }
    }
}
