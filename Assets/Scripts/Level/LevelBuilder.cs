using System.Collections.Generic;
using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Builds a stage from grid cells. Cell (x,y,z) is a unit block centred on (x,y,z).
    /// Blocks and stairs get WalkNodes automatically; anything placed on top of a cell
    /// makes the cell below non-walkable (resolved in Finish).
    /// </summary>
    public class LevelBuilder
    {
        public readonly Transform Root;
        public readonly Palette Pal;
        readonly LevelDefinition def;

        readonly HashSet<Vector3Int> occupied = new HashSet<Vector3Int>();
        readonly Dictionary<Vector3Int, WalkNode> nodes = new Dictionary<Vector3Int, WalkNode>();

        public WalkNode StartNode { get; private set; }
        public WalkNode GoalNode { get; private set; }

        public LevelBuilder(Transform root, LevelDefinition def)
        {
            Root = root;
            this.def = def;
            Pal = def.Palette;
        }

        public WalkNode NodeAt(Vector3Int cell) => nodes.TryGetValue(cell, out var n) ? n : null;

        // ------------------------------------------------------------ geometry

        public GameObject Block(Vector3Int cell, Color color, Transform parent = null)
        {
            var go = new GameObject($"Block {cell}");
            go.transform.SetParent(parent != null ? parent : Root, false);
            go.transform.position = cell;
            go.AddComponent<MeshFilter>().sharedMesh = MeshFactory.Primitive(PrimitiveType.Cube);
            SetupRenderer(go.AddComponent<MeshRenderer>(), color);
            go.AddComponent<BoxCollider>();
            Register(cell, WalkNode.AddFlatTop(go));
            return go;
        }

        /// <summary>Fills the inclusive box between two corners with blocks.</summary>
        public void Fill(Vector3Int a, Vector3Int b, Color color, Transform parent = null)
        {
            var min = Vector3Int.Min(a, b);
            var max = Vector3Int.Max(a, b);
            for (int x = min.x; x <= max.x; x++)
                for (int y = min.y; y <= max.y; y++)
                    for (int z = min.z; z <= max.z; z++)
                        Block(new Vector3Int(x, y, z), color, parent);
        }

        /// <summary>
        /// Stairs in one cell rising toward <paramref name="rise"/>. Bottom connects to the block at
        /// cell - rise - up, top connects to the block at cell + rise.
        /// Tip: stairs rising away from the camera (West/South) show their steps best.
        /// </summary>
        public GameObject Stairs(Vector3Int cell, Dir rise, Color color, Transform parent = null)
        {
            var go = new GameObject($"Stairs {cell}");
            go.transform.SetParent(parent != null ? parent : Root, false);
            go.transform.SetPositionAndRotation(cell, rise.ToRotation());
            go.AddComponent<MeshFilter>().sharedMesh = MeshFactory.Stairs;
            SetupRenderer(go.AddComponent<MeshRenderer>(), color);
            go.AddComponent<BoxCollider>();
            Register(cell, WalkNode.AddStairs(go));
            return go;
        }

        void Register(Vector3Int cell, WalkNode node)
        {
            node.allowIllusion = def.AllowIllusion;
            if (nodes.ContainsKey(cell)) Debug.LogWarning($"[LevelBuilder] Cell {cell} used twice");
            occupied.Add(cell);
            nodes[cell] = node;
        }

        static void SetupRenderer(MeshRenderer r, Color color)
        {
            r.sharedMaterial = MaterialLib.Flat(color);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
        }

        // ------------------------------------------------------------ props (occupy their cell)

        public GameObject Tree(Vector3Int cell)
        {
            occupied.Add(cell);
            return Props.Tree(ParentFor(cell), FloorOf(cell), Pal.Leaf, Pal.Trunk);
        }

        public GameObject Flag(Vector3Int cell, Color? cloth = null)
        {
            occupied.Add(cell);
            return Props.Flag(ParentFor(cell), FloorOf(cell), Pal.Trunk, cloth ?? Pal.Accent);
        }

        public GameObject Lamp(Vector3Int cell, Color? glow = null)
        {
            occupied.Add(cell);
            return Props2.Lamp(ParentFor(cell), FloorOf(cell), Pal.Trunk, glow ?? new Color(1f, 0.92f, 0.6f));
        }

        /// <summary>Crystal cluster; kind = Blue, Pink, Purple or Green.</summary>
        public GameObject Crystal(Vector3Int cell, string kind = "Blue")
        {
            occupied.Add(cell);
            Color c = kind == "Pink" ? new Color(1f, 0.7f, 0.85f) : kind == "Purple" ? new Color(0.75f, 0.65f, 1f) : kind == "Green" ? new Color(0.6f, 0.95f, 0.8f) : new Color(0.65f, 0.88f, 1f);
            return Props2.Crystal(ParentFor(cell), FloorOf(cell), kind, c);
        }

        /// <summary>The man waiting in <paramref name="cell"/>, facing <paramref name="lookAt"/>.</summary>
        public GameObject Partner(Vector3Int cell, Vector3Int lookAt)
        {
            occupied.Add(cell);
            var dir = (Vector3)(lookAt - cell);
            dir.y = 0f;
            var rot = dir.sqrMagnitude > 0f ? Quaternion.LookRotation(dir.normalized) : Quaternion.identity;
            return Props2.Partner(ParentFor(cell), FloorOf(cell), rot).gameObject;
        }

        static Vector3 FloorOf(Vector3Int cell) => (Vector3)cell - Vector3.up * 0.5f;

        /// <summary>Props ride along with the block they stand on (important once blocks can move).</summary>
        Transform ParentFor(Vector3Int cell)
        {
            var below = NodeAt(cell + Vector3Int.down);
            return below != null ? below.transform : Root;
        }

        // ------------------------------------------------------------ mechanisms

        /// <summary>
        /// Creates a rotator pivoting through <paramref name="pivot"/>. Build its blocks with
        /// parent: rotator.transform, then add a Handle somewhere to drive it.
        /// </summary>
        public Rotator Rotator(Vector3Int pivot, Vector3 axis, float startAngle = 0f, float? minAngle = null, float? maxAngle = null)
        {
            var go = new GameObject($"Rotator {pivot}");
            go.transform.SetParent(Root, false);
            go.transform.position = pivot;
            var r = go.AddComponent<Rotator>();
            r.axis = axis;
            if (minAngle.HasValue && maxAngle.HasValue)
            {
                r.limited = true;
                r.minAngle = minAngle.Value;
                r.maxAngle = maxAngle.Value;
            }
            // Blocks are placed at their angle-0 cells; the start angle is applied in Finish.
            if (startAngle != 0f) finishers.Add(() => r.SetAngleImmediate(startAngle));
            return r;
        }

        /// <summary>A wheel standing in <paramref name="cell"/> that turns <paramref name="rotator"/>.</summary>
        /// <summary>
        /// A wheel standing in <paramref name="cell"/> that turns <paramref name="rotator"/>.
        /// If <paramref name="linked"/> is given, it turns too, by <paramref name="linkFactor"/> × the same angle.
        /// </summary>
        public RotatorHandle Handle(Vector3Int cell, Rotator rotator, Rotator linked = null, float linkFactor = -1f)
        {
            occupied.Add(cell);
            var h = RotatorHandle.Create(ParentFor(cell), FloorOf(cell), rotator, Pal.Trunk, Pal.Accent);
            h.linked = linked;
            h.linkFactor = linkFactor;
            return h;
        }

        /// <summary>
        /// Creates a slider whose origin is <paramref name="origin"/>, moving along
        /// <paramref name="axis"/> by whole cells in [min, max]. Build its blocks with parent: slider.transform.
        /// </summary>
        public Slider Slider(Vector3Int origin, Vector3Int axis, int min, int max, int start = 0)
        {
            var go = new GameObject($"Slider {origin}");
            go.transform.SetParent(Root, false);
            go.transform.position = origin;
            var s = go.AddComponent<Slider>();
            s.axis = axis;
            s.min = min;
            s.max = max;
            // Blocks are placed at their offset-0 cells; the start offset is applied in Finish.
            if (start != 0) finishers.Add(() => s.SetOffsetImmediate(start));
            return s;
        }

        /// <summary>Pressure plate on the block at <paramref name="cell"/>; runs <paramref name="onPressed"/> once.</summary>
        public PressurePlate Plate(Vector3Int cell, System.Action onPressed, bool once = true)
        {
            var node = NodeAt(cell);
            if (node == null)
            {
                Debug.LogError($"[LevelBuilder] Plate: no block at {cell}");
                return null;
            }
            var plate = PressurePlate.Add(node, once ? Pal.Accent : Pal.Moving, onPressed);
            plate.once = once;
            return plate;
        }

        /// <summary>Lets these cells connect through perspective illusions (off by default everywhere).</summary>
        public void MarkIllusion(params Vector3Int[] cells)
        {
            foreach (var c in cells)
            {
                var n = NodeAt(c);
                if (n != null) n.allowIllusion = true;
                else Debug.LogError($"[LevelBuilder] MarkIllusion: no node at {c}");
            }
        }

        /// <summary>Decorative bar between two world points (guides, posts).</summary>
        public void Beam(Vector3 a, Vector3 b, float thickness = 0.12f, Color? color = null)
        {
            var dir = b - a;
            Props.Part("Beam", MeshFactory.Primitive(PrimitiveType.Cube), color ?? Pal.Column, Root,
                (a + b) * 0.5f, new Vector3(thickness, thickness, dir.magnitude),
                Quaternion.LookRotation(dir, Mathf.Abs(dir.normalized.y) > 0.9f ? Vector3.forward : Vector3.up));
        }

        /// <summary>A grip standing in <paramref name="cell"/> (usually on the slider itself) that drags <paramref name="slider"/>.</summary>
        public SliderHandle SlideHandle(Vector3Int cell, Slider slider)
        {
            occupied.Add(cell);
            return SliderHandle.Create(ParentFor(cell), FloorOf(cell), slider, Pal.Trunk, Pal.Accent);
        }

        /// <summary>Decorative track under the cells from <paramref name="from"/> to <paramref name="to"/>.</summary>
        public void Rail(Vector3Int from, Vector3Int to)
        {
            var a = (Vector3)from - Vector3.up * 0.62f;
            var b = (Vector3)to - Vector3.up * 0.62f;
            var dir = b - a;
            Props.Part("Rail", MeshFactory.Primitive(PrimitiveType.Cube), Pal.Column, Root,
                (a + b) * 0.5f, new Vector3(0.14f, 0.08f, dir.magnitude + 0.7f),
                dir.sqrMagnitude > 0f ? Quaternion.LookRotation(dir) : Quaternion.identity);
        }

        // ------------------------------------------------------------ gameplay markers

        public void PlayerStart(Vector3Int cell)
        {
            StartNode = NodeAt(cell);
            if (StartNode == null) Debug.LogError($"[LevelBuilder] PlayerStart: no block at {cell}");
        }

        public void Goal(Vector3Int cell, bool withGift = true)
        {
            GoalNode = NodeAt(cell);
            if (GoalNode == null)
            {
                Debug.LogError($"[LevelBuilder] Goal: no block at {cell}");
                return;
            }
            GoalNode.isGoal = true;
            if (withGift) Props.Gift(GoalNode.transform, GoalNode.WalkPoint, Pal.GiftBox, Pal.GiftRibbon);
            else
            {
                var pad = Props.Part("GoalPad", MeshFactory.Ring, Pal.GiftRibbon, GoalNode.transform, GoalNode.localWalkPoint + Vector3.up * 0.02f, new Vector3(0.9f, 1f, 0.9f));
                pad.AddComponent<Spinner>().degreesPerSecond = 25f;
            }
        }

        // ------------------------------------------------------------ finish

        readonly List<System.Action> finishers = new List<System.Action>();

        public void Finish()
        {
            foreach (var f in finishers) f();
            finishers.Clear();

            foreach (var pair in nodes)
                if (occupied.Contains(pair.Key + Vector3Int.up))
                    pair.Value.enabled = false;

            if (StartNode != null && !StartNode.enabled) Debug.LogError("[LevelBuilder] Start cell is covered");
            if (GoalNode != null && !GoalNode.enabled) Debug.LogError("[LevelBuilder] Goal cell is covered");
        }

        public Bounds ComputeBounds()
        {
            var renderers = Root.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return new Bounds(Root.position, Vector3.one);
            var b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
            return b;
        }
    }
}
