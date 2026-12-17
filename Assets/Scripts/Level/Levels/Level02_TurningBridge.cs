using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Stage 2 — introduces rotation. A bridge on a pivot lies across the gap the wrong way;
    /// turn the wheel on the starting garden 90° so it links garden A and terrace B.
    ///
    ///   A (x5..6)   [bridge pivot (3,0,3), initially along Z]   B (x0..1) ── stairs ── tower
    /// </summary>
    public class Level02_TurningBridge : LevelDefinition
    {
        public override string Title => "돌리면 이어지는 길";
        public override string Subtitle => "엇갈린 다리를 잇는 방법";
        public override string ClearMessage => "막힌 것처럼 보여도\n각도를 조금 바꾸면 길이 보이기도 해.";
        public override string Hint => "주황색 손잡이를 잡고 빙글 돌려 보세요";
        public override string Bgm => "Stage2BGM";
        public override bool AllowIllusion => false;
        public override Palette Palette => Palette.Meadow;

        public override void Build(LevelBuilder b)
        {
            var p = b.Pal;

            // A — starting garden with the wheel
            b.Fill(V(5, 0, 2), V(6, 0, 4), p.Ground);
            b.Fill(V(6, -3, 3), V(6, -1, 3), p.Column);
            b.Tree(V(5, 1, 2));

            // Rotating bridge: three blocks along Z, pivot in the middle on a fixed column.
            var bridge = b.Rotator(V(3, 0, 3), Vector3.up);
            b.Fill(V(3, 0, 2), V(3, 0, 4), p.Moving, bridge.transform);
            b.Fill(V(3, -3, 3), V(3, -1, 3), p.Column);
            b.Handle(V(6, 1, 2), bridge);

            // B — terrace on the far side
            b.Fill(V(0, 0, 2), V(1, 0, 4), p.Ground);
            b.Fill(V(0, -2, 3), V(0, -1, 3), p.Column);
            b.Tree(V(1, 1, 2));
            b.Tree(V(0, 1, 4));

            // stairs up to the tower
            b.Fill(V(-1, -2, 3), V(-1, 0, 3), p.Column);
            b.Stairs(V(-1, 1, 3), Dir.West, p.Stair);

            // tower with the gift
            b.Fill(V(-3, -4, 2), V(-2, 1, 4), p.Tower);
            b.Flag(V(-2, 2, 4));

            b.PlayerStart(V(6, 0, 4));
            b.Goal(V(-3, 1, 3));
        }
    }
}
