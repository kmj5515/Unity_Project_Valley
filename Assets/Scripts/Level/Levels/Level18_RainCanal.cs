using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Stage 18 — rainy canal. Stepping on the turntable's centre turns it a quarter; then a raft,
    /// a lift and a high bar that lines up with the far quay.
    /// Bar at 0: (-4,2,2) S seam = (-6,0,-1). (min 6 drags + switch, 1 illusion)
    /// </summary>
    public class Level18_RainCanal : LevelDefinition
    {
        public override string Title => "비 오는 운하";
        public override string Subtitle => "물길을 따라";
        public override string ClearMessage => "비 오는 날엔 빗소리 들으면서\n아무것도 안 해도 괜찮아.";
        public override string Hint => "가운데를 밟을 때마다 돌아가요";
        public override string Bgm => "Stage1BGM";
        public override Palette Palette => Palette.Rain;
        public override EnvSettings Env => new EnvSettings
        {
            Weather = Weather.Rain, Sea = true, SeaLevel = -0.75f, SeaColor = new Color(0.5f, 0.64f, 0.72f),
            FogTop = -0.4f, FogBottom = -3f, Mist = true,
        };

        public override void Build(LevelBuilder b)
        {
            var p = b.Pal;

            // A — start quay
            b.Fill(V(9, 0, 5), V(10, 0, 7), p.Ground);
            b.Lamp(V(10, 1, 5));

            // Turntable: each step on its centre turns it 90°
            var turn = b.Rotator(V(7, 0, 6), Vector3.up);
            b.Fill(V(6, 0, 6), V(8, 0, 6), p.Moving, turn.transform);
            b.Plate(V(7, 0, 6), () => turn.TurnTo(turn.Angle + 90f), once: false);

            // B — quay
            b.Fill(V(6, 0, 2), V(8, 0, 4), p.Path);
            b.Tree(V(8, 1, 2));

            // Raft along X
            var raft = b.Slider(V(5, 0, 3), V(1, 0, 0), -3, 0, start: -3);
            b.Block(V(5, 0, 3), p.Moving, raft.transform);
            b.Block(V(5, 0, 2), p.Moving, raft.transform);
            b.SlideHandle(V(5, 1, 2), raft);

            // C — middle quay
            b.Fill(V(-1, 0, 2), V(1, 0, 4), p.Ground);
            b.Lamp(V(-1, 1, 2));

            // Lift (starts up)
            var lift = b.Slider(V(-2, 0, 3), V(0, 1, 0), 0, 2, start: 2);
            b.Block(V(-2, 0, 3), p.Moving, lift.transform);
            b.Block(V(-2, 0, 4), p.Moving, lift.transform);
            b.SlideHandle(V(-2, 1, 4), lift);
            b.Beam(new Vector3(-2f, -0.6f, 2.42f), new Vector3(-2f, 2.7f, 2.42f), 0.14f);

            // High bar
            var bar = b.Rotator(V(-4, 2, 3), Vector3.up);
            b.Fill(V(-4, 2, 2), V(-4, 2, 4), p.Moving, bar.transform);
            b.Fill(V(-4, -2, 3), V(-4, 1, 3), p.Column);
            b.Handle(V(1, 1, 2), bar);

            // T — far quay, stairs, house
            b.Fill(V(-7, 0, -2), V(-6, 0, -1), p.Path);
            b.Stairs(V(-8, 1, -1), Dir.West, p.Stair);
            b.Fill(V(-11, -2, -2), V(-9, 1, 0), p.Tower);
            b.Lamp(V(-9, 2, 0));
            b.Flag(V(-11, 2, 0));

            b.MarkIllusion(V(-4, 2, 2), V(-4, 2, 3), V(-4, 2, 4), V(-6, 0, -1));

            b.PlayerStart(V(10, 0, 7));
            b.Goal(V(-11, 1, -2));
        }
    }
}
