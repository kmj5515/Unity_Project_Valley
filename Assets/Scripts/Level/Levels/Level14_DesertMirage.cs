namespace MyGift
{
    /// <summary>
    /// Stage 14 — desert mirage. Two perspective seams: the raft lines up with the
    /// lower dune, and the bar lines up with the pyramid's foot. (min 4 drags, 2 illusions)
    /// Raft at -2: (4,2,5) W seam = (2,1,4). Bar at 0: (-1,1,2) S seam = (-3,-1,-1).
    /// </summary>
    public class Level14_DesertMirage : LevelDefinition
    {
        public override string Title => "사막의 신기루";
        public override string Subtitle => "보이는 것을 믿어요";
        public override string ClearMessage => "멀게만 보이던 것도\n걷다 보면 어느새 가까워져 있어.";
        public override string Hint => "높이가 달라도, 이어져 보이면 이어진 거예요";
        public override string Bgm => "Stage1BGM";
        public override Palette Palette => Palette.Desert;
        public override EnvSettings Env => new EnvSettings { Weather = Weather.Dust, FogTop = 0.5f, FogBottom = -4f };

        public override void Build(LevelBuilder b)
        {
            var p = b.Pal;

            // A — high mesa
            b.Fill(V(7, 2, 4), V(8, 2, 6), p.Ground);
            b.Fill(V(8, -3, 5), V(8, 1, 5), p.Column);
            b.Tree(V(7, 3, 6));

            // Sand raft sliding along X at y=2
            var raft = b.Slider(V(6, 2, 5), V(1, 0, 0), -3, 0, start: -3);
            b.Block(V(6, 2, 5), p.Moving, raft.transform);
            b.Block(V(6, 2, 4), p.Moving, raft.transform);
            b.SlideHandle(V(6, 3, 4), raft);
            b.Rail(V(3, 2, 5), V(6, 2, 5));

            // T1 — lower dune
            b.Fill(V(1, 1, 2), V(2, 1, 4), p.Path);
            b.Fill(V(1, -3, 3), V(1, 0, 3), p.Column);

            // Bar on a post
            var bar = b.Rotator(V(-1, 1, 3), UnityEngine.Vector3.up);
            b.Fill(V(-1, 1, 2), V(-1, 1, 4), p.Moving, bar.transform);
            b.Fill(V(-1, -3, 3), V(-1, 0, 3), p.Column);
            b.Handle(V(8, 3, 4), bar);

            // T2 — pyramid foot, stairs, pyramid
            b.Fill(V(-4, -1, -2), V(-3, -1, -1), p.Path);
            b.Stairs(V(-5, 0, -1), Dir.West, p.Stair);
            b.Fill(V(-8, -3, -3), V(-6, 0, -1), p.Tower);
            b.Flag(V(-6, 1, -3));

            b.MarkIllusion(V(6, 2, 5), V(2, 1, 4), V(-1, 1, 2), V(-1, 1, 3), V(-1, 1, 4), V(-3, -1, -1));

            b.PlayerStart(V(8, 2, 6));
            b.Goal(V(-8, 0, -3));
        }
    }
}
