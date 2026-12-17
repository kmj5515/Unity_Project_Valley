namespace MyGift
{
    /// <summary>
    /// Stage 11 — misty forest. An L-shaped island turns on its pivot: one arm reaches the garden,
    /// the other the turning bar that leads out of the fog. (min 3 drags)
    /// </summary>
    public class Level11_MistForest : LevelDefinition
    {
        public override string Title => "안개 숲";
        public override string Subtitle => "안개 속의 길";
        public override string ClearMessage => "앞이 잘 안 보이는 날엔\n바로 앞 한 칸만 보고 걸어도 돼.";
        public override string Hint => "섬에 올라탄 채로 돌려 보세요";
        public override string Bgm => "IntroBGM";
        public override Palette Palette => Palette.Mist;
        public override EnvSettings Env => new EnvSettings { Mist = true, FogStrength = 1f, FogTop = 1.5f, FogBottom = -3.5f };

        public override void Build(LevelBuilder b)
        {
            var p = b.Pal;

            // A — start glade
            b.Fill(V(7, 0, 2), V(8, 0, 4), p.Ground);
            b.Fill(V(8, -3, 3), V(8, -1, 3), p.Column);
            b.Tree(V(7, 1, 2));

            // L-shaped island on a pivot
            var isle = b.Rotator(V(4, 0, 3), UnityEngine.Vector3.up);
            b.Block(V(4, 0, 3), p.Moving, isle.transform);
            b.Block(V(3, 0, 3), p.Moving, isle.transform);
            b.Block(V(2, 0, 3), p.Moving, isle.transform);
            b.Block(V(4, 0, 2), p.Moving, isle.transform);
            b.Block(V(4, 0, 1), p.Moving, isle.transform);
            b.Fill(V(4, -3, 3), V(4, -1, 3), p.Column);
            b.Handle(V(8, 1, 2), isle);

            // Turning bar
            var bar = b.Rotator(V(0, 0, 3), UnityEngine.Vector3.up);
            b.Fill(V(0, 0, 2), V(0, 0, 4), p.Moving, bar.transform);
            b.Fill(V(0, -3, 3), V(0, -1, 3), p.Column);
            b.Handle(V(-3, 1, 4), bar);

            // G — far glade, stairs, tower
            b.Fill(V(-3, 0, 2), V(-2, 0, 4), p.Path);
            b.Fill(V(-2, -2, 3), V(-2, -1, 3), p.Column);
            b.Tree(V(-2, 1, 2));
            b.Stairs(V(-4, 1, 3), Dir.West, p.Stair);
            b.Fill(V(-4, -1, 3), V(-4, 0, 3), p.Column);
            b.Fill(V(-6, -3, 2), V(-5, 1, 4), p.Tower);
            b.Flag(V(-5, 2, 4));

            b.PlayerStart(V(8, 0, 4));
            b.Goal(V(-6, 1, 2));
        }
    }
}
