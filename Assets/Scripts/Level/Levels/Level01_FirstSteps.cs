namespace MyGift
{
    /// <summary>
    /// Stage 1 — teaches click-to-walk. A small garden, a bridge, two flights of stairs,
    /// and a tower with the gift on top. No illusions yet.
    ///
    ///   screen-top (back)   tower(0..1, z -1..0) ── stairs ── bridge ── terrace B
    ///   screen-bottom(front)                     terrace B ── stairs ── bridge ── garden A (start)
    /// </summary>
    public class Level01_FirstSteps : LevelDefinition
    {
        public override string Title => "첫 걸음";
        public override string Subtitle => "작은 정원에서 시작하는 이야기";
        public override string ClearMessage => "천천히 가도 괜찮아.\n오늘은 여기까지 온 것만으로 충분해.";
        public override string Hint => "가고 싶은 곳을 클릭해 보세요";
        public override string Bgm => "Stage1BGM";
        public override bool AllowIllusion => false;

        public override void Build(LevelBuilder b)
        {
            var p = b.Pal;

            // A — starting garden (front of the screen)
            b.Fill(V(6, 0, 5), V(8, 0, 7), p.Ground);
            b.Fill(V(7, -3, 6), V(7, -1, 6), p.Column);
            b.Tree(V(8, 1, 5));
            b.Tree(V(6, 1, 7));

            // bridge toward the first stairs
            b.Fill(V(3, 0, 6), V(5, 0, 6), p.Path);

            // first stairs (rise West), with a support column
            b.Fill(V(2, -2, 6), V(2, 0, 6), p.Column);
            b.Stairs(V(2, 1, 6), Dir.West, p.Stair);

            // B — middle terrace
            b.Fill(V(0, 1, 4), V(1, 1, 6), p.Ground);
            b.Fill(V(0, -2, 5), V(0, 0, 5), p.Column);
            b.Tree(V(0, 2, 6));

            // second bridge and stairs (rise South)
            b.Fill(V(1, 1, 2), V(1, 1, 3), p.Path);
            b.Fill(V(1, -1, 1), V(1, 1, 1), p.Column);
            b.Stairs(V(1, 2, 1), Dir.South, p.Stair);

            // C — the tower with the gift
            b.Fill(V(0, -4, -1), V(1, 2, 0), p.Tower);
            b.Flag(V(1, 3, -1));

            b.PlayerStart(V(7, 0, 6));
            b.Goal(V(0, 2, -1));
        }
    }
}
