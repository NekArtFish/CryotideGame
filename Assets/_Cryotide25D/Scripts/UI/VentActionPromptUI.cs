using UnityEngine;
using Cryotide25D.Interaction;

namespace Cryotide25D.UI
{
    public class VentActionPromptUI : MonoBehaviour
    {
        public string OperativeId { get; set; } = "Kira";
        public bool HasCrowbar { get; set; }
        public bool HasDriver { get; set; }
        public int WorkbenchTier { get; set; } = 1;

        private float _fanOpen01;

        public void DrawForVent(Vector3 worldPos, VentBreachController breach, bool inRange, bool canFitWeight, System.Action onEnter)
        {
            if (breach == null || Camera.main == null) return;
            // До осмотра не подсвечиваем секрет через полкоридора — только вплотную
            if (!breach.IsInspected && !breach.IsBreached && !inRange) return;

            Vector3 sp = Camera.main.WorldToScreenPoint(worldPos + Vector3.up * 0.92f);
            if (sp.z <= 0f) return;

            bool showFan = inRange && breach.IsInspected && !breach.IsBreached;
            _fanOpen01 = Mathf.MoveTowards(_fanOpen01, showFan ? 1f : 0f, Time.deltaTime * 7.5f);

            Vector2 hub = new(Mathf.Round(Mathf.Clamp(sp.x, 80f, Screen.width - 80f)), Mathf.Round(Mathf.Clamp(Screen.height - sp.y, 60f, Screen.height - 60f)));
            bool ePressed = inRange && Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.E;

            if (!breach.IsInspected && !breach.IsBreached)
            {
                if (CryotideVisorIcon.DrawScreen(hub, 52f, "inspect", "ОСМОТРЕТЬ РЕШЁТКУ", "Оценить винты и состояние люка", breach.IsInspecting, inRange, inRange, breach.InspectProgress01, 1, 1f, breach.IsInspecting) || ePressed)
                {
                    if (ePressed) Event.current.Use();
                    breach.StartInspect(OperativeId);
                }
                return;
            }

            if (!breach.IsBreached)
            {
                if (!inRange)
                {
                    // Уже разведанный люк мягко дышит издалека как маяк
                    CryotideVisorIcon.DrawScreen(hub, 46f, "vent", "ВЕНТИЛЯЦИЯ (РАЗВЕДАНО)", $"Снято винтов: {breach.RemovedScrews}/{breach.TotalScrews}", false, false, false, 1f, 1, 0.72f);
                    return;
                }

                var quietTool = (OperativeId == "Kai" || HasDriver) ? BreachToolKind.PrecisionDriver : BreachToolKind.ImprovisedBlade;
                string quietGlyph = quietTool == BreachToolKind.PrecisionDriver ? "screwdriver" : "blade";
                string quietTitle = quietTool == BreachToolKind.PrecisionDriver ? "ОТКРУТИТЬ ОТВЁРТКОЙ" : "КОВЫРЯТЬ КЛИНКОМ";

                bool canForce = OperativeId == "Boris" || HasCrowbar;
                var forceTool = OperativeId == "Boris" ? BreachToolKind.ExosuitGrip : BreachToolKind.MilitaryCrowbar;
                string forceSub = canForce ? "Быстрый срыв на себя (громкий шум)" : "Требуется лом или Борис";

                Vector2 leftNode = hub + new Vector2(-46f * _fanOpen01, -18f * _fanOpen01);
                Vector2 rightNode = hub + new Vector2(46f * _fanOpen01, -18f * _fanOpen01);
                DrawConnector(hub, leftNode, _fanOpen01);
                DrawConnector(hub, rightNode, _fanOpen01);

                bool showQuietBar = breach.QuietProgress01 > 0.001f;
                if (CryotideVisorIcon.DrawScreen(leftNode, 48f, quietGlyph, quietTitle, $"Винтов: {breach.RemovedScrews}/{breach.TotalScrews} (тихо)", breach.IsQuietWorking, inRange, inRange, breach.QuietProgress01, breach.TotalScrews, _fanOpen01, showQuietBar, VisorTooltipSide.Left) || ePressed)
                {
                    if (ePressed) Event.current.Use();
                    breach.StartBreach(quietTool, OperativeId, WorkbenchTier);
                }

                bool showForceBar = breach.ForceProgress01 > 0.001f;
                if (CryotideVisorIcon.DrawScreen(rightNode, 48f, "force", "СОРВАТЬ КРЫШКУ", forceSub, breach.IsForceWorking, false, inRange && canForce, breach.ForceProgress01, 1, _fanOpen01, showForceBar, VisorTooltipSide.Right))
                    breach.StartBreach(forceTool, OperativeId, WorkbenchTier);
                return;
            }

            bool allowEnter = inRange && OperativeId != "Boris" && canFitWeight;
            string sub = OperativeId == "Boris" ? "Слишком узко для экзоскелета" : (canFitWeight ? "Проползти в соседний отсек" : "Перегруз рюкзака (> 8 кг)");
            if (CryotideVisorIcon.DrawScreen(hub, 52f, "vent", "ВЕНТИЛЯЦИЯ", sub, true, inRange, allowEnter, 1f, 1, inRange ? 1f : 0.72f) || (ePressed && allowEnter))
            {
                if (ePressed) Event.current.Use();
                onEnter?.Invoke();
            }
        }

        private static void DrawConnector(Vector2 a, Vector2 b, float alpha)
        {
            if (alpha <= 0.05f) return;
            Vector2 d = b - a;
            float len = d.magnitude;
            if (len < 2f) return;
            float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            Matrix4x4 prev = GUI.matrix;
            GUIUtility.RotateAroundPivot(ang, a);
            GUI.color = new Color(0.14f, 0.78f, 1f, 0.55f * alpha);
            GUI.DrawTexture(new Rect(a.x, a.y - 0.75f, len, 1.5f), Texture2D.whiteTexture);
            GUI.matrix = prev;
            GUI.color = Color.white;
        }
    }
}
