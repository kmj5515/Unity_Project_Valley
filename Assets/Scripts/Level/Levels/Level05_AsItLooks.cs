using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Stage 5 — first perspective illusion. Ride the high rotating bar, turn it so its end
    /// lines up on screen with the low, far ledge, and walk across the "impossible" seam.
    /// (Bar end (3,2,3) and ledge (1,0,0) differ by exactly (2,2,2): same screen position.)
    /// </summary>
    public class Level05_AsItLooks : LevelDefinition
    {
        public override string Title => "보이는 대로";
        public override string Subtitle => "눈에 이어져 보이면, 그건 이어진 길";
        public override string ClearMessage => "너무 복잡하게 생각하지 않아도 돼.\n보이는 대로 가도 괜찮아.";
        public override string Hint => "다리에 올라탄 채 돌려서, 저 아래 길과 '이어져 보이게' 해 보세요";
        public override string Bgm => "Stage2BGM";
        public override Palette Palette => Palette.Ocean;
        public override HeldItem HeldItem => HeldItem.Flowers;

        public override void Build(LevelBuilder b)
        {
            var p = b.Pal;

            // A — high starting ledge with the wheel
            b.Fill(V(5, 2, 4), V(6, 2, 5), p.Ground);
            b.Fill(V(5, -2, 5), V(5, 1, 5), p.Column);

            // Rotating bar (y=2), initially along X touching A
            var bar = b.Rotator(V(3, 2, 4), Vector3.up);
            b.Fill(V(2, 2, 4), V(4, 2, 4), p.Moving, bar.transform);
            b.Fill(V(3, -1, 4), V(3, 1, 4), p.Column);
            b.Handle(V(6, 3, 5), bar);

            // Low, far ledge (floating) — the illusion target
            b.Fill(V(0, 0, -1), V(1, 0, 0), p.Path);

            // stairs and tower
            b.Fill(V(-1, -2, -1), V(-1, 0, -1), p.Column);
            b.Stairs(V(-1, 1, -1), Dir.West, p.Stair);
            b.Fill(V(-3, -3, -2), V(-2, 1, -1), p.Tower);
            b.Flag(V(-2, 2, -2));

            b.MarkIllusion(V(2, 2, 4), V(3, 2, 4), V(4, 2, 4), V(1, 0, 0));

            b.PlayerStart(V(6, 2, 4));
            b.Goal(V(-3, 1, -2));
        }
    }
}
