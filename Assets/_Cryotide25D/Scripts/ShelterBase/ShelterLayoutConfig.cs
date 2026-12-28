using UnityEngine;

/// <summary>
/// Единый чертёж этажей, лестничных проёмов и якорных отсеков базы AURORA SITE 7.
/// </summary>
public static class ShelterLayoutConfig
{
    public struct StairDef
    {
        public float lowY;
        public float highY;
        public float lowX;
        public float highX;
        public float holeMinX;
        public float holeMaxX;

        public StairDef(float lowY, float highY, float lowX, float highX, float holeMinX, float holeMaxX)
        {
            this.lowY = lowY;
            this.highY = highY;
            this.lowX = lowX;
            this.highX = highX;
            this.holeMinX = holeMinX;
            this.holeMaxX = holeMaxX;
        }
    }

    // Все 5 лестничных маршей комплекса (синхронизированы с вырезами в перекрытиях)
    public static readonly StairDef[] Stairs =
    {
        // 0: Наземная станция Y=0 -> Y=4 (развёрнута справа налево: вход X=8.8, выход в холл X=6.2)
        new StairDef(0.0f, 4.0f, 8.8f, 6.2f, 6.05f, 9.05f),
        // 1: Гермолюк SECTOR ZERO Y=-4 -> Y=0 (строго под глухим левым углом X = -14.5)
        new StairDef(-4.0f, 0.0f, -15.3f, -12.7f, -15.45f, -12.55f),
        // 2: Ярус -2 -> Ярус -1 (Y=-8 -> Y=-4, правая шахта у медблока)
        new StairDef(-8.0f, -4.0f, 5.5f, 8.1f, 5.35f, 8.35f),
        // 3: Ярус -3 -> Ярус -2, левая лестница (Y=-12 -> Y=-8)
        new StairDef(-12.0f, -8.0f, -9.8f, -7.2f, -9.95f, -7.05f),
        // 4: Ярус -3 -> Ярус -2, правая лестница (Y=-12 -> Y=-8)
        new StairDef(-12.0f, -8.0f, 9.8f, 7.2f, 7.05f, 9.95f)
    };

    public static void ResolveStairEndpoints(float fromY, float toY, float heroX, float finalTargetX, out float entryX, out float exitX)
    {
        float lowY = Mathf.Min(fromY, toY);
        bool goingUp = toY > fromY;

        if (lowY < -9.0f)
        {
            StairDef left = Stairs[3];
            StairDef right = Stairs[4];
            float lIn = goingUp ? left.lowX : left.highX;
            float lOut = goingUp ? left.highX : left.lowX;
            float rIn = goingUp ? right.lowX : right.highX;
            float rOut = goingUp ? right.highX : right.lowX;

            float leftCost = Mathf.Abs(heroX - lIn) + Mathf.Abs(lOut - finalTargetX);
            float rightCost = Mathf.Abs(heroX - rIn) + Mathf.Abs(rOut - finalTargetX);
            if (rightCost >= leftCost) { entryX = lIn; exitX = lOut; }
            else { entryX = rIn; exitX = rOut; }
            return;
        }

        int idx = lowY > -1.0f ? 0 : (lowY > -5.0f ? 1 : 2);
        StairDef st = Stairs[idx];
        entryX = goingUp ? st.lowX : st.highX;
        exitX = goingUp ? st.highX : st.lowX;
    }

    // Якорные точки комнат (X, Y) для станций и расстановки отряда
    public static readonly Vector2 RoomBoiler = new Vector2(-10.2f, 0.0f);
    public static readonly Vector2 RoomBunks = new Vector2(-4.1f, 0.0f);
    public static readonly Vector2 RoomCargo = new Vector2(2.6f, 0.0f);
    public static readonly Vector2 RoomTrader = new Vector2(12.2f, 0.0f);
    public static readonly Vector2 RoomRadio = new Vector2(-11.4f, 4.0f);
    public static readonly Vector2 RoomUpperMed = new Vector2(-5.8f, 4.0f);
    public static readonly Vector2 RoomAirlock = new Vector2(13.6f, 4.0f);
    public static readonly Vector2 RoomHydro = new Vector2(-8.5f, -4.0f);
    public static readonly Vector2 RoomWorkshop = new Vector2(-2.2f, -4.0f);
    public static readonly Vector2 RoomMedBay = new Vector2(11.5f, -4.0f);
    public static readonly Vector2 RoomJanus = new Vector2(0.0f, -8.0f);
    public static readonly Vector2 RoomCryo = new Vector2(12.5f, -8.0f);
    public static readonly Vector2 RoomSolaris = new Vector2(-14.3f, -12.0f);
    public static readonly Vector2 RoomDeepGallery = new Vector2(0.0f, -12.0f);
}
