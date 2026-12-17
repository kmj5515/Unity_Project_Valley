using UnityEngine;

namespace MyGift
{
    /// <summary>Procedural decorative props and the character model. No colliders unless stated.</summary>
    public static class Props
    {
        public static GameObject Part(string name, Mesh mesh, Color color, Transform parent, Vector3 localPos, Vector3 localScale, Quaternion? localRot = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = localRot ?? Quaternion.identity;
            go.transform.localScale = localScale;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = MaterialLib.Flat(color);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            return go;
        }

        static Mesh CubeMesh => MeshFactory.Primitive(PrimitiveType.Cube);
        static Mesh SphereMesh => MeshFactory.Primitive(PrimitiveType.Sphere);
        static Mesh CylinderMesh => MeshFactory.Primitive(PrimitiveType.Cylinder);

        /// <summary>Little pine tree standing on the floor at <paramref name="basePos"/>.</summary>
        public static GameObject Tree(Transform parent, Vector3 basePos, Color leaf, Color trunk)
        {
            var root = new GameObject("Tree");
            root.transform.SetParent(parent, false);
            root.transform.position = basePos;
            Part("Trunk", CylinderMesh, trunk, root.transform, new Vector3(0, 0.15f, 0), new Vector3(0.12f, 0.15f, 0.12f));
            Part("Leaves1", MeshFactory.Cone, leaf, root.transform, new Vector3(0, 0.22f, 0), new Vector3(0.62f, 0.5f, 0.62f));
            Part("Leaves2", MeshFactory.Cone, Color.Lerp(leaf, Color.white, 0.12f), root.transform, new Vector3(0, 0.48f, 0), new Vector3(0.46f, 0.42f, 0.46f));
            return root;
        }

        /// <summary>Pole with a waving pennant.</summary>
        public static GameObject Flag(Transform parent, Vector3 basePos, Color pole, Color cloth)
        {
            var root = new GameObject("Flag");
            root.transform.SetParent(parent, false);
            root.transform.position = basePos;
            Part("Pole", CylinderMesh, pole, root.transform, new Vector3(0, 0.45f, 0), new Vector3(0.05f, 0.45f, 0.05f));
            Part("Knob", SphereMesh, pole, root.transform, new Vector3(0, 0.92f, 0), Vector3.one * 0.09f);
            var pivot = new GameObject("ClothPivot").transform;
            pivot.SetParent(root.transform, false);
            pivot.localPosition = new Vector3(0, 0.75f, 0);
            Part("Cloth", MeshFactory.Cone, cloth, pivot, new Vector3(0, 0, 0.03f), new Vector3(0.06f, 0.4f, 0.26f), Quaternion.Euler(90, 0, 0));
            var sway = pivot.gameObject.AddComponent<Sway>();
            sway.amplitude = 12f;
            sway.speed = 2.2f;
            return root;
        }

        /// <summary>Floating gift box (the goal of every stage).</summary>
        public static GameObject Gift(Transform parent, Vector3 floorPos, Color box, Color ribbon)
        {
            var root = new GameObject("Gift");
            root.transform.SetParent(parent, false);
            root.transform.position = floorPos;

            var pad = Part("Pad", MeshFactory.Ring, ribbon, root.transform, new Vector3(0, 0.02f, 0), new Vector3(0.9f, 1f, 0.9f));
            pad.AddComponent<Spinner>().degreesPerSecond = 25f;

            var floating = new GameObject("Floating").transform;
            floating.SetParent(root.transform, false);
            floating.localPosition = new Vector3(0, 0.42f, 0);
            var bob = floating.gameObject.AddComponent<Bobber>();
            bob.amplitude = 0.06f;
            bob.speed = 2f;
            var spin = floating.gameObject.AddComponent<Spinner>();
            spin.degreesPerSecond = 40f;

            const float s = 0.3f;
            Part("Box", CubeMesh, box, floating, Vector3.zero, Vector3.one * s);
            Part("RibbonA", CubeMesh, ribbon, floating, Vector3.zero, new Vector3(s + 0.02f, s + 0.02f, 0.07f));
            Part("RibbonB", CubeMesh, ribbon, floating, Vector3.zero, new Vector3(0.07f, s + 0.02f, s + 0.02f));
            Part("BowL", SphereMesh, ribbon, floating, new Vector3(-0.06f, s * 0.5f + 0.04f, 0), new Vector3(0.11f, 0.07f, 0.07f));
            Part("BowR", SphereMesh, ribbon, floating, new Vector3(0.06f, s * 0.5f + 0.04f, 0), new Vector3(0.11f, 0.07f, 0.07f));
            return root;
        }

        /// <summary>The heroine: a small figure in a flared dress with a bow. Pivot at the feet, faces +Z.</summary>
        public static Transform Character(Transform parent, Color dress, Color skin, Color hair, Color bow)
        {
            var root = new GameObject("Model").transform;
            root.SetParent(parent, false);

            Part("Dress", MeshFactory.Cone, dress, root, new Vector3(0, 0f, 0), new Vector3(0.36f, 0.44f, 0.36f));
            Part("Collar", SphereMesh, Color.Lerp(dress, Color.white, 0.5f), root, new Vector3(0, 0.36f, 0), new Vector3(0.12f, 0.05f, 0.12f));
            Part("Head", SphereMesh, skin, root, new Vector3(0, 0.47f, 0), Vector3.one * 0.2f);
            Part("Hair", SphereMesh, hair, root, new Vector3(0, 0.5f, -0.02f), new Vector3(0.22f, 0.2f, 0.21f));
            Part("Bun", SphereMesh, hair, root, new Vector3(0, 0.6f, -0.06f), Vector3.one * 0.1f);
            Part("BowL", SphereMesh, bow, root, new Vector3(-0.05f, 0.62f, -0.02f), new Vector3(0.08f, 0.05f, 0.05f));
            Part("BowR", SphereMesh, bow, root, new Vector3(0.05f, 0.62f, -0.02f), new Vector3(0.08f, 0.05f, 0.05f));
            Part("EyeL", SphereMesh, new Color(0.25f, 0.2f, 0.25f), root, new Vector3(-0.04f, 0.47f, 0.095f), Vector3.one * 0.025f);
            Part("EyeR", SphereMesh, new Color(0.25f, 0.2f, 0.25f), root, new Vector3(0.04f, 0.47f, 0.095f), Vector3.one * 0.025f);
            Part("CheekL", SphereMesh, new Color(1f, 0.7f, 0.72f), root, new Vector3(-0.065f, 0.445f, 0.08f), Vector3.one * 0.03f);
            Part("CheekR", SphereMesh, new Color(1f, 0.7f, 0.72f), root, new Vector3(0.065f, 0.445f, 0.08f), Vector3.one * 0.03f);
            return root;
        }
    }

    public static class Props2
    {
        static Mesh CubeMesh => MeshFactory.Primitive(PrimitiveType.Cube);
        static Mesh SphereMesh => MeshFactory.Primitive(PrimitiveType.Sphere);
        static Mesh CylinderMesh => MeshFactory.Primitive(PrimitiveType.Cylinder);

        /// <summary>Small item carried in front of the heroine's body.</summary>
        public static GameObject Held(Transform model, HeldItem item)
        {
            if (item == HeldItem.None) return null;
            var root = new GameObject("Held");
            root.transform.SetParent(model, false);
            root.transform.localPosition = new Vector3(0f, 0.3f, 0.17f);
            var t = root.transform;
            switch (item)
            {
                case HeldItem.Flowers:
                    Props.Part("Wrap", MeshFactory.Cone, new Color(1f, 0.96f, 0.88f), t, new Vector3(0, 0.07f, 0), new Vector3(0.11f, 0.16f, 0.11f), Quaternion.Euler(180, 0, 0));
                    Props.Part("Stem", CylinderMesh, new Color(0.45f, 0.7f, 0.45f), t, new Vector3(0, 0.08f, 0), new Vector3(0.03f, 0.04f, 0.03f));
                    var colors = new[] { new Color(1f, 0.45f, 0.55f), new Color(1f, 0.75f, 0.35f), new Color(0.95f, 0.55f, 0.8f), new Color(1f, 0.95f, 0.95f), new Color(1f, 0.45f, 0.55f) };
                    for (int i = 0; i < colors.Length; i++)
                    {
                        var a = i * Mathf.PI * 2f / (colors.Length - 1);
                        var p = i == 0 ? new Vector3(0, 0.16f, 0) : new Vector3(Mathf.Cos(a) * 0.045f, 0.135f, Mathf.Sin(a) * 0.045f);
                        Props.Part("Bloom" + i, SphereMesh, colors[i], t, p, Vector3.one * 0.06f);
                    }
                    break;
                case HeldItem.Cake:
                    Props.Part("Plate", CylinderMesh, Color.white, t, new Vector3(0, 0.0f, 0), new Vector3(0.17f, 0.008f, 0.17f));
                    Props.Part("Sponge", CylinderMesh, new Color(1f, 0.93f, 0.85f), t, new Vector3(0, 0.045f, 0), new Vector3(0.13f, 0.04f, 0.13f));
                    Props.Part("Cream", CylinderMesh, new Color(1f, 0.72f, 0.8f), t, new Vector3(0, 0.09f, 0), new Vector3(0.135f, 0.008f, 0.135f));
                    Props.Part("Berry", SphereMesh, new Color(0.9f, 0.2f, 0.3f), t, new Vector3(0.03f, 0.105f, 0.02f), Vector3.one * 0.03f);
                    Props.Part("Candle", CylinderMesh, new Color(0.7f, 0.85f, 1f), t, new Vector3(-0.02f, 0.13f, -0.01f), new Vector3(0.012f, 0.035f, 0.012f));
                    var flame = Props.Part("Flame", SphereMesh, new Color(1f, 0.85f, 0.35f), t, new Vector3(-0.02f, 0.175f, -0.01f), new Vector3(0.018f, 0.028f, 0.018f));
                    var fb = flame.AddComponent<Bobber>();
                    fb.amplitude = 0.004f;
                    fb.speed = 14f;
                    break;
                case HeldItem.Gift:
                    Props.Part("Box", CubeMesh, new Color(0.6f, 0.82f, 0.95f), t, new Vector3(0, 0.07f, 0), Vector3.one * 0.13f);
                    Props.Part("RibbonA", CubeMesh, new Color(0.95f, 0.4f, 0.55f), t, new Vector3(0, 0.07f, 0), new Vector3(0.14f, 0.14f, 0.03f));
                    Props.Part("RibbonB", CubeMesh, new Color(0.95f, 0.4f, 0.55f), t, new Vector3(0, 0.07f, 0), new Vector3(0.03f, 0.14f, 0.14f));
                    Props.Part("Bow", SphereMesh, new Color(0.95f, 0.4f, 0.55f), t, new Vector3(0, 0.15f, 0), new Vector3(0.07f, 0.035f, 0.035f));
                    break;
            }
            return root;
        }

        /// <summary>The man waiting at the end of the last stage. Pivot at the feet, faces +Z.</summary>
        public static Transform Partner(Transform parent, Vector3 floorPos, Quaternion facing)
        {
            var root = new GameObject("Partner").transform;
            root.SetParent(parent, false);
            root.position = floorPos;
            root.rotation = facing;
            var model = new GameObject("Model").transform;
            model.SetParent(root, false);
            model.localScale = Vector3.one * 1.12f;

            var shirt = new Color(0.45f, 0.62f, 0.85f);
            var pants = new Color(0.32f, 0.33f, 0.42f);
            var skin = new Color(1f, 0.87f, 0.77f);
            var hair = new Color(0.22f, 0.18f, 0.17f);
            Props.Part("LegL", CylinderMesh, pants, model, new Vector3(-0.045f, 0.1f, 0), new Vector3(0.07f, 0.1f, 0.07f));
            Props.Part("LegR", CylinderMesh, pants, model, new Vector3(0.045f, 0.1f, 0), new Vector3(0.07f, 0.1f, 0.07f));
            Props.Part("Body", CylinderMesh, shirt, model, new Vector3(0, 0.3f, 0), new Vector3(0.2f, 0.11f, 0.15f));
            Props.Part("Shoulders", SphereMesh, shirt, model, new Vector3(0, 0.4f, 0), new Vector3(0.22f, 0.08f, 0.16f));
            Props.Part("Head", SphereMesh, skin, model, new Vector3(0, 0.52f, 0), Vector3.one * 0.19f);
            Props.Part("Hair", SphereMesh, hair, model, new Vector3(0, 0.56f, -0.02f), new Vector3(0.2f, 0.13f, 0.2f));
            Props.Part("EyeL", SphereMesh, new Color(0.2f, 0.17f, 0.2f), model, new Vector3(-0.038f, 0.52f, 0.09f), Vector3.one * 0.022f);
            Props.Part("EyeR", SphereMesh, new Color(0.2f, 0.17f, 0.2f), model, new Vector3(0.038f, 0.52f, 0.09f), Vector3.one * 0.022f);
            // A single flower held out
            Props.Part("Stem", CylinderMesh, new Color(0.45f, 0.7f, 0.45f), model, new Vector3(0.08f, 0.33f, 0.12f), new Vector3(0.015f, 0.07f, 0.015f), Quaternion.Euler(25, 0, 0));
            Props.Part("Rose", SphereMesh, new Color(0.92f, 0.25f, 0.38f), model, new Vector3(0.08f, 0.41f, 0.15f), Vector3.one * 0.06f);

            var breathe = model.gameObject.AddComponent<Bobber>();
            breathe.amplitude = 0.008f;
            breathe.speed = 2.4f;
            root.gameObject.AddComponent<PartnerMarker>();
            return root;
        }

        /// <summary>Instantiates a model from Resources, recolours it flat and scales its largest side to <paramref name="size"/>.</summary>
        public static GameObject Model(string path, Transform parent, Vector3 position, float size, Color color)
        {
            var prefab = Resources.Load<GameObject>(path);
            if (prefab == null) return null;
            var go = Object.Instantiate(prefab, parent);
            go.name = System.IO.Path.GetFileName(path);
            go.transform.position = position;
            foreach (var c in go.GetComponentsInChildren<Collider>()) Object.Destroy(c);
            var renderers = go.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return go;
            var mat = MaterialLib.Flat(color);
            var bounds = renderers[0].bounds;
            foreach (var r in renderers)
            {
                var mats = new Material[r.sharedMaterials.Length];
                for (int i = 0; i < mats.Length; i++) mats[i] = mat;
                r.sharedMaterials = mats;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                bounds.Encapsulate(r.bounds);
            }
            float largest = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));
            if (largest > 0.0001f) go.transform.localScale *= size / largest;
            return go;
        }

        public static GameObject FallbackCloud(Transform parent, Vector3 pos)
        {
            var root = new GameObject("Cloud");
            root.transform.SetParent(parent, false);
            root.transform.position = pos;
            Props.Part("A", SphereMesh, Color.white, root.transform, Vector3.zero, new Vector3(1.6f, 0.9f, 1.2f));
            Props.Part("B", SphereMesh, Color.white, root.transform, new Vector3(0.7f, 0.2f, 0.1f), new Vector3(1.1f, 0.8f, 1f));
            Props.Part("C", SphereMesh, Color.white, root.transform, new Vector3(-0.7f, 0.1f, -0.1f), new Vector3(1f, 0.7f, 0.9f));
            return root;
        }

        /// <summary>Lantern post with a glowing globe.</summary>
        public static GameObject Lamp(Transform parent, Vector3 floorPos, Color post, Color glow)
        {
            var root = new GameObject("Lamp");
            root.transform.SetParent(parent, false);
            root.transform.position = floorPos;
            Props.Part("Post", CylinderMesh, post, root.transform, new Vector3(0, 0.35f, 0), new Vector3(0.07f, 0.35f, 0.07f));
            Props.Part("Cap", MeshFactory.Cone, post, root.transform, new Vector3(0, 0.86f, 0), new Vector3(0.26f, 0.12f, 0.26f));
            var globe = Props.Part("Globe", SphereMesh, glow, root.transform, new Vector3(0, 0.77f, 0), Vector3.one * 0.2f);
            var ring = Props.Part("Halo", MeshFactory.Ring, Color.Lerp(glow, Color.white, 0.5f), root.transform, new Vector3(0, 0.77f, 0), new Vector3(0.45f, 1f, 0.45f));
            ring.AddComponent<Spinner>().degreesPerSecond = 60f;
            var bob = globe.AddComponent<Bobber>();
            bob.amplitude = 0.01f;
            bob.speed = 3f;
            return root;
        }

        /// <summary>A flat-ish heart facing the iso camera. Unit size; scale the returned object.</summary>
        public static GameObject Heart(Transform parent, Vector3 pos, Color color)
        {
            var root = new GameObject("Heart");
            root.transform.SetParent(parent, false);
            root.transform.position = pos;
            root.transform.rotation = Quaternion.LookRotation(-(Vector3.one).normalized);
            root.transform.localScale = Vector3.zero;
            var t = root.transform;
            Props.Part("L", SphereMesh, color, t, new Vector3(-0.26f, 0.18f, 0), new Vector3(0.6f, 0.6f, 0.35f));
            Props.Part("R", SphereMesh, color, t, new Vector3(0.26f, 0.18f, 0), new Vector3(0.6f, 0.6f, 0.35f));
            Props.Part("Tip", CubeMesh, color, t, new Vector3(0, -0.12f, 0), new Vector3(0.62f, 0.62f, 0.3f), Quaternion.Euler(0, 0, 45));
            return root;
        }

        public static GameObject Crystal(Transform parent, Vector3 floorPos, string kind, Color fallbackColor)
        {
            var go = Model("Models/Crystal_" + kind, parent, floorPos + Vector3.up * 0.3f, 0.75f, fallbackColor);
            if (go == null)
            {
                go = new GameObject("Crystal");
                go.transform.SetParent(parent, false);
                go.transform.position = floorPos;
                Props.Part("Shard", MeshFactory.Cone, fallbackColor, go.transform, Vector3.zero, new Vector3(0.3f, 0.7f, 0.3f));
            }
            return go;
        }
    }

    /// <summary>Marks the partner figure so the finale can find him.</summary>
    public class PartnerMarker : MonoBehaviour { }

    public class Spinner : MonoBehaviour
    {
        public float degreesPerSecond = 30f;
        void Update() => transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);
    }

    public class Bobber : MonoBehaviour
    {
        public float amplitude = 0.05f;
        public float speed = 2f;
        Vector3 basePos;
        float phase;

        void Start()
        {
            basePos = transform.localPosition;
            phase = Random.value * 10f;
        }

        void Update() => transform.localPosition = basePos + Vector3.up * (Mathf.Sin((Time.time + phase) * speed) * amplitude);
    }

    public class Sway : MonoBehaviour
    {
        public float amplitude = 10f;
        public float speed = 2f;
        Quaternion baseRot;

        void Start() => baseRot = transform.localRotation;
        void Update() => transform.localRotation = baseRot * Quaternion.Euler(0f, Mathf.Sin(Time.time * speed) * amplitude, 0f);
    }

    /// <summary>Expanding, fading ring (click feedback, clear burst).</summary>
    public class Ripple : MonoBehaviour
    {
        float life, age, startScale, endScale;
        Material mat;
        Color color;

        public static void Spawn(Vector3 position, Color color, float startScale = 0.3f, float endScale = 1f, float life = 0.5f)
        {
            var go = new GameObject("Ripple");
            go.transform.position = position + Vector3.up * 0.03f;
            go.AddComponent<MeshFilter>().sharedMesh = MeshFactory.Ring;
            var r = go.AddComponent<MeshRenderer>();
            var rp = go.AddComponent<Ripple>();
            rp.mat = MaterialLib.NewFade(color);
            r.sharedMaterial = rp.mat;
            rp.color = color;
            rp.life = life;
            rp.startScale = startScale;
            rp.endScale = endScale;
            go.transform.localScale = Vector3.one * startScale;
        }

        void Update()
        {
            age += Time.deltaTime;
            float t = Mathf.Clamp01(age / life);
            float e = 1f - (1f - t) * (1f - t);
            transform.localScale = Vector3.one * Mathf.Lerp(startScale, endScale, e);
            var c = color;
            c.a = color.a * (1f - t);
            mat.SetColor("_BaseColor", c);
            if (t >= 1f) Destroy(gameObject);
        }

        void OnDestroy()
        {
            if (mat != null) Destroy(mat);
        }
    }
}
