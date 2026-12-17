using System.Collections.Generic;
using UnityEngine;

namespace MyGift
{
    /// <summary>An edge of a walkable surface. Two nodes connect where their ports meet face to face.</summary>
    [System.Serializable]
    public struct WalkPort
    {
        public Vector3 localPosition;
        public Vector3 localDirection;

        public WalkPort(Vector3 localPosition, Vector3 localDirection)
        {
            this.localPosition = localPosition;
            this.localDirection = localDirection;
        }
    }

    /// <summary>
    /// A place the player can stand on. Ports describe its edges (feet height, outward direction).
    /// The PathGraph links nodes automatically, so level data never has to list neighbours.
    /// </summary>
    [DisallowMultipleComponent]
    public class WalkNode : MonoBehaviour
    {
        static readonly List<WalkNode> all = new List<WalkNode>();
        public static IReadOnlyList<WalkNode> All => all;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => all.Clear();

        public Vector3 localWalkPoint = new Vector3(0f, 0.5f, 0f);
        public List<WalkPort> ports = new List<WalkPort>();
        [Tooltip("Can this node connect through perspective illusions?")]
        public bool allowIllusion = true;
        public bool isGoal;

        public Vector3 WalkPoint => transform.TransformPoint(localWalkPoint);
        public Vector3 PortPosition(int i) => transform.TransformPoint(ports[i].localPosition);
        public Vector3 PortDirection(int i) => transform.TransformDirection(ports[i].localDirection).normalized;

        /// <summary>Only surfaces facing up are walkable (rotated-away platforms disconnect).</summary>
        public bool IsUpright => Vector3.Dot(transform.up, Vector3.up) > 0.99f;

        /// <summary>True while any mechanism carrying this node is moving.</summary>
        public bool IsBusy
        {
            get
            {
                var mechanisms = GetComponentsInParent<Mechanism>();
                for (int i = 0; i < mechanisms.Length; i++)
                    if (mechanisms[i].IsMoving) return true;
                return false;
            }
        }

        void OnEnable()
        {
            all.Add(this);
            PathGraph.MarkDirty();
        }

        void OnDisable()
        {
            all.Remove(this);
            PathGraph.MarkDirty();
        }

        /// <summary>Top face of a unit block centred on the object.</summary>
        public static WalkNode AddFlatTop(GameObject go)
        {
            var n = go.AddComponent<WalkNode>();
            const float h = 0.5f;
            n.localWalkPoint = new Vector3(0f, h, 0f);
            n.ports.Clear();
            n.ports.Add(new WalkPort(new Vector3(h, h, 0f), Vector3.right));
            n.ports.Add(new WalkPort(new Vector3(-h, h, 0f), Vector3.left));
            n.ports.Add(new WalkPort(new Vector3(0f, h, h), Vector3.forward));
            n.ports.Add(new WalkPort(new Vector3(0f, h, -h), Vector3.back));
            return n;
        }

        /// <summary>Stairs filling one cell, rising toward local +Z (bottom edge low, top edge high).</summary>
        public static WalkNode AddStairs(GameObject go)
        {
            var n = go.AddComponent<WalkNode>();
            n.localWalkPoint = Vector3.zero;
            n.ports.Clear();
            n.ports.Add(new WalkPort(new Vector3(0f, -0.5f, -0.5f), Vector3.back));
            n.ports.Add(new WalkPort(new Vector3(0f, 0.5f, 0.5f), Vector3.forward));
            return n;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = enabled ? (isGoal ? Color.magenta : Color.white) : Color.gray;
            Gizmos.DrawCube(WalkPoint, Vector3.one * 0.08f);
        }
    }
}
