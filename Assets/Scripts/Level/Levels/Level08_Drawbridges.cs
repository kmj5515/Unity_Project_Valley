using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Stage 8 — rotation around a horizontal axis. The first drawbridge stands upright and is
    /// lowered with the wheel; the second one is lowered by a plate on the middle island.
    /// Raised bridge blocks face sideways, so the graph ignores them until they lie flat.
    /// </summary>
    public class Level08_Drawbridges : LevelDefinition
    {
        public override string Title => "다리를 내려줘";
        public override string Subtitle => "닫힌 문을 여는 방법";
        public override string ClearMessage => "닫힌 문 앞에서 기다리는 시간도\n길의 일부야.";
        public override string Hint => "손잡이로 다리를 내리고, 건너편 발판도 밟아 보세요";
        public override string Bgm => "Stage2BGM";
        public override Palette Palette => Palette.Starry;

        public override void Build(LevelBuilder b)
        {
            var p = b.Pal;

            // A — start with the wheel
            b.Fill(V(5, 0, 2), V(6, 0, 4), p.Ground);
            b.Fill(V(6, -3, 3), V(6, -1, 3), p.Column);

            // Drawbridge 1: hinge (4,0,3), axis Z. -90° = standing up, 0° = lowered.
            var draw1 = b.Rotator(V(4, 0, 3), Vector3.forward, startAngle: -90f, minAngle: -90f, maxAngle: 0f);
            b.Fill(V(2, 0, 3), V(4, 0, 3), p.Moving, draw1.transform);
            b.Handle(V(6, 1, 2), draw1);

            // B — middle island with a plate
            b.Fill(V(-1, 0, 2), V(1, 0, 4), p.Ground);
            b.Fill(V(0, -2, 3), V(0, -1, 3), p.Column);
            b.Tree(V(1, 1, 2));

            // Drawbridge 2: hinge (0,0,1), axis X. 90° = standing up, 0° = lowered (plate only).
            var draw2 = b.Rotator(V(0, 0, 1), Vector3.right, startAngle: 90f, minAngle: 0f, maxAngle: 90f);
            b.Fill(V(0, 0, -1), V(0, 0, 1), p.Moving, draw2.transform);
            b.Plate(V(-1, 0, 4), () => draw2.TurnTo(0f));

            // C — landing, stairs and tower
            b.Fill(V(-1, 0, -3), V(1, 0, -2), p.Ground);
            b.Fill(V(0, -2, -2), V(0, -1, -2), p.Column);
            b.Fill(V(-2, -1, -2), V(-2, 0, -2), p.Column);
            b.Stairs(V(-2, 1, -2), Dir.West, p.Stair);
            b.Fill(V(-4, -3, -3), V(-3, 1, -2), p.Tower);
            b.Flag(V(-3, 2, -3));

            b.PlayerStart(V(6, 0, 4));
            b.Goal(V(-4, 1, -3));
        }
    }
}
