using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// One stage. To add a stage: subclass this, implement Build with the LevelBuilder API,
    /// and register it in LevelCatalog. Everything else (graph, camera, UI, flow) is automatic.
    /// </summary>
    public abstract class LevelDefinition
    {
        public abstract string Title { get; }
        public virtual string Subtitle => "";
        public virtual string Hint => "";
        /// <summary>Shown after clearing the stage — a personal message for the player.</summary>
        public virtual string ClearMessage => "";
        public virtual string Bgm => "Stage1BGM";
        /// <summary>Allow illusion links on every node. Usually leave false and use LevelBuilder.MarkIllusion.</summary>
        public virtual bool AllowIllusion => false;
        /// <summary>The last stage gets a bigger celebration.</summary>
        public virtual bool IsFinale => false;
        /// <summary>Finale only: the closing card shown after the clear message (the last thing she reads).</summary>
        public virtual string EndingMessage =>
            "모든 장을 지나왔어요.\n\n다시 보고 싶은 장이 있으면\nEsc 메뉴에서 언제든 골라 볼 수 있어요.";
        public virtual Palette Palette => Palette.Dawn;
        /// <summary>Weather, sea, fog, sky effects.</summary>
        public virtual EnvSettings Env => new EnvSettings();
        /// <summary>Something the heroine carries through this stage.</summary>
        public virtual HeldItem HeldItem => HeldItem.None;

        public abstract void Build(LevelBuilder b);

        protected static Vector3Int V(int x, int y, int z) => new Vector3Int(x, y, z);
    }

    /// <summary>Colour set for one stage.</summary>
    public partial class Palette
    {
        /// <summary>Dark sky: stage title/hint text is drawn light instead of dark.</summary>
        public bool DarkSky;

        public Color BgTop, BgBottom, Fog;
        public Color Ground, Path, Column, Stair, Tower;
        public Color Leaf, Trunk, Accent, GiftBox, GiftRibbon;
        /// <summary>Colour for geometry that moves (rotators, sliders) so players can spot it.</summary>
        public Color Moving;

        static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.magenta;

        public static readonly Palette Dawn = new Palette
        {
            BgTop = Hex("#F6C9C4"),
            BgBottom = Hex("#FDEBDD"),
            Fog = Hex("#FCE3D6"),
            Ground = Hex("#F1DFCB"),
            Path = Hex("#E9CDB6"),
            Column = Hex("#C9AFC9"),
            Stair = Hex("#EED8C4"),
            Tower = Hex("#D7BFD8"),
            Leaf = Hex("#8FC1A2"),
            Trunk = Hex("#9C7A6B"),
            Accent = Hex("#E8798F"),
            GiftBox = Hex("#FFF4EC"),
            GiftRibbon = Hex("#EE6B88"),
            Moving = Hex("#F5B9A0"),
        };

        public static readonly Palette Meadow = new Palette
        {
            BgTop = Hex("#BFE3DA"),
            BgBottom = Hex("#F6F2E3"),
            Fog = Hex("#EDF2E4"),
            Ground = Hex("#F4EAD9"),
            Path = Hex("#E8D8C2"),
            Column = Hex("#A3C7C2"),
            Stair = Hex("#F0E4D1"),
            Tower = Hex("#BBD6D1"),
            Leaf = Hex("#EFA7BA"),
            Trunk = Hex("#8E6E64"),
            Accent = Hex("#F08A5D"),
            GiftBox = Hex("#FFF7EE"),
            GiftRibbon = Hex("#EE6B88"),
            Moving = Hex("#F7C08F"),
        };

        public static readonly Palette Twilight = new Palette
        {
            BgTop = Hex("#C9B6E4"),
            BgBottom = Hex("#FBE3E8"),
            Fog = Hex("#F4E1EA"),
            Ground = Hex("#F5E6E0"),
            Path = Hex("#EBD3CD"),
            Column = Hex("#B39CC8"),
            Stair = Hex("#F2DED8"),
            Tower = Hex("#CDB8DE"),
            Leaf = Hex("#9BCFB8"),
            Trunk = Hex("#8A6F78"),
            Accent = Hex("#F2A65A"),
            GiftBox = Hex("#FFF6F0"),
            GiftRibbon = Hex("#E0607E"),
            Moving = Hex("#A8D5E2"),
        };
        public static readonly Palette Sunny = new Palette
        {
            BgTop = Hex("#FFE3A3"),
            BgBottom = Hex("#FFF6E5"),
            Fog = Hex("#FFF1D6"),
            Ground = Hex("#F7E8D0"),
            Path = Hex("#EFD7B5"),
            Column = Hex("#E9B98E"),
            Stair = Hex("#F5E2C6"),
            Tower = Hex("#F2C9A0"),
            Leaf = Hex("#A5CF8E"),
            Trunk = Hex("#9A7458"),
            Accent = Hex("#E86A5C"),
            GiftBox = Hex("#FFFDF6"),
            GiftRibbon = Hex("#E2586E"),
            Moving = Hex("#8FC7E8"),
        };

        public static readonly Palette Ocean = new Palette
        {
            BgTop = Hex("#A9D6EE"),
            BgBottom = Hex("#EAF6F7"),
            Fog = Hex("#E1F1F4"),
            Ground = Hex("#F2ECE0"),
            Path = Hex("#E3D9C6"),
            Column = Hex("#86B6CF"),
            Stair = Hex("#EEE6D6"),
            Tower = Hex("#9EC7DC"),
            Leaf = Hex("#7FC2A6"),
            Trunk = Hex("#866B5E"),
            Accent = Hex("#F2896B"),
            GiftBox = Hex("#FFFFFF"),
            GiftRibbon = Hex("#EA6A86"),
            Moving = Hex("#F6C77C"),
        };

        public static readonly Palette Lilac = new Palette
        {
            BgTop = Hex("#D9C4EC"),
            BgBottom = Hex("#F8EEF6"),
            Fog = Hex("#F2E6F1"),
            Ground = Hex("#F3E7E7"),
            Path = Hex("#E6D2D8"),
            Column = Hex("#B9A0D2"),
            Stair = Hex("#F1E2E4"),
            Tower = Hex("#CDB7E3"),
            Leaf = Hex("#9ED2C0"),
            Trunk = Hex("#85697A"),
            Accent = Hex("#F29E6B"),
            GiftBox = Hex("#FFF9F6"),
            GiftRibbon = Hex("#DD5F86"),
            Moving = Hex("#9FD0E4"),
        };

        public static readonly Palette Starry = new Palette
        {
            BgTop = Hex("#A7A9DE"),
            BgBottom = Hex("#F1E2EE"),
            Fog = Hex("#E7DDEF"),
            Ground = Hex("#EDE5EE"),
            Path = Hex("#DDD0E2"),
            Column = Hex("#8E8FC8"),
            Stair = Hex("#E8DEEA"),
            Tower = Hex("#A9A6D6"),
            Leaf = Hex("#8FC5B6"),
            Trunk = Hex("#7A6478"),
            Accent = Hex("#F5B25E"),
            GiftBox = Hex("#FFFBF2"),
            GiftRibbon = Hex("#E66A8C"),
            Moving = Hex("#F4C48B"),
        };

        public static readonly Palette Rose = new Palette
        {
            BgTop = Hex("#F7B7C5"),
            BgBottom = Hex("#FFF0EC"),
            Fog = Hex("#FFE6E6"),
            Ground = Hex("#FBEAE4"),
            Path = Hex("#F2D6D0"),
            Column = Hex("#E5A1B4"),
            Stair = Hex("#F8E4DE"),
            Tower = Hex("#EDB9C6"),
            Leaf = Hex("#A8D3B0"),
            Trunk = Hex("#946D6D"),
            Accent = Hex("#E8566F"),
            GiftBox = Hex("#FFFFFF"),
            GiftRibbon = Hex("#E23E64"),
            Moving = Hex("#F6C58E"),
        };

    }
}
