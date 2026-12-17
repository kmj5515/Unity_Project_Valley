using UnityEngine;

namespace MyGift
{
    public enum Weather { None, Snow, Petals, Rain, Fireflies, Dust }

    /// <summary>Something the heroine carries through a stage.</summary>
    public enum HeldItem { None, Flowers, Cake, Gift }

    /// <summary>
    /// Per-stage atmosphere: weather particles, sea, fog, mist banks, clouds, stars, aurora.
    /// Pure data — EnvironmentFx turns it into objects when the stage loads.
    /// </summary>
    public class EnvSettings
    {
        public Weather Weather = Weather.None;
        public float WeatherDensity = 1f;

        public bool Sea;
        public float SeaLevel = -0.75f;
        public Color SeaColor = new Color(0.37f, 0.7f, 0.85f);

        /// <summary>Height fog: geometry fades into the palette's Fog colour from FogTop down to FogBottom.</summary>
        public float FogStrength = 0.85f;
        public float FogTop = 0f;
        public float FogBottom = -4.5f;

        public bool Mist;
        public bool Clouds;
        public bool Stars;
        public bool Aurora;
    }
}
