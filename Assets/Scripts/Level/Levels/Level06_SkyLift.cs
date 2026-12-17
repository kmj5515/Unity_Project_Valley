using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Stage 6 — elevator. A vertical slider carries the player from the garden up four floors
    /// to a sky walkway that leads to the gift.
    /// </summary>
    public class Level06_SkyLift : LevelDefinition
    {
        public override string Title => "하늘로 가는 엘리베이터";
        public override string Subtitle => "조금 더 높은 곳으로";
        public override string ClearMessage => "가만히 서 있는 것 같아도\n조금씩 올라가고 있었어.";
        public override string Hint => "엘리베이터에 올라타 손잡이를 위로 끌어 보세요";
        public override string Bgm => "IntroBGM";
        public override Palette Palette => Palette.Lilac;

        public override void Build(LevelBuilder b)
        {
            var p = b.Pal;

            // A — garden
            b.Fill(V(3, 0, 3), V(5, 0, 5), p.Ground);
            b.Fill(V(4, -3, 4), V(4, -1, 4), p.Column);
            b.Tree(V(5, 1, 3));

            // Elevator: walkable cell (2,*,4) + grip cell (2,*,3), rises 0..4
            var lift = b.Slider(V(2, 0, 4), V(0, 1, 0), 0, 4);
            b.Block(V(2, 0, 4), p.Moving, lift.transform);
            b.Block(V(2, 0, 3), p.Moving, lift.transform);
            b.SlideHandle(V(2, 1, 3), lift);
            b.Beam(new Vector3(2f, -0.6f, 2.42f), new Vector3(2f, 4.7f, 2.42f), 0.14f);

            // Sky walkway at y=4
            b.Fill(V(-1, 4, 4), V(1, 4, 4), p.Path);

            // Goal tower
            b.Fill(V(-3, 4, 3), V(-2, 4, 5), p.Ground);
            b.Fill(V(-3, -2, 4), V(-2, 3, 4), p.Tower);
            b.Flag(V(-3, 5, 5));

            b.PlayerStart(V(5, 0, 5));
            b.Goal(V(-3, 4, 3));
        }
    }
}
