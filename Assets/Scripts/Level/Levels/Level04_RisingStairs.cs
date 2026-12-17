namespace MyGift
{
    /// <summary>
    /// Stage 4 — pressure plate. Stepping on the glowing pad in the garden's nook raises a
    /// staircase (sunk 3 cells below) that leads up to the high terrace with the gift.
    /// </summary>
    public class Level04_RisingStairs : LevelDefinition
    {
        public override string Title => "밟으면 솟아나는 길";
        public override string Subtitle => "발판을 밟으면";
        public override string ClearMessage => "작은 한 걸음이\n생각보다 많은 걸 바꿔 놓기도 해.";
        public override string Hint => "반짝이는 발판을 밟아 보세요";
        public override string Bgm => "Stage1BGM";
        public override Palette Palette => Palette.Sunny;

        public override void Build(LevelBuilder b)
        {
            var p = b.Pal;

            // A — garden with a nook holding the plate
            b.Fill(V(4, 0, 3), V(6, 0, 5), p.Ground);
            b.Block(V(5, 0, 6), p.Path);
            b.Fill(V(5, -3, 4), V(5, -1, 4), p.Column);
            b.Tree(V(6, 1, 3));

            // Rising staircase: built at its raised position, starts 3 cells lower.
            var rise = b.Slider(V(2, 1, 4), V(0, 1, 0), -3, 0, start: -3);
            b.Stairs(V(3, 1, 4), Dir.West, p.Stair, rise.transform);
            b.Block(V(3, 0, 4), p.Moving, rise.transform);
            b.Block(V(2, 1, 4), p.Moving, rise.transform);
            b.Fill(V(2, -1, 4), V(2, 0, 4), p.Moving, rise.transform);
            b.Stairs(V(1, 2, 4), Dir.West, p.Stair, rise.transform);
            b.Fill(V(1, 0, 4), V(1, 1, 4), p.Moving, rise.transform);

            b.Plate(V(5, 0, 6), () => rise.MoveTo(0));

            // B — high terrace
            b.Fill(V(-1, 2, 3), V(0, 2, 5), p.Ground);
            b.Fill(V(-1, -3, 4), V(0, 1, 4), p.Tower);
            b.Tree(V(0, 3, 3));
            b.Flag(V(-1, 3, 5));

            b.PlayerStart(V(6, 0, 5));
            b.Goal(V(-1, 2, 3));
        }
    }
}
