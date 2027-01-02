using UnityEngine;

namespace Cryotide25D.Interaction
{
    public enum BreachCategory { Mechanics, Electronics, Force }

    public enum BreachToolKind
    {
        ImprovisedBlade,   // Подручный клинок (медленно, тихо, бесплатно)
        PrecisionDriver,   // Отвёртка / встроенный инструмент Кая
        ThalassaServoTool, // Прокачанная серво-отвёртка «Талассы» (с прочностью)
        MilitaryCrowbar,   // Армейский лом (быстро, шумно, с прочностью)
        ExosuitGrip,       // Гидравлика экзоскелета Бориса (срыв на себя, шумно)
        SpikeDecryptor     // Дешифратор Кая или одноразовый спайк
    }

    public readonly struct BreachOutcome
    {
        public readonly float SpeedMultiplier;
        public readonly float NoiseRadius;
        public readonly bool ConsumesDurability;

        public BreachOutcome(float speed, float noise, bool consumes)
        {
            SpeedMultiplier = speed;
            NoiseRadius = noise;
            ConsumesDurability = consumes;
        }
    }

    public static class BreachEfficiencyResolver
    {
        public static BreachOutcome Evaluate(
            BreachCategory category,
            BreachToolKind tool,
            string operativeId,
            int workbenchTier = 1)
        {
            float speed = 1f;
            float noise = 3.5f;
            bool consumes = false;

            switch (tool)
            {
                case BreachToolKind.ImprovisedBlade:
                    speed = 0.45f; noise = 2.2f;
                    break;
                case BreachToolKind.PrecisionDriver:
                    speed = operativeId == "Kai" ? 2.1f : 1.4f;
                    noise = 1.6f;
                    consumes = operativeId != "Kai";
                    break;
                case BreachToolKind.ThalassaServoTool:
                    speed = 1.8f + Mathf.Clamp(workbenchTier - 1, 0, 2) * 0.55f;
                    noise = Mathf.Max(0.8f, 1.5f - (workbenchTier - 1) * 0.35f);
                    consumes = workbenchTier < 3;
                    break;
                case BreachToolKind.MilitaryCrowbar:
                    speed = 2.6f; noise = 11.5f; consumes = true;
                    break;
                case BreachToolKind.ExosuitGrip:
                    speed = operativeId == "Boris" ? 3.2f : 1.0f;
                    noise = 12.5f;
                    break;
                case BreachToolKind.SpikeDecryptor:
                    speed = operativeId == "Kai" ? 2.2f : 1.6f;
                    noise = 1.0f;
                    consumes = operativeId != "Kai";
                    break;
            }

            if (category == BreachCategory.Force && tool == BreachToolKind.ImprovisedBlade)
                speed = 0f; // Ножом вмёрзший люк не сорвать

            return new BreachOutcome(speed, noise, consumes);
        }
    }
}
