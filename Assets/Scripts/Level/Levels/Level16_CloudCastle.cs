using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Stage 16 — castle above the clouds. Lift to the sky walk, turn the bar onto the castle roof,
    /// then lower the drawbridge to the gate tower. (min 5 drags)
    /// </summary>
    public class Level16_CloudCastle : LevelDefinition
    {
        public override string Title => "구름 위의 성";
        public override string Subtitle => "하늘까지 올라가 볼까";
        public override string ClearMessage => "가끔은 높은 곳에 올라\n멀리 내려다보는 것도 좋아.";
        public override string Hint => "도개교는 성 위의 바퀴로 내려요";
        public override string Bgm => "Stage2BGM";
        public override Palette Palette => Palette.Skyward;
        public override EnvSettings Env => new EnvSettings { Clouds = true, FogTop = 1f, FogBottom = -5f };

        public override void Build(LevelBuilder b)
        {
            var p = b.Pal;

            // A — ground garden
            b.Fill(V(7, 0, 4), V(8, 0, 6), p.Ground);
            b.Fill(V(8, -3, 5), V(8, -1, 5), p.Column);
            b.Tree(V(7, 1, 6));

            // Sky lift (starts at the top)
            var lift = b.Slider(V(6, 0, 5), V(0, 1, 0), 0, 4, start: 4);
            b.Block(V(6, 0, 5), p.Moving, lift.transform);
            b.Block(V(6, 0, 4), p.Moving, lift.transform);
            b.SlideHandle(V(6, 1, 4), lift);
            b.Beam(new Vector3(6f, -0.6f, 3.42f), new Vector3(6f, 4.7f, 3.42f), 0.14f);

            // Sky walk
            b.Fill(V(4, 4, 5), V(5, 4, 5), p.Path);
            b.Fill(V(5, -3, 5), V(5, 3, 5), p.Column);

            // Turning bar
            var bar = b.Rotator(V(2, 4, 5), Vector3.up);
            b.Fill(V(2, 4, 4), V(2, 4, 6), p.Moving, bar.transform);
            b.Handle(V(8, 1, 4), bar);

            // Castle
            b.Fill(V(0, 4, 1), V(3, 4, 3), p.Ground);
            b.Fill(V(0, -2, 1), V(3, 3, 3), p.Tower);
            b.Flag(V(3, 5, 1), p.Accent);
            b.Flag(V(0, 5, 3), p.Accent);

            // Drawbridge (hinge at the castle edge, raised at start)
            var draw = b.Rotator(V(1, 4, 0), Vector3.right, 90f, 0f, 90f);
            b.Fill(V(1, 4, -2), V(1, 4, 0), p.Moving, draw.transform);
            b.Handle(V(3, 5, 2), draw);

            // Gate tower
            b.Fill(V(0, 4, -5), V(2, 4, -3), p.Ground);
            b.Fill(V(0, -2, -5), V(2, 3, -3), p.Tower);
            b.Flag(V(2, 5, -5), p.GiftRibbon);

            b.PlayerStart(V(8, 0, 6));
            b.Goal(V(0, 4, -5));
        }
    }
}
