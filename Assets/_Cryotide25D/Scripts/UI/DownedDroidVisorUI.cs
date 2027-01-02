using UnityEngine;
using Cryotide25D.Interaction;

namespace Cryotide25D.UI
{
    public static class DownedDroidVisorUI
    {
        private static float _fan01;
        private static bool _fanExpanded;
        private static DownedDroidInteractable _activeDroid;

        public static void DrawForDroid(DownedDroidInteractable droid, string opId, bool inRange, bool isDragged, System.Action onToggleDrag, System.Action<string> onToast)
        {
            if (droid == null || Camera.main == null || !inRange)
            {
                _fanExpanded = false;
                _fan01 = 0f;
                _activeDroid = null;
                return;
            }

            if (_activeDroid != droid) { _activeDroid = droid; _fanExpanded = false; _fan01 = 0f; }

            // Если игрок пошёл по WASD — веер сам сворачивается, не мешая движению
            if (_fanExpanded && !droid.IsSearching && (Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f || Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f))
                _fanExpanded = false;

            Vector3 sp = Camera.main.WorldToScreenPoint(droid.transform.position + Vector3.up * 0.85f);
            if (sp.z <= 0f) return;

            Vector2 hub = new(Mathf.Round(Mathf.Clamp(sp.x, 90f, Screen.width - 90f)), Mathf.Round(Mathf.Clamp(Screen.height - sp.y, 70f, Screen.height - 70f)));

            if (isDragged)
            {
                _fanExpanded = false;
                if (CryotideVisorIcon.DrawScreen(hub, 50f, "force", "ОТПУСТИТЬ КОРПУС [F]", "Спрячьте тело в тень от патрулей", true, true, true, 1f, 1))
                    onToggleDrag?.Invoke();
                return;
            }

            // Шаг 1: Пока игрок сам не открыл веер — висит ОДИН компактный ромб, мимо которого можно спокойно пробежать
            if (!_fanExpanded)
            {
                _fan01 = 0f;
                bool eKey = Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.E;
                if (CryotideVisorIcon.DrawScreen(hub, 48f, "inspect", "КОРПУС ДРОИДА", "Раскрыть действия [E / ЛКМ]", false, true, true, 1f, 1) || eKey)
                {
                    if (eKey) Event.current.Use();
                    _fanExpanded = true;
                }
                return;
            }

            // Шаг 2: Веер раскрыт по желанию игрока
            _fan01 = Mathf.MoveTowards(_fan01, 1f, Time.unscaledDeltaTime * 8.5f);

            Vector2 pSearch = hub + new Vector2(-54f * _fan01, -10f * _fan01);
            Vector2 pRadio = hub + new Vector2(-22f * _fan01, -48f * _fan01);
            Vector2 pArrow = hub + new Vector2(22f * _fan01, -48f * _fan01);
            Vector2 pDrag = hub + new Vector2(54f * _fan01, -10f * _fan01);

            string searchTitle = droid.IsLooted ? "ОТКРЫТЬ КОРПУС" : "ОБЫСКАТЬ КОРПУС";
            string searchSub = droid.IsLooted ? "Осмотреть содержимое корпуса [E]" : "Вскрыть отсек и забрать детали";
            if (CryotideVisorIcon.DrawScreen(pSearch, 46f, "box", searchTitle, searchSub, droid.IsSearching, true, true, droid.SearchProgress01, 3, _fan01, droid.SearchProgress01 > 0.01f && !droid.IsLooted, VisorTooltipSide.Left))
                droid.StartOrOpenLoot();

            bool isKai = opId == "Kai";
            bool radioReady = droid.RadioState == DroidRadioState.Active;
            string rTitle = isKai ? "ЗАМКНУТЬ ЦИКЛ РАЦИИ" : "ЗАГЛУШИТЬ МАЯК";
            string rSub = !radioReady ? (droid.RadioState == DroidRadioState.SpoofedLoop ? "Цикл замкнут (штаб обманут)" : "Сигнал перекрыт до опроса")
                        : (isKai ? "Вечный спуфинг: тревоги не будет" : "Отсрочка на 60 сек после опроса штаба");
            if (CryotideVisorIcon.DrawScreen(pRadio, 44f, "radio", rTitle, rSub, !radioReady, true, radioReady, 1f, 1, _fan01, false, VisorTooltipSide.Left))
            {
                droid.ApplyRadioAction(isKai);
                onToast?.Invoke(isKai ? "Кай: «Цикл транспондера замкнут — штаб слышит тишину»." : "Маяк дроида заглушен до планового опроса.");
            }

            if (droid.HasRecoverableArrow)
            {
                if (CryotideVisorIcon.DrawScreen(pArrow, 44f, "arrow", "ИЗВЛЕЧЬ СТРЕЛУ", "Вернуть титановую стрелу в колчан", true, true, true, 1f, 1, _fan01, false, VisorTooltipSide.Right))
                {
                    if (droid.TryExtractArrow()) onToast?.Invoke("Титановая стрела возвращена в колчан.");
                }
            }

            if (CryotideVisorIcon.DrawScreen(pDrag, 46f, "force", "ТАЩИТЬ В ТЕНЬ [F]", "Убрать корпус с линии обзора дронов", false, true, true, 1f, 1, _fan01, false, VisorTooltipSide.Right))
                onToggleDrag?.Invoke();
        }
    }
}
