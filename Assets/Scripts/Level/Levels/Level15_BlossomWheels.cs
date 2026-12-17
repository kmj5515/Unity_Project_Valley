using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Stage 15 — cherry blossoms, carrying a gift. One wheel turns two turntables in opposite directions,
    /// so every turn helps one side and moves the other. (min 5 drags)
    /// </summary>
    public class Level15_BlossomWheels : LevelDefinition
    {
        public override string Title => "꽃잎 회전목마";
        public override string Subtitle => "선물을 안고";
        public override string ClearMessage => "벚꽃은 초속 5센티로 떨어진대.\n너도 그만큼 천천히 가도 괜찮아.";
        public override string Hint => "두 원판은 서로 반대로 돌아요";
        public override string Bgm => "IntroBGM";
        public override Palette Palette => Palette.Blossom;
        public override HeldItem HeldItem => HeldItem.Gift;
        public override EnvSettings Env => new EnvSettings { Weather = Weather.Petals };

        public override void Build(LevelBuilder b)
        {
            var p = b.Pal;

            // A — start garden with the wheel
            b.Fill(V(8, 0, 3), V(9, 0, 5), p.Ground);
            b.Fill(V(9, -3, 4), V(9, -1, 4), p.Column);

            // Turntable 1
            var t1 = b.Rotator(V(6, 0, 4), Vector3.up, 180f);
            b.Block(V(6, 0, 4), p.Moving, t1.transform);
            b.Block(V(7, 0, 4), p.Moving, t1.transform);
            b.Block(V(6, 0, 5), p.Moving, t1.transform);
            b.Fill(V(6, -3, 4), V(6, -1, 4), p.Column);

            // Middle stone
            b.Block(V(4, 0, 4), p.Path);
            b.Fill(V(4, -3, 4), V(4, -1, 4), p.Column);

            // Turntable 2
            var t2 = b.Rotator(V(2, 0, 4), Vector3.up, 180f);
            b.Block(V(2, 0, 4), p.Moving, t2.transform);
            b.Block(V(1, 0, 4), p.Moving, t2.transform);
            b.Block(V(2, 0, 5), p.Moving, t2.transform);
            b.Fill(V(2, -3, 4), V(2, -1, 4), p.Column);

            b.Handle(V(9, 1, 3), t1, t2, -1f);

            // G — blossom field and lift
            b.Fill(V(-1, 0, 3), V(0, 0, 5), p.Ground);
            b.Fill(V(0, -2, 4), V(0, -1, 4), p.Column);
            b.Tree(V(-1, 1, 5));

            var lift = b.Slider(V(-2, 0, 4), V(0, 1, 0), 0, 2, start: 2);
            b.Block(V(-2, 0, 4), p.Moving, lift.transform);
            b.Block(V(-2, 0, 3), p.Moving, lift.transform);
            b.SlideHandle(V(-2, 1, 3), lift);
            b.Beam(new Vector3(-2f, -0.6f, 2.42f), new Vector3(-2f, 2.7f, 2.42f), 0.14f);

            // Terrace
            b.Fill(V(-5, 2, 3), V(-3, 2, 5), p.Tower);
            b.Fill(V(-4, -3, 4), V(-4, 1, 4), p.Column);
            b.Tree(V(-5, 3, 3));
            b.Flag(V(-3, 3, 5));

            b.PlayerStart(V(9, 0, 5));
            b.Goal(V(-5, 2, 5));
        }
    }
}
