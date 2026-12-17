namespace MyGift
{
    /// <summary>Theme palettes for stages 11–20.</summary>
    public partial class Palette
    {
        static Palette Make(string bgTop, string bgBottom, string fog, string ground, string path, string column,
            string stair, string tower, string leaf, string trunk, string accent, string giftBox, string giftRibbon,
            string moving, bool darkSky = false) => new Palette
        {
            BgTop = Hex(bgTop), BgBottom = Hex(bgBottom), Fog = Hex(fog),
            Ground = Hex(ground), Path = Hex(path), Column = Hex(column), Stair = Hex(stair), Tower = Hex(tower),
            Leaf = Hex(leaf), Trunk = Hex(trunk), Accent = Hex(accent), GiftBox = Hex(giftBox), GiftRibbon = Hex(giftRibbon),
            Moving = Hex(moving), DarkSky = darkSky,
        };

        public static readonly Palette Mist = Make("#C9D3CF", "#EEF1EC", "#E4E9E4", "#E7E3D6", "#D9D3C2", "#9FB0A8", "#E3DED0", "#B4C2BB", "#7FA58F", "#7B6A5E", "#E58C6B", "#FFFFFF", "#E06A86", "#C7B8DB");
        public static readonly Palette Harbor = Make("#9FD3F0", "#E8F6FB", "#D8EEF6", "#F3EBDD", "#E5D7BF", "#C9B9A3", "#EFE5D3", "#FFFFFF", "#7CC2A0", "#8A6B58", "#E5584F", "#FFFFFF", "#E8667F", "#F1B66A");
        public static readonly Palette Snowfield = Make("#C8D8EC", "#F4F7FB", "#EEF2F8", "#F7F9FC", "#E4E9F1", "#A9B7CC", "#EEF2F7", "#C3CFE2", "#E9F1F7", "#7E6E6A", "#D9545F", "#FFFFFF", "#D9455F", "#E8B27C");
        public static readonly Palette Blossom = Make("#FAD3DF", "#FFF4F2", "#FDEAEC", "#F7EDE4", "#EEDCCF", "#D9A9BE", "#F5E7DE", "#E9C2D1", "#F4AFC6", "#8C6667", "#E0708A", "#FFFFFF", "#E2557A", "#A9D7C7");
        public static readonly Palette Desert = Make("#F9D29C", "#FFF1DC", "#FBE6C7", "#F1D9AE", "#E7C998", "#D9A46E", "#EED6AA", "#E4B27A", "#9DBB7E", "#8C6A4C", "#D9644A", "#FFFDF6", "#D94F63", "#8DC3D6");
        public static readonly Palette Skyward = Make("#8EC9F2", "#EAF6FF", "#DDEFFC", "#F5F1EA", "#E7E0D3", "#B9C6D6", "#F1ECE3", "#CBD5E2", "#8CC9A8", "#86705F", "#F08C5A", "#FFFFFF", "#E8648A", "#F3C46F");
        public static readonly Palette Firefly = Make("#2E3A66", "#5E6496", "#4B5486", "#9AA3C8", "#8A93BD", "#56608F", "#A2AACF", "#6C76A6", "#4F8A7B", "#5A4B5E", "#F6C35B", "#FFF6E0", "#F2789A", "#E9B77A", darkSky: true);
        public static readonly Palette Rain = Make("#9AA9BB", "#DDE3EA", "#CDD5DE", "#D9DDDF", "#C7CDD2", "#8796A8", "#D2D7DC", "#A2AFBE", "#7FA99A", "#6F6560", "#F0B44C", "#FFFFFF", "#E36B8B", "#E39A6C");
        public static readonly Palette Glacier = Make("#1F3557", "#5B7FA8", "#4C6F98", "#E6EEF5", "#CBD9E6", "#7F9CBF", "#DCE6EF", "#9DB6D2", "#DDEAF3", "#6E6872", "#7FE0C4", "#FFFFFF", "#E46A9A", "#A7C8F0", darkSky: true);
        public static readonly Palette Galaxy = Make("#241F4A", "#6B5A9E", "#3D3470", "#E9E2F2", "#D6CCE6", "#8F7FBF", "#E2DAEE", "#A898D0", "#9FD3C6", "#75657E", "#FFC86B", "#FFF8EC", "#F26D9A", "#F7B6C8", darkSky: true);
    }
}
