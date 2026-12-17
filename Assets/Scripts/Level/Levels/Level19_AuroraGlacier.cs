using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Stage 19 — aurora glacier. Linked turntables, a lift, then an ice sled whose end lines up
    /// with the low ledge. Sled at -3: (-6,3,5) S seam = (-8,1,2). (min 7 drags, 1 illusion)
    /// </summary>
    public class Level19_AuroraGlacier : LevelDefinition
    {
        public override string Title => "오로라 빙하";
        public override string Subtitle => "거의 다 왔어";
        public override string ClearMessage => "거의 다 왔어.\n여기까지 오느라 정말 수고했어.";
        public override string Hint => "얼음 썰매 끝이 아래 절벽과 겹치는 곳을 찾아요";
        public override string Bgm => "Stage2BGM";
        public override Palette Palette => Palette.Glacier;
        public override EnvSettings Env => new EnvSettings
        {
            Weather = Weather.Snow, WeatherDensity = 0.4f, Stars = true, Aurora = true, FogTop = 0.5f, FogBottom = -4f,
        };

        public override void Build(LevelBuilder b)
        {
            var p = b.Pal;

            // A — ice shelf with the wheel
            b.Fill(V(8, 0, 4), V(9, 0, 6), p.Ground);
            b.Fill(V(9, -3, 5), V(9, -1, 5), p.Column);
            b.Crystal(V(8, 1, 6), "Blue");

            // Linked turntables
            var t1 = b.Rotator(V(6, 0, 5), Vector3.up, 180f);
            b.Block(V(6, 0, 5), p.Moving, t1.transform);
            b.Block(V(7, 0, 5), p.Moving, t1.transform);
            b.Block(V(6, 0, 6), p.Moving, t1.transform);
            b.Fill(V(6, -3, 5), V(6, -1, 5), p.Column);

            b.Block(V(4, 0, 5), p.Path);
            b.Fill(V(4, -3, 5), V(4, -1, 5), p.Column);

            var t2 = b.Rotator(V(2, 0, 5), Vector3.up, 180f);
            b.Block(V(2, 0, 5), p.Moving, t2.transform);
            b.Block(V(1, 0, 5), p.Moving, t2.transform);
            b.Block(V(2, 0, 6), p.Moving, t2.transform);
            b.Fill(V(2, -3, 5), V(2, -1, 5), p.Column);

            b.Handle(V(9, 1, 4), t1, t2, -1f);

            // G — floe and lift
            b.Fill(V(-1, 0, 4), V(0, 0, 6), p.Ground);
            b.Fill(V(0, -2, 5), V(0, -1, 5), p.Column);
            b.Crystal(V(-1, 1, 6), "Purple");

            var lift = b.Slider(V(-2, 0, 5), V(0, 1, 0), 0, 3, start: 3);
            b.Block(V(-2, 0, 5), p.Moving, lift.transform);
            b.Block(V(-2, 0, 4), p.Moving, lift.transform);
            b.SlideHandle(V(-2, 1, 4), lift);
            b.Beam(new Vector3(-2f, -0.6f, 3.42f), new Vector3(-2f, 3.7f, 3.42f), 0.14f);

            // Ice sled along X at y=3
            var sled = b.Slider(V(-3, 3, 5), V(1, 0, 0), -3, 0, start: -3);
            b.Block(V(-3, 3, 5), p.Moving, sled.transform);
            b.Block(V(-3, 3, 6), p.Moving, sled.transform);
            b.SlideHandle(V(-3, 4, 6), sled);
            b.Rail(V(-6, 3, 5), V(-3, 3, 5));

            // T — low ledge, stairs, summit
            b.Fill(V(-9, 1, 1), V(-8, 1, 2), p.Path);
            b.Fill(V(-9, -2, 1), V(-9, 0, 1), p.Column);
            b.Stairs(V(-10, 2, 1), Dir.West, p.Stair);
            b.Fill(V(-13, -2, 0), V(-11, 2, 2), p.Tower);
            b.Crystal(V(-11, 3, 2), "Green");
            b.Crystal(V(-13, 3, 2), "Pink");
            b.Flag(V(-11, 3, 0));

            b.MarkIllusion(V(-3, 3, 5), V(-8, 1, 2));

            b.PlayerStart(V(9, 0, 6));
            b.Goal(V(-13, 2, 0));
        }
    }
}
