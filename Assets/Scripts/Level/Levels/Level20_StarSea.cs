using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Stage 20 — finale over a sea of stars. Every mechanism once more, and at the end
    /// someone is waiting instead of a gift.
    /// Bar at 0: (-4,3,5) S seam = (-6,1,2). (min 7 drags + switch, 1 illusion)
    /// </summary>
    public class Level20_StarSea : LevelDefinition
    {
        public override string Title => "별의 바다 건너";
        public override string Subtitle => "마지막 장";
        public override string ClearMessage => "여기까지 와 줘서 고마워.\n\n돌아가고, 엇갈리고, 가끔은 말도 안 되는 길이었지만\n결국 끝까지 왔어.\n\n오늘 하루도 수고 많았어.";
        public override string Hint => "마지막 길이에요. 천천히 가도 괜찮아요";
        public override string Bgm => "Stage2BGM";
        public override bool IsFinale => true;
        public override Palette Palette => Palette.Galaxy;
        public override EnvSettings Env => new EnvSettings
        {
            Stars = true,
            Weather = Weather.Fireflies, WeatherDensity = 0.5f, FogTop = 0f, FogBottom = -4f,
        };

        public override void Build(LevelBuilder b)
        {
            var p = b.Pal;

            // A — start, with the switch that raises the stairs
            b.Fill(V(9, 0, 5), V(10, 0, 7), p.Ground);
            b.Fill(V(10, -3, 6), V(10, -1, 6), p.Column);

            var rise = b.Slider(V(8, 1, 6), V(0, 1, 0), -3, 0, start: -3);
            b.Stairs(V(8, 1, 6), Dir.West, p.Stair, rise.transform);
            b.Fill(V(8, -2, 6), V(8, 0, 6), p.Moving, rise.transform);
            b.Plate(V(10, 0, 5), () => rise.MoveTo(0));

            b.Fill(V(7, -2, 6), V(7, 1, 6), p.Column);

            // D1 — first deck with the drawbridge wheel
            b.Fill(V(5, 1, 5), V(6, 1, 7), p.Path);
            b.Fill(V(6, -2, 6), V(6, 0, 6), p.Column);

            var draw = b.Rotator(V(4, 1, 6), Vector3.forward, -90f, -90f, 0f);
            b.Fill(V(2, 1, 6), V(4, 1, 6), p.Moving, draw.transform);
            b.Handle(V(5, 2, 7), draw);

            // D2 — second deck, lift
            b.Fill(V(-1, 1, 5), V(1, 1, 7), p.Path);
            b.Fill(V(0, -2, 6), V(0, 0, 6), p.Column);
            b.Lamp(V(1, 2, 7));

            var lift = b.Slider(V(-2, 1, 6), V(0, 1, 0), 0, 2, start: 2);
            b.Block(V(-2, 1, 6), p.Moving, lift.transform);
            b.Block(V(-2, 1, 5), p.Moving, lift.transform);
            b.SlideHandle(V(-2, 2, 5), lift);
            b.Beam(new Vector3(-2f, -0.6f, 4.42f), new Vector3(-2f, 3.7f, 4.42f), 0.14f);

            // High bar
            var bar = b.Rotator(V(-4, 3, 6), Vector3.up);
            b.Fill(V(-4, 3, 5), V(-4, 3, 7), p.Moving, bar.transform);
            b.Fill(V(-4, -2, 6), V(-4, 2, 6), p.Column);
            b.Handle(V(-1, 2, 7), bar);

            // T — low landing, then a sled toward the last island
            b.Fill(V(-7, 1, 1), V(-6, 1, 2), p.Path);
            b.Fill(V(-7, -2, 2), V(-7, 0, 2), p.Column);

            var sled = b.Slider(V(-7, 1, 0), V(0, 0, 1), -3, 0, start: -3);
            b.Block(V(-7, 1, 0), p.Moving, sled.transform);
            b.Block(V(-8, 1, 0), p.Moving, sled.transform);
            b.SlideHandle(V(-8, 2, 0), sled);
            b.Rail(V(-7, 1, -3), V(-7, 1, 0));

            // U — last island, stairs, the final terrace
            b.Fill(V(-8, 1, -6), V(-6, 1, -4), p.Path);
            b.Fill(V(-7, -2, -5), V(-7, 0, -5), p.Column);
            b.Stairs(V(-9, 2, -5), Dir.West, p.Stair);
            b.Fill(V(-13, -2, -7), V(-10, 2, -3), p.Tower);
            b.Tree(V(-13, 3, -7));
            b.Tree(V(-10, 3, -3));
            b.Lamp(V(-10, 3, -7));
            b.Lamp(V(-13, 3, -3));

            b.MarkIllusion(V(-4, 3, 5), V(-4, 3, 6), V(-4, 3, 7), V(-6, 1, 2));

            b.PlayerStart(V(10, 0, 7));
            b.Goal(V(-12, 2, -5), withGift: false);
            b.Partner(V(-13, 3, -5), V(-12, 3, -5));
        }
    }
}
