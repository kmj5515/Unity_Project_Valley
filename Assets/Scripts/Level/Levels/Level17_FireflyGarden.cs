using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Stage 17 — firefly night. Raft, lift, then a high bar whose end lines up with the low terrace.
    /// Bar at 90: (-1,3,3) S seam = (-3,1,0). (min 6 drags, 1 illusion)
    /// </summary>
    public class Level17_FireflyGarden : LevelDefinition
    {
        public override string Title => "반딧불 정원";
        public override string Subtitle => "밤에도 빛나는 길";
        public override string ClearMessage => "어두운 밤에도\n작은 빛은 늘 어딘가에 있어.";
        public override string Hint => "높은 다리 끝이 어디와 겹쳐 보이나요?";
        public override string Bgm => "IntroBGM";
        public override Palette Palette => Palette.Firefly;
        public override EnvSettings Env => new EnvSettings { Weather = Weather.Fireflies, Stars = true, FogTop = 0.5f, FogBottom = -4f };

        public override void Build(LevelBuilder b)
        {
            var p = b.Pal;

            // A — start lawn
            b.Fill(V(8, 0, 3), V(9, 0, 5), p.Ground);
            b.Fill(V(9, -3, 4), V(9, -1, 4), p.Column);
            b.Lamp(V(8, 1, 5));

            // Raft along X
            var raft = b.Slider(V(7, 0, 4), V(1, 0, 0), -3, 0, start: -3);
            b.Block(V(7, 0, 4), p.Moving, raft.transform);
            b.Block(V(7, 0, 3), p.Moving, raft.transform);
            b.SlideHandle(V(7, 1, 3), raft);
            b.Rail(V(4, 0, 4), V(7, 0, 4));

            // I — island
            b.Fill(V(2, 0, 3), V(3, 0, 5), p.Path);
            b.Fill(V(3, -3, 4), V(3, -1, 4), p.Column);
            b.Tree(V(3, 1, 5));

            // Lift (starts up)
            var lift = b.Slider(V(1, 0, 4), V(0, 1, 0), 0, 3, start: 3);
            b.Block(V(1, 0, 4), p.Moving, lift.transform);
            b.Block(V(1, 0, 5), p.Moving, lift.transform);
            b.SlideHandle(V(1, 1, 5), lift);
            b.Beam(new Vector3(1f, -0.6f, 3.42f), new Vector3(1f, 3.7f, 3.42f), 0.14f);

            // High bar
            var bar = b.Rotator(V(-1, 3, 4), Vector3.up, 90f);
            b.Fill(V(-2, 3, 4), V(0, 3, 4), p.Moving, bar.transform);
            b.Fill(V(-1, -1, 4), V(-1, 2, 4), p.Column);
            b.Handle(V(9, 1, 3), bar);

            // T — low terrace, stairs, goal terrace
            b.Fill(V(-4, 1, -1), V(-3, 1, 0), p.Path);
            b.Fill(V(-4, -2, -1), V(-4, 0, -1), p.Column);
            b.Stairs(V(-5, 2, -1), Dir.West, p.Stair);
            b.Fill(V(-8, -2, -2), V(-6, 2, 0), p.Tower);
            b.Lamp(V(-6, 3, 0));
            b.Tree(V(-8, 3, 0));

            b.MarkIllusion(V(-2, 3, 4), V(-1, 3, 4), V(0, 3, 4), V(-3, 1, 0));

            b.PlayerStart(V(9, 0, 5));
            b.Goal(V(-8, 2, -2));
        }
    }
}
