namespace MyGift
{
    /// <summary>
    /// Stage 12 — harbour. Two rafts slide over the sea; ride one, then the other, to reach the lighthouse. (min 4 drags)
    /// </summary>
    public class Level12_Lighthouse : LevelDefinition
    {
        public override string Title => "등대로 가는 길";
        public override string Subtitle => "바다 위의 뗏목";
        public override string ClearMessage => "파도가 높은 날도 결국 지나가.\n불빛은 늘 같은 자리에 있어.";
        public override string Hint => "뗏목을 끌어와서 타고 건너요";
        public override string Bgm => "Stage1BGM";
        public override Palette Palette => Palette.Harbor;
        public override EnvSettings Env => new EnvSettings { Sea = true, SeaLevel = -0.75f, FogTop = -0.6f, FogBottom = -3f };

        public override void Build(LevelBuilder b)
        {
            var p = b.Pal;

            // A — pier
            b.Fill(V(7, 0, 5), V(8, 0, 7), p.Ground);
            b.Fill(V(8, -2, 6), V(8, -1, 6), p.Column);
            b.Lamp(V(7, 1, 7));

            // Raft 1 slides along X
            var raft1 = b.Slider(V(6, 0, 6), V(1, 0, 0), -3, 0, start: -3);
            b.Block(V(6, 0, 6), p.Moving, raft1.transform);
            b.Block(V(6, 0, 5), p.Moving, raft1.transform);
            b.SlideHandle(V(6, 1, 5), raft1);

            // Raft 2 slides along Z
            var raft2 = b.Slider(V(2, 0, 6), V(0, 0, 1), -4, 0, start: -4);
            b.Block(V(2, 0, 6), p.Moving, raft2.transform);
            b.Block(V(2, 0, 7), p.Moving, raft2.transform);
            b.SlideHandle(V(2, 1, 7), raft2);

            // G — rocky islet
            b.Fill(V(-1, 0, 0), V(1, 0, 2), p.Path);
            b.Fill(V(0, -2, 1), V(0, -1, 1), p.Column);
            b.Stairs(V(-2, 1, 1), Dir.West, p.Stair);

            // Lighthouse (striped)
            b.Fill(V(-4, -2, 0), V(-3, -2, 2), p.Tower);
            b.Fill(V(-4, -1, 0), V(-3, -1, 2), p.Accent);
            b.Fill(V(-4, 0, 0), V(-3, 0, 2), p.Tower);
            b.Fill(V(-4, 1, 0), V(-3, 1, 2), p.Tower);
            b.Lamp(V(-3, 2, 0));
            b.Flag(V(-4, 2, 2), p.Accent);

            b.PlayerStart(V(8, 0, 7));
            b.Goal(V(-4, 1, 1));
        }
    }
}
