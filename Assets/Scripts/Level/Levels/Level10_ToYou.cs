using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Stage 10 — halfway celebration. Elevator up to the high bar, ride the bar's rotation, and cross the
    /// illusion seam down to the path that climbs to the last gift.
    /// (Bar end (2,3,4) after 90° and ledge (0,1,1) differ by (2,2,2): same screen position.)
    /// </summary>
    public class Level10_ToYou : LevelDefinition
    {
        public override string Title => "케이크 배달";
        public override string Subtitle => "높은 다리를 돌려서";
        public override string ClearMessage => "벌써 절반이야.\n케이크 한 조각 먹고, 잠깐 쉬었다 가자.";
        public override string Hint => "엘리베이터로 올라가 높은 다리에 올라탄 채 돌려서, 아래 길과 이어져 보이게 해 보세요";
        public override string Bgm => "Stage2BGM";
        public override Palette Palette => Palette.Rose;
        public override HeldItem HeldItem => HeldItem.Cake;

        public override void Build(LevelBuilder b)
        {
            var p = b.Pal;

            // A — start garden
            b.Fill(V(5, 0, 4), V(7, 0, 6), p.Ground);
            b.Fill(V(6, -3, 5), V(6, -1, 5), p.Column);
            b.Tree(V(5, 1, 6));

            // Elevator (rises 0..3) with its grip
            var lift = b.Slider(V(4, 0, 5), V(0, 1, 0), 0, 3);
            b.Block(V(4, 0, 5), p.Moving, lift.transform);
            b.Block(V(4, 0, 4), p.Moving, lift.transform);
            b.SlideHandle(V(4, 1, 4), lift);
            b.Beam(new Vector3(4f, -0.6f, 3.42f), new Vector3(4f, 3.7f, 3.42f), 0.14f);

            // High rotating bar on a column, wheel in the garden
            var bar = b.Rotator(V(2, 3, 5), Vector3.up);
            b.Fill(V(1, 3, 5), V(3, 3, 5), p.Moving, bar.transform);
            b.Fill(V(2, -1, 5), V(2, 2, 5), p.Column);
            b.Handle(V(7, 1, 6), bar);

            // Low far path (illusion target), stairs, the final terrace
            b.Fill(V(-1, 1, 0), V(0, 1, 1), p.Path);
            b.Fill(V(-2, -1, 0), V(-2, 1, 0), p.Column);
            b.Stairs(V(-2, 2, 0), Dir.West, p.Stair);
            b.Fill(V(-5, -3, -1), V(-3, 2, 1), p.Tower);
            b.Flag(V(-5, 3, -1), p.GiftRibbon);
            b.Flag(V(-5, 3, 1), p.GiftRibbon);
            b.Tree(V(-3, 3, -1));

            b.MarkIllusion(V(1, 3, 5), V(2, 3, 5), V(3, 3, 5), V(0, 1, 1));

            b.PlayerStart(V(7, 0, 5));
            b.Goal(V(-4, 2, 0));
        }
    }
}
