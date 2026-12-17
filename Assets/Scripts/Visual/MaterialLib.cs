using System.Collections.Generic;
using UnityEngine;

namespace MyGift
{
    /// <summary>Runtime material cache. Shaders live in Resources/Shaders so they are always in builds.</summary>
    public static class MaterialLib
    {
        static Shader flatShader;
        static Shader fadeShader;
        static readonly Dictionary<Color32, Material> flatCache = new Dictionary<Color32, Material>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => flatCache.Clear();

        static Shader FlatShader => flatShader != null ? flatShader : (flatShader = Find("MyGift/IsoFlat"));
        static Shader FadeShader => fadeShader != null ? fadeShader : (fadeShader = Find("MyGift/UnlitFade"));

        static Shader Find(string name)
        {
            var s = Shader.Find(name);
            if (s == null)
            {
                Debug.LogError($"[MaterialLib] Shader '{name}' not found, falling back to URP Unlit.");
                s = Shader.Find("Universal Render Pipeline/Unlit");
            }
            return s;
        }

        /// <summary>Shared opaque iso-shaded material for a colour.</summary>
        public static Material Flat(Color color)
        {
            var key = (Color32)color;
            if (flatCache.TryGetValue(key, out var m) && m != null) return m;
            m = new Material(FlatShader) { name = "Flat_" + ColorUtility.ToHtmlStringRGB(color), enableInstancing = true };
            m.SetColor("_BaseColor", color);
            flatCache[key] = m;
            return m;
        }

        /// <summary>New (unshared) transparent material, for things that animate their alpha.</summary>
        public static Material NewFade(Color color, int renderQueue = 3000)
        {
            var m = new Material(FadeShader) { name = "Fade", renderQueue = renderQueue };
            m.SetColor("_BaseColor", color);
            return m;
        }

        /// <summary>Vertex colours are not colour-space converted by Unity, material colours are.</summary>
        public static Color ToVertexColor(Color c)
            => QualitySettings.activeColorSpace == ColorSpace.Linear ? c.linear : c;

        public static void SetFog(Color color, float strength, float top, float bottom)
        {
            var c = color;
            c.a = strength;
            Shader.SetGlobalColor("_IsoFogColor", c);
            Shader.SetGlobalFloat("_IsoFogTop", top);
            Shader.SetGlobalFloat("_IsoFogBottom", bottom);
        }
    }
}
