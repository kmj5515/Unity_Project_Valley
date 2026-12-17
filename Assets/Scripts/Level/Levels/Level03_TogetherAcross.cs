using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Stage 3 — introduces sliding. A two-block platform rests against garden A; its far block
    /// carries the grip. Step on, drag the grip, and ride across the gap to terrace B.
    ///
    ///   tower ── stairs ── B (x0..1)   [rail x2..5, platform starts at x5]   A (x6..7, start)
    /// </summary>
    public class Level03_TogetherAcross : LevelDefinition
    {
        public override string Title => "뗏목 건너기";
        public override string Subtitle => "움직이는 발판에 몸을 싣고";
        public override string ClearMessage => "가끔은 혼자 애쓰지 말고\n흐름에 몸을 맡겨도 돼.";
        public override string Hint => "파란 발판에 올라선 뒤, 손잡이를 끌어 보세요";
        public override string Bgm => "IntroBGM";
        public override bool AllowIllusion => false;
        public override Palette Palette => Palette.Twilight;

        public override void Build(LevelBuilder b)
        {
            var p = b.Pal;

            // A — starting garden
            b.Fill(V(6, 0, 2), V(7, 0, 4), p.Ground);
            b.Fill(V(7, -3, 3), V(7, -1, 3), p.Column);
            b.Tree(V(7, 1, 2));

            // Sliding platform: moves along X from x=5 (touching A) to x=2 (touching B).
            var platform = b.Slider(V(5, 0, 3), V(1, 0, 0), -3, 0);
            b.Block(V(5, 0, 3), p.Moving, platform.transform);
            b.Block(V(5, 0, 2), p.Moving, platform.transform);
            b.SlideHandle(V(5, 1, 2), platform);
            b.Rail(V(2, 0, 2), V(5, 0, 2));
            b.Rail(V(2, 0, 3), V(5, 0, 3));

            // B — far terrace
            b.Fill(V(0, 0, 2), V(1, 0, 4), p.Ground);
            b.Fill(V(0, -2, 3), V(0, -1, 3), p.Column);
            b.Tree(V(0, 1, 4));

            // stairs up to the tower (rising South)
            b.Fill(V(0, -2, 1), V(0, 0, 1), p.Column);
            b.Stairs(V(0, 1, 1), Dir.South, p.Stair);

            // tower with the gift
            b.Fill(V(-1, -4, -1), V(1, 1, 0), p.Tower);
            b.Flag(V(1, 2, -1));

            b.PlayerStart(V(7, 0, 4));
            b.Goal(V(-1, 1, -1));
        }
    }
}
