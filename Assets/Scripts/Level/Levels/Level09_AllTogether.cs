namespace MyGift
{
    /// <summary>
    /// Stage 9 — combination: a plate raises stairs to the deck; a sled on the deck carries the
    /// player along Z until its end lines up (illusion) with the low far ledge.
    /// (Sled at offset -3: cell (0,1,3); its -X edge meets ledge (-2,0,2) on screen, diff (1,1,1).)
    /// </summary>
    public class Level09_AllTogether : LevelDefinition
    {
        public override string Title => "모두 모아서";
        public override string Subtitle => "지금까지 지나온 모든 길";
        public override string ClearMessage => "지금까지 지나온 길이\n다음 길을 알려 줄 거야.";
        public override string Hint => "발판으로 계단을 올리고, 썰매 끝이 아래 길과 이어져 보이게 해 보세요";
        public override string Bgm => "IntroBGM";
        public override Palette Palette => Palette.Dawn;

        public override void Build(LevelBuilder b)
        {
            var p = b.Pal;

            // A — start garden with a plate in the corner
            b.Fill(V(5, 0, 4), V(7, 0, 6), p.Ground);
            b.Fill(V(6, -3, 5), V(6, -1, 5), p.Column);
            b.Tree(V(5, 1, 6));

            // Rising stairs up to the deck (plate-controlled)
            var rise = b.Slider(V(3, 1, 5), V(0, 1, 0), -3, 0, start: -3);
            b.Stairs(V(4, 1, 5), Dir.West, p.Stair, rise.transform);
            b.Block(V(4, 0, 5), p.Moving, rise.transform);
            b.Block(V(3, 1, 5), p.Moving, rise.transform);
            b.Fill(V(3, -1, 5), V(3, 0, 5), p.Moving, rise.transform);
            b.Plate(V(7, 0, 4), () => rise.MoveTo(0));

            // Deck (y=1)
            b.Fill(V(1, 1, 5), V(2, 1, 6), p.Path);
            b.Fill(V(1, -2, 6), V(1, 0, 6), p.Column);

            // Sled on the deck's edge: rides along -Z up to 3 cells
            var sled = b.Slider(V(0, 1, 6), V(0, 0, 1), -3, 0);
            b.Block(V(0, 1, 6), p.Moving, sled.transform);
            b.Block(V(0, 1, 7), p.Moving, sled.transform);
            b.SlideHandle(V(0, 2, 7), sled);
            b.Rail(V(0, 1, 3), V(0, 1, 7));

            // Low far ledge (illusion target), stairs, tower
            b.Fill(V(-3, 0, 1), V(-2, 0, 2), p.Path);
            b.Fill(V(-3, -1, 0), V(-3, 0, 0), p.Column);
            b.Stairs(V(-3, 1, 0), Dir.South, p.Stair);
            b.Fill(V(-4, -3, -2), V(-3, 1, -1), p.Tower);
            b.Flag(V(-4, 2, -1));

            b.MarkIllusion(V(0, 1, 6), V(-2, 0, 2));

            b.PlayerStart(V(7, 0, 6));
            b.Goal(V(-4, 1, -2));
        }
    }
}
