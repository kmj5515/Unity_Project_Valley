using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Builds a stage's atmosphere from its EnvSettings. Everything is parented under the level
    /// root, so it is destroyed together with the stage.
    /// </summary>
    public static class EnvironmentFx
    {
        static Material particleSoft, particleSharp;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => particleSoft = particleSharp = null;

        static Material Particle(bool sharp)
        {
            ref var m = ref sharp ? ref particleSharp : ref particleSoft;
            if (m == null)
            {
                m = new Material(Shader.Find("MyGift/SoftParticle")) { name = sharp ? "ParticleSharp" : "ParticleSoft" };
                m.SetFloat("_Softness", sharp ? 0.25f : 0.9f);
            }
            return m;
        }

        public static void Build(Transform root, LevelDefinition def, Bounds b, Camera cam)
        {
            var env = def.Env;
            var pal = def.Palette;
            var fx = new GameObject("Environment").transform;
            fx.SetParent(root, false);

            if (env.Sea) Sea(fx, b, env, pal);
            switch (env.Weather)
            {
                case Weather.Snow: Snow(fx, b, env.WeatherDensity); break;
                case Weather.Petals: Petals(fx, b, env.WeatherDensity); break;
                case Weather.Rain: Rain(fx, b, env.WeatherDensity); break;
                case Weather.Fireflies: Fireflies(fx, b, env.WeatherDensity); break;
                case Weather.Dust: Dust(fx, b, env.WeatherDensity); break;
            }
            if (env.Mist) Mist(fx, b, pal.Fog);
            if (env.Clouds) Clouds(fx, b);
            if (env.Stars) Stars(fx, b, cam);
            if (env.Aurora) Aurora(fx, b, cam);
        }

        // ------------------------------------------------------------------ particles

        static ParticleSystem MakeSystem(Transform parent, string name, Vector3 position, bool sharp)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = Particle(sharp);
            r.renderMode = ParticleSystemRenderMode.Billboard;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;

            var main = ps.main;
            main.loop = true;
            main.prewarm = true;
            main.duration = 10f;
            main.startSpeed = 0f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            return ps;
        }

        static void Velocity(ParticleSystem ps, Vector2 x, Vector2 y, Vector2 z)
        {
            var v = ps.velocityOverLifetime;
            v.enabled = true;
            v.space = ParticleSystemSimulationSpace.World;
            v.x = new ParticleSystem.MinMaxCurve(x.x, x.y);
            v.y = new ParticleSystem.MinMaxCurve(y.x, y.y);
            v.z = new ParticleSystem.MinMaxCurve(z.x, z.y);
        }

        static void FadeInOut(ParticleSystem ps, float peakAlpha = 1f, float fadeIn = 0.15f, float fadeOut = 0.8f)
        {
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(peakAlpha, fadeIn), new GradientAlphaKey(peakAlpha, fadeOut), new GradientAlphaKey(0f, 1f) });
            col.color = g;
        }

        static void BoxShape(ParticleSystem ps, Vector3 scale)
        {
            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = scale;
        }

        static void Noise(ParticleSystem ps, float strength, float frequency = 0.3f)
        {
            var n = ps.noise;
            n.enabled = true;
            n.strength = strength;
            n.frequency = frequency;
            n.scrollSpeed = 0.2f;
        }

        static Vector3 Area(Bounds b, float pad) => new Vector3(b.size.x + pad, 0.5f, b.size.z + pad);

        static void Snow(Transform parent, Bounds b, float density)
        {
            float height = b.size.y + 10f;
            var ps = MakeSystem(parent, "Snow", new Vector3(b.center.x, b.max.y + 4f, b.center.z), false);
            var main = ps.main;
            main.startLifetime = height / 0.7f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.15f);
            main.startColor = new Color(1f, 1f, 1f, 0.95f);
            main.maxParticles = 1500;
            var em = ps.emission;
            em.rateOverTime = 70f * density;
            BoxShape(ps, Area(b, 14f));
            Velocity(ps, new Vector2(-0.15f, 0.25f), new Vector2(-0.9f, -0.55f), new Vector2(-0.15f, 0.15f));
            Noise(ps, 0.25f);
            FadeInOut(ps, 1f, 0.05f, 0.9f);
            ps.Play();
        }

        static void Petals(Transform parent, Bounds b, float density)
        {
            float height = b.size.y + 10f;
            var ps = MakeSystem(parent, "Petals", new Vector3(b.center.x - 3f, b.max.y + 4f, b.center.z), true);
            var main = ps.main;
            main.startLifetime = height / 0.5f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.16f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.78f, 0.85f, 0.95f), new Color(1f, 0.9f, 0.93f, 0.95f));
            main.maxParticles = 800;
            var em = ps.emission;
            em.rateOverTime = 28f * density;
            BoxShape(ps, Area(b, 16f));
            Velocity(ps, new Vector2(0.2f, 0.55f), new Vector2(-0.6f, -0.35f), new Vector2(-0.2f, 0.2f));
            Noise(ps, 0.45f, 0.25f);
            FadeInOut(ps, 1f, 0.05f, 0.9f);
            var sz = ps.sizeOverLifetime; // flutter
            sz.enabled = true;
            sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
                new Keyframe(0f, 1f), new Keyframe(0.25f, 0.55f), new Keyframe(0.5f, 1f), new Keyframe(0.75f, 0.55f), new Keyframe(1f, 1f)));
            ps.Play();
        }

        static void Rain(Transform parent, Bounds b, float density)
        {
            float height = b.size.y + 10f;
            var ps = MakeSystem(parent, "Rain", new Vector3(b.center.x, b.max.y + 4f, b.center.z), false);
            var r = ps.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Stretch;
            r.velocityScale = 0.05f;
            r.lengthScale = 1f;
            var main = ps.main;
            main.startLifetime = height / 10f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.05f);
            main.startColor = new Color(0.85f, 0.92f, 1f, 0.55f);
            main.maxParticles = 1500;
            var em = ps.emission;
            em.rateOverTime = 260f * density;
            BoxShape(ps, Area(b, 14f));
            Velocity(ps, new Vector2(-0.8f, -0.6f), new Vector2(-11f, -9f), new Vector2(0.3f, 0.5f));
            ps.Play();
        }

        static void Fireflies(Transform parent, Bounds b, float density)
        {
            var ps = MakeSystem(parent, "Fireflies", b.center, false);
            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(4f, 7f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.16f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.95f, 0.55f, 1f), new Color(0.8f, 1f, 0.6f, 1f));
            main.maxParticles = 200;
            var em = ps.emission;
            em.rateOverTime = 14f * density;
            BoxShape(ps, b.size + new Vector3(4f, 2f, 4f));
            Noise(ps, 0.6f, 0.4f);
            FadeInOut(ps, 1f, 0.3f, 0.6f);
            ps.Play();
        }

        static void Dust(Transform parent, Bounds b, float density)
        {
            var ps = MakeSystem(parent, "Dust", b.center - new Vector3(b.extents.x + 4f, 0f, 0f), false);
            var main = ps.main;
            main.startLifetime = (b.size.x + 12f) / 0.9f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.1f);
            main.startColor = new Color(1f, 0.93f, 0.78f, 0.7f);
            main.maxParticles = 600;
            var em = ps.emission;
            em.rateOverTime = 20f * density;
            BoxShape(ps, new Vector3(1f, b.size.y + 4f, b.size.z + 10f));
            Velocity(ps, new Vector2(0.7f, 1.1f), new Vector2(-0.05f, 0.15f), new Vector2(-0.3f, 0.1f));
            Noise(ps, 0.3f);
            FadeInOut(ps, 1f, 0.1f, 0.85f);
            ps.Play();
        }

        static void Mist(Transform parent, Bounds b, Color fog)
        {
            var ps = MakeSystem(parent, "Mist", new Vector3(b.center.x, b.min.y + b.size.y * 0.3f, b.center.z), false);
            var main = ps.main;
            main.startLifetime = 14f;
            main.startSize = new ParticleSystem.MinMaxCurve(4f, 8f);
            var c = Color.Lerp(fog, Color.white, 0.4f);
            c.a = 0.22f;
            main.startColor = c;
            main.maxParticles = 60;
            var em = ps.emission;
            em.rateOverTime = 3.5f;
            BoxShape(ps, new Vector3(b.size.x + 10f, b.size.y * 0.6f, b.size.z + 10f));
            Velocity(ps, new Vector2(0.15f, 0.3f), new Vector2(-0.02f, 0.02f), new Vector2(-0.1f, 0.05f));
            FadeInOut(ps, 1f, 0.3f, 0.7f);
            ps.Play();
        }

        // ------------------------------------------------------------------ sky / sea

        /// <summary>Position and rotation for things placed "in the sky" behind the level, facing the camera.</summary>
        static void SkyPlacement(Transform t, Bounds b, float behind)
        {
            t.position = b.center - Iso.TowardCamera * behind;
            t.rotation = Iso.CameraRotation;
        }

        static void Stars(Transform parent, Bounds b, Camera cam)
        {
            var ps = MakeSystem(parent, "Stars", Vector3.zero, false);
            SkyPlacement(ps.transform, b, 40f);
            var main = ps.main;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.startLifetime = new ParticleSystem.MinMaxCurve(2.5f, 6f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.13f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 1f, 1f, 1f), new Color(1f, 0.92f, 0.75f, 1f));
            main.maxParticles = 400;
            var em = ps.emission;
            em.rateOverTime = 70f;
            float h = cam.orthographicSize * 2.4f;
            BoxShape(ps, new Vector3(h * 2.4f, h, 1f));
            FadeInOut(ps, 1f, 0.3f, 0.7f);
            ps.Play();
        }

        static void Aurora(Transform parent, Bounds b, Camera cam)
        {
            float h = cam.orthographicSize;
            var colors = new[] { new Color(0.45f, 1f, 0.75f), new Color(0.4f, 0.85f, 1f), new Color(0.8f, 0.6f, 1f) };
            for (int i = 0; i < colors.Length; i++)
            {
                var go = new GameObject("Aurora" + i);
                go.transform.SetParent(parent, false);
                SkyPlacement(go.transform, b, 35f + i);
                var band = go.AddComponent<AuroraBand>();
                band.Init(colors[i], width: h * 4.5f, height: h * (0.35f + 0.1f * i), yOffset: h * (0.35f + 0.18f * i), phase: i * 1.7f);
            }
        }

        static void Sea(Transform parent, Bounds b, EnvSettings env, Palette pal)
        {
            const int cells = 90;
            const float size = 1.4f;
            var verts = new Vector3[(cells + 1) * (cells + 1)];
            float half = cells * size * 0.5f;
            for (int z = 0; z <= cells; z++)
                for (int x = 0; x <= cells; x++)
                    verts[z * (cells + 1) + x] = new Vector3(x * size - half, 0f, z * size - half);
            var tris = new int[cells * cells * 6];
            int t = 0;
            for (int z = 0; z < cells; z++)
                for (int x = 0; x < cells; x++)
                {
                    int i = z * (cells + 1) + x;
                    tris[t++] = i; tris[t++] = i + cells + 1; tris[t++] = i + 1;
                    tris[t++] = i + 1; tris[t++] = i + cells + 1; tris[t++] = i + cells + 2;
                }
            var mesh = new Mesh { name = "Sea", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.vertices = verts;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.bounds = new Bounds(Vector3.zero, new Vector3(cells * size, 2f, cells * size));

            var go = new GameObject("Sea");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(b.center.x, env.SeaLevel, b.center.z);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            var mat = new Material(Shader.Find("MyGift/Sea")) { name = "Sea" };
            mat.SetColor("_BaseColor", env.SeaColor);
            mat.SetColor("_HorizonColor", pal.BgBottom);
            mat.SetFloat("_HorizonDistance", Mathf.Max(b.size.x, b.size.z) + 18f);
            mat.SetVector("_Center", new Vector4(b.center.x, env.SeaLevel, b.center.z, 0f));
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            go.AddComponent<OwnedAssets>().Add(mesh, mat);
        }

        static void Clouds(Transform parent, Bounds b)
        {
            var rng = new System.Random(Mathf.RoundToInt(b.center.x * 31 + b.center.z * 17));
            for (int i = 0; i < 11; i++)
            {
                var pos = new Vector3(
                    b.center.x + (float)(rng.NextDouble() - 0.5) * (b.size.x + 12f),
                    b.min.y + (float)rng.NextDouble() * b.size.y * 0.55f - 1f,
                    b.center.z + (float)(rng.NextDouble() - 0.5) * (b.size.z + 12f));
                var cloud = Props2.Model("Models/Cloud_0" + (1 + i % 6), parent, pos, 2.2f + (float)rng.NextDouble() * 2.2f, Color.white);
                if (cloud == null) cloud = Props2.FallbackCloud(parent, pos);
                cloud.transform.rotation = Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, 0f);
                var drift = cloud.AddComponent<Drifter>();
                drift.velocity = new Vector3(0.18f + (float)rng.NextDouble() * 0.2f, 0f, -0.08f);
                drift.minX = b.min.x - 10f;
                drift.maxX = b.max.x + 10f;
            }
        }
    }

    /// <summary>Destroys runtime-created meshes/materials together with their GameObject.</summary>
    public class OwnedAssets : MonoBehaviour
    {
        readonly System.Collections.Generic.List<Object> owned = new System.Collections.Generic.List<Object>();
        public void Add(params Object[] objects) => owned.AddRange(objects);
        void OnDestroy()
        {
            foreach (var o in owned) if (o != null) Destroy(o);
        }
    }

    /// <summary>Moves slowly and wraps around on X (clouds).</summary>
    public class Drifter : MonoBehaviour
    {
        public Vector3 velocity = new Vector3(0.2f, 0f, 0f);
        public float minX = -20f, maxX = 20f;

        void Update()
        {
            var p = transform.position + velocity * Time.deltaTime;
            if (p.x > maxX) p.x = minX;
            transform.position = p;
        }
    }

    /// <summary>A waving translucent ribbon in the sky.</summary>
    public class AuroraBand : MonoBehaviour
    {
        const int Segments = 40;
        Mesh mesh;
        Material mat;
        Vector3[] verts;
        float width, height, yOffset, phase;

        public void Init(Color color, float width, float height, float yOffset, float phase)
        {
            this.width = width;
            this.height = height;
            this.yOffset = yOffset;
            this.phase = phase;

            verts = new Vector3[(Segments + 1) * 3];
            var colors = new Color[verts.Length];
            var tris = new int[Segments * 12];
            var c0 = MaterialLib.ToVertexColor(new Color(color.r, color.g, color.b, 0f));
            var c1 = MaterialLib.ToVertexColor(new Color(color.r, color.g, color.b, 0.45f));
            for (int i = 0; i <= Segments; i++)
            {
                colors[i * 3] = c0;
                colors[i * 3 + 1] = c1;
                colors[i * 3 + 2] = c0;
            }
            int t = 0;
            for (int i = 0; i < Segments; i++)
            {
                for (int k = 0; k < 2; k++)
                {
                    int a = i * 3 + k, bIdx = (i + 1) * 3 + k;
                    tris[t++] = a; tris[t++] = a + 1; tris[t++] = bIdx + 1;
                    tris[t++] = a; tris[t++] = bIdx + 1; tris[t++] = bIdx;
                }
            }
            mesh = new Mesh { name = "Aurora" };
            UpdateVerts();
            mesh.colors = colors;
            mesh.triangles = tris;
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * (width * 2f));

            gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = gameObject.AddComponent<MeshRenderer>();
            mat = MaterialLib.NewFade(Color.white, 2990);
            r.sharedMaterial = mat;
        }

        void UpdateVerts()
        {
            float time = Time.time * 0.4f + phase;
            for (int i = 0; i <= Segments; i++)
            {
                float u = i / (float)Segments;
                float x = (u - 0.5f) * width;
                float wave = Mathf.Sin(u * 7f + time) * height * 0.35f + Mathf.Sin(u * 13f - time * 1.3f) * height * 0.12f;
                float h = height * (0.7f + 0.3f * Mathf.Sin(u * 5f + time * 0.7f));
                verts[i * 3] = new Vector3(x, yOffset + wave - h * 0.5f, 0f);
                verts[i * 3 + 1] = new Vector3(x, yOffset + wave, 0f);
                verts[i * 3 + 2] = new Vector3(x, yOffset + wave + h * 0.5f, 0f);
            }
            mesh.vertices = verts;
        }

        void Update()
        {
            if (mesh != null) UpdateVerts();
        }

        void OnDestroy()
        {
            if (mesh != null) Destroy(mesh);
            if (mat != null) Destroy(mat);
        }
    }
}
