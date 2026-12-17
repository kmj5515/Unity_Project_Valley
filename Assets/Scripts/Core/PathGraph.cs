using System.Collections.Generic;
using UnityEngine;

namespace MyGift
{
    public sealed class Link
    {
        public WalkNode From;
        public WalkNode To;
        public int FromPort = -1;
        public int ToPort = -1;
        /// <summary>Connected only on screen (3D positions differ). The walker teleports across the seam.</summary>
        public bool IsIllusion;

        public Vector3 FromPoint => FromPort >= 0 ? From.PortPosition(FromPort) : From.WalkPoint;
        public Vector3 ToPoint => ToPort >= 0 ? To.PortPosition(ToPort) : To.WalkPoint;
    }

    /// <summary>
    /// Walkability graph, rebuilt automatically whenever nodes appear/disappear or a mechanism
    /// starts/stops. Three layers:
    ///  1. real adjacency   – ports at the same 3D spot facing each other
    ///  2. illusion links    – ports at the same SCREEN spot facing each other (iso projection)
    ///  3. manual links      – ManualLink components for special cases
    /// </summary>
    public class PathGraph : MonoBehaviour
    {
        public static PathGraph Instance { get; private set; }

        static bool dirty = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            dirty = true;
            Instance = null;
        }

        public bool logRebuilds = false;

        readonly Dictionary<WalkNode, List<Link>> adjacency = new Dictionary<WalkNode, List<Link>>();

        public int Version { get; private set; }
        public event System.Action Rebuilt;

        /// <summary>
        /// Raised when the graph settles (no mechanism moving) with links that did not exist the last
        /// time it was settled, i.e. the player just connected a path. One entry per pair.
        /// </summary>
        public event System.Action<List<Link>> LinksFormed;

        readonly HashSet<(WalkNode, WalkNode)> settledPairs = new HashSet<(WalkNode, WalkNode)>();
        bool hasSettled;

        /// <summary>Forget the settled state (call when a level loads so its links don't count as new).</summary>
        public void ResetSettled()
        {
            settledPairs.Clear();
            hasSettled = false;
        }

        public static void MarkDirty() => dirty = true;

        void Awake()
        {
            Instance = this;
            dirty = true;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void LateUpdate()
        {
            if (dirty) Rebuild();
        }

        struct PortRef
        {
            public WalkNode node;
            public int index;
            public Vector3 position;
            public Vector3 direction;
        }

        public void Rebuild()
        {
            dirty = false;
            adjacency.Clear();

            // Bucket every port by its screen key so only candidates on the same screen spot are compared.
            var buckets = new Dictionary<Vector2Int, List<PortRef>>();
            bool anyBusy = false;
            var nodes = WalkNode.All;
            for (int n = 0; n < nodes.Count; n++)
            {
                var node = nodes[n];
                adjacency[node] = new List<Link>();
                if (node.IsBusy) { anyBusy = true; continue; }
                if (!node.IsUpright) continue;

                for (int i = 0; i < node.ports.Count; i++)
                {
                    var dir = node.PortDirection(i);
                    if (Mathf.Abs(dir.y) > 0.05f) continue;
                    var pos = node.PortPosition(i);
                    var k = Iso.ScreenKey(pos);
                    var key = new Vector2Int(Mathf.RoundToInt(k.x * 4f), Mathf.RoundToInt(k.y * 4f));
                    if (!buckets.TryGetValue(key, out var list))
                        buckets[key] = list = new List<PortRef>();
                    list.Add(new PortRef { node = node, index = i, position = pos, direction = dir });
                }
            }

            int linkCount = 0, illusionCount = 0;
            foreach (var list in buckets.Values)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    for (int j = i + 1; j < list.Count; j++)
                    {
                        var a = list[i];
                        var b = list[j];
                        if (a.node == b.node) continue;
                        if (Vector3.Dot(a.direction, b.direction) > -0.95f) continue; // must face each other
                        if (!Iso.SameOnScreen(a.position, b.position)) continue;

                        bool real = (a.position - b.position).sqrMagnitude < 0.0025f;
                        if (!real && !(a.node.allowIllusion && b.node.allowIllusion)) continue;
                        if (FindLink(a.node, b.node) != null) continue;

                        AddPair(a.node, a.index, b.node, b.index, !real);
                        linkCount++;
                        if (!real) illusionCount++;
                    }
                }
            }

            var manual = ManualLink.All;
            for (int i = 0; i < manual.Count; i++)
            {
                var m = manual[i];
                if (m.a == null || m.b == null || !m.IsOpen) continue;
                if (!adjacency.ContainsKey(m.a) || !adjacency.ContainsKey(m.b)) continue;
                if (m.a.IsBusy || m.b.IsBusy) continue;
                if (FindLink(m.a, m.b) != null) continue;
                AddPair(m.a, -1, m.b, -1, false);
                linkCount++;
            }

            Version++;
            if (!anyBusy) DetectFormedLinks();
            if (logRebuilds)
                Debug.Log($"[PathGraph] rebuilt: nodes={adjacency.Count} links={linkCount} (illusion={illusionCount})");
            Rebuilt?.Invoke();
        }

        void DetectFormedLinks()
        {
            List<Link> formed = null;
            if (hasSettled)
            {
                foreach (var pair in adjacency)
                {
                    foreach (var l in pair.Value)
                    {
                        if (settledPairs.Contains((l.From, l.To))) continue;
                        // Each pair is stored in both directions; report it once.
                        bool dup = false;
                        if (formed != null)
                            for (int k = 0; k < formed.Count && !dup; k++)
                                dup = formed[k].From == l.To && formed[k].To == l.From;
                        if (dup) continue;
                        if (formed == null) formed = new List<Link>();
                        formed.Add(l);
                    }
                }
            }

            settledPairs.Clear();
            foreach (var pair in adjacency)
                foreach (var l in pair.Value)
                    settledPairs.Add((l.From, l.To));
            hasSettled = true;

            if (formed != null) LinksFormed?.Invoke(formed);
        }

        void AddPair(WalkNode a, int portA, WalkNode b, int portB, bool illusion)
        {
            adjacency[a].Add(new Link { From = a, To = b, FromPort = portA, ToPort = portB, IsIllusion = illusion });
            adjacency[b].Add(new Link { From = b, To = a, FromPort = portB, ToPort = portA, IsIllusion = illusion });
        }

        public Link FindLink(WalkNode from, WalkNode to)
        {
            if (from == null || !adjacency.TryGetValue(from, out var links)) return null;
            for (int i = 0; i < links.Count; i++)
                if (links[i].To == to) return links[i];
            return null;
        }

        public IReadOnlyList<Link> LinksFrom(WalkNode node)
        {
            if (node != null && adjacency.TryGetValue(node, out var links)) return links;
            return System.Array.Empty<Link>();
        }

        /// <summary>BFS shortest path. Returns null when unreachable, empty list when already there.</summary>
        public List<Link> FindPath(WalkNode start, WalkNode goal)
        {
            if (dirty) Rebuild();
            if (start == null || goal == null) return null;
            if (start == goal) return new List<Link>();
            if (!adjacency.ContainsKey(start) || !adjacency.ContainsKey(goal)) return null;

            var cameFrom = new Dictionary<WalkNode, Link> { [start] = null };
            var queue = new Queue<WalkNode>();
            queue.Enqueue(start);
            while (queue.Count > 0)
            {
                var n = queue.Dequeue();
                if (n == goal) break;
                var links = adjacency[n];
                for (int i = 0; i < links.Count; i++)
                {
                    var l = links[i];
                    if (cameFrom.ContainsKey(l.To)) continue;
                    cameFrom[l.To] = l;
                    queue.Enqueue(l.To);
                }
            }

            if (!cameFrom.ContainsKey(goal)) return null;
            var path = new List<Link>();
            var cur = goal;
            while (cur != start)
            {
                var l = cameFrom[cur];
                path.Add(l);
                cur = l.From;
            }
            path.Reverse();
            return path;
        }

        void OnDrawGizmos()
        {
            foreach (var pair in adjacency)
            {
                if (pair.Key == null) continue;
                foreach (var l in pair.Value)
                {
                    if (l.To == null) continue;
                    Gizmos.color = l.IsIllusion ? Color.magenta : Color.green;
                    Gizmos.DrawLine(l.From.WalkPoint, l.FromPoint);
                    Gizmos.DrawLine(l.FromPoint, l.To.WalkPoint);
                }
            }
        }
    }
}
