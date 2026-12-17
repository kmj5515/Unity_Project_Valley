using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Stage 7 — ride the rotation. An L-shaped island can touch the start OR the far side,
    /// never both: step on, then turn it 180° while standing on it.
    /// </summary>
    public class Level07_SpinningIsle : LevelDefinition
    {
        public override string Title => "도는 섬";
        public override string Subtitle => "섬에 탄 채로";
        public override string ClearMessage => "주변이 정신없이 돌아가도\n네 자리는 그대로야. 숨 한 번 크게 쉬어.";
        public override string Hint => "섬에 올라탄 채로 돌려 보세요";
        public override string Bgm => "Stage1BGM";
        public override Palette Palette => Palette.Meadow;

        public override void Build(LevelBuilder b)
        {
            var p = b.Pal;

            // A — start with the wheel
            b.Fill(V(6, 0, 2), V(7, 0, 4), p.Ground);
            b.Fill(V(7, -3, 3), V(7, -1, 3), p.Column);

            // L-shaped island around pivot (3,0,3): arms +X and +Z, plus a corner with a tree
            var isle = b.Rotator(V(3, 0, 3), Vector3.up);
            b.Block(V(3, 0, 3), p.Moving, isle.transform);
            b.Fill(V(4, 0, 3), V(5, 0, 3), p.Moving, isle.transform);
            b.Fill(V(3, 0, 4), V(3, 0, 5), p.Moving, isle.transform);
            b.Block(V(4, 0, 4), p.Ground, isle.transform);
            b.Tree(V(4, 1, 4));
            b.Fill(V(3, -3, 3), V(3, -1, 3), p.Column);
            b.Handle(V(7, 1, 2), isle);

            // far side
            b.Fill(V(-1, 0, 2), V(0, 0, 4), p.Ground);
            b.Fill(V(0, -2, 3), V(0, -1, 3), p.Column);
            b.Tree(V(-1, 1, 2));

            // stairs and tower
            b.Fill(V(-2, -2, 3), V(-2, 0, 3), p.Column);
            b.Stairs(V(-2, 1, 3), Dir.West, p.Stair);
            b.Fill(V(-4, -3, 2), V(-3, 1, 4), p.Tower);
            b.Flag(V(-3, 2, 2));

            b.PlayerStart(V(7, 0, 4));
            b.Goal(V(-4, 1, 4));
        }
    }
}
