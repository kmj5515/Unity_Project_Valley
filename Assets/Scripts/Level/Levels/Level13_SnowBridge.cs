using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Stage 13 — snow. Ride the lift up to the switch that lowers the bridge, come back down,
    /// cross, then use the turning bar. The switch toggles. (min 4 drags + switch)
    /// </summary>
    public class Level13_SnowBridge : LevelDefinition
    {
        public override string Title => "눈 덮인 다리";
        public override string Subtitle => "위에서 내려야 열리는 길";
        public override string ClearMessage => "추운 날엔 따뜻한 거 한 잔 마시면서\n조금 쉬어 가.";
        public override string Hint => "높은 곳의 발판이 다리를 움직여요";
        public override string Bgm => "Stage2BGM";
        public override Palette Palette => Palette.Snowfield;
        public override EnvSettings Env => new EnvSettings { Weather = Weather.Snow, FogTop = 0f, FogBottom = -4f };

        public override void Build(LevelBuilder b)
        {
            var p = b.Pal;

            // A — snowy garden
            b.Fill(V(6, 0, 4), V(8, 0, 6), p.Ground);
            b.Fill(V(7, -3, 5), V(7, -1, 5), p.Column);
            b.Tree(V(8, 1, 4));

            // Lift
            var lift = b.Slider(V(5, 0, 5), V(0, 1, 0), 0, 3);
            b.Block(V(5, 0, 5), p.Moving, lift.transform);
            b.Block(V(5, 0, 4), p.Moving, lift.transform);
            b.SlideHandle(V(5, 1, 4), lift);
            b.Beam(new Vector3(5f, -0.6f, 3.42f), new Vector3(5f, 3.7f, 3.42f), 0.14f);

            // Switch deck
            b.Fill(V(3, 3, 5), V(4, 3, 5), p.Path);
            b.Fill(V(3, -3, 5), V(3, 2, 5), p.Column);

            // Drawbridge hinged at (5,0,6); starts raised
            var draw = b.Rotator(V(5, 0, 6), Vector3.forward, -90f, -90f, 0f);
            b.Fill(V(3, 0, 6), V(5, 0, 6), p.Moving, draw.transform);
            b.Plate(V(3, 3, 5), () => draw.TurnTo(draw.Angle < -45f ? 0f : -90f), once: false);

            // F — far bank with the bar's wheel
            b.Fill(V(0, 0, 5), V(2, 0, 7), p.Ground);
            b.Fill(V(1, -3, 6), V(1, -1, 6), p.Column);
            b.Tree(V(2, 1, 5));

            // Turning bar
            var bar = b.Rotator(V(-2, 0, 6), Vector3.up);
            b.Fill(V(-2, 0, 5), V(-2, 0, 7), p.Moving, bar.transform);
            b.Fill(V(-2, -3, 6), V(-2, -1, 6), p.Column);
            b.Handle(V(2, 1, 7), bar);

            // G — last field, stairs up the tower
            b.Fill(V(-3, 0, 2), V(-1, 0, 4), p.Path);
            b.Fill(V(-2, -2, 3), V(-2, -1, 3), p.Column);
            b.Stairs(V(-2, 1, 1), Dir.South, p.Stair);
            b.Fill(V(-2, -2, 1), V(-2, 0, 1), p.Column);
            b.Fill(V(-3, -3, -1), V(-1, 1, 0), p.Tower);
            b.Flag(V(-1, 2, -1));

            b.PlayerStart(V(8, 0, 6));
            b.Goal(V(-3, 1, -1));
        }
    }
}
