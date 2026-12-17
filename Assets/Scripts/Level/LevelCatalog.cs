namespace MyGift
{
    /// <summary>Stage order. Add new LevelDefinition subclasses here.</summary>
    public static class LevelCatalog
    {
        static readonly LevelDefinition[] levels =
        {
            new Level01_FirstSteps(),
            new Level02_TurningBridge(),
            new Level03_TogetherAcross(),
            new Level04_RisingStairs(),
            new Level05_AsItLooks(),
            new Level06_SkyLift(),
            new Level07_SpinningIsle(),
            new Level08_Drawbridges(),
            new Level09_AllTogether(),
            new Level10_ToYou(),
            new Level11_MistForest(),
            new Level12_Lighthouse(),
            new Level13_SnowBridge(),
            new Level14_DesertMirage(),
            new Level15_BlossomWheels(),
            new Level16_CloudCastle(),
            new Level17_FireflyGarden(),
            new Level18_RainCanal(),
            new Level19_AuroraGlacier(),
            new Level20_StarSea(),
        };

        public static int Count => levels.Length;
        public static LevelDefinition Get(int index) => levels[index];
    }
}
