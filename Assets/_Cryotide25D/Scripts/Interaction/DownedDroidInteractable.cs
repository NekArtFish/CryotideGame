using System;
using UnityEngine;

namespace Cryotide25D.Interaction
{
    public enum DroidRadioState { Active, JammedOneCycle, SpoofedLoop }

    public class DownedDroidInteractable : MonoBehaviour
    {
        public bool IsLooted { get; private set; }
        public bool HasRecoverableArrow { get; set; }
        public DroidRadioState RadioState { get; private set; } = DroidRadioState.Active;
        public float SearchProgress01 { get; private set; }
        public bool IsSearching { get; private set; }

        public bool JammedCycleTriggered { get; set; }
        public float RepeatCheckTimer { get; set; }

        private string _containerId;

        private void Awake() => _containerId = $"DroidBody_{System.Guid.NewGuid():N}";


        public void StartOrOpenLoot()
        {
            if (IsLooted) { OpenDroidLootWindow(); return; }
            IsSearching = true;
        }

        public void CancelSearch() { IsSearching = false; }

        public void ApplyRadioAction(bool isKai)
        {
            if (RadioState != DroidRadioState.Active) return;
            RadioState = isKai ? DroidRadioState.SpoofedLoop : DroidRadioState.JammedOneCycle;
        }

        public bool TryExtractArrow()
        {
            if (!HasRecoverableArrow) return false;
            HasRecoverableArrow = false;
            SyzygyBowCombat.CurrentArrows = Mathf.Min(5, SyzygyBowCombat.CurrentArrows + 1);
            return true;
        }

        private void OpenDroidLootWindow()
        {
            var initial = new[]
            {
                new ExpeditionBagData.ItemSlot { name = "Титановый лом", kg = 1.4f },
                new ExpeditionBagData.ItemSlot { name = "Энергоячейка «Талассы»", kg = 0.8f },
                new ExpeditionBagData.ItemSlot { name = "Чип-ключ «Эгиды»", kg = 0.2f }
            };
            TwoPanelLootOverlay.OpenContainer(_containerId, "🤖 КОРПУС ДРОИДА «ЭГИДЫ»", 4, initial, GetComponent<Renderer>());
        }

        private void Update()
        {
            if (!IsSearching || IsLooted) return;
            if (Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f || Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f)
            {
                CancelSearch();
                return;
            }

            SearchProgress01 = Mathf.Clamp01(SearchProgress01 + Time.deltaTime / 2.2f);
            if (SearchProgress01 >= 1f)
            {
                IsSearching = false;
                IsLooted = true;
                OpenDroidLootWindow();
            }
        }
    }
}
