using System.Collections;
using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Walks across the PathGraph one link at a time, re-planning after every step so it reacts
    /// to mechanisms and new click targets. Rides on whatever node it stands on (parented).
    /// </summary>
    public class Player : MonoBehaviour
    {
        public static Player Active { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Active = null;

        public float walkSpeed = 2.4f;

        public WalkNode Current { get; private set; }
        public bool IsWalking => routine != null;

        /// <summary>Raised after every completed step.</summary>
        public event System.Action<WalkNode> ArrivedAtNode;

        Transform model;
        Coroutine routine;
        WalkNode target;
        Quaternion facing = Quaternion.LookRotation(new Vector3(1f, 0f, 1f));
        float bobPhase;

        public static Player Create(Transform parent)
        {
            var go = new GameObject("Player");
            go.transform.SetParent(parent, false);
            var p = go.AddComponent<Player>();
            Active = p;
            p.model = Props.Character(go.transform,
                dress: new Color(0.98f, 0.62f, 0.68f),
                skin: new Color(1f, 0.89f, 0.8f),
                hair: new Color(0.42f, 0.29f, 0.24f),
                bow: new Color(0.93f, 0.33f, 0.45f));
            p.model.rotation = p.facing;
            return p;
        }

        GameObject held;

        /// <summary>Flowers / cake / gift carried in front of her (None to clear).</summary>
        public void SetHeldItem(HeldItem item)
        {
            if (held != null) Destroy(held);
            held = Props2.Held(model, item);
        }

        /// <summary>Turn to face a world position (used by the finale).</summary>
        public void FaceTowards(Vector3 worldPos)
        {
            var d = worldPos - transform.position;
            d.y = 0f;
            if (d.sqrMagnitude > 1e-4f) facing = Quaternion.LookRotation(d.normalized, Vector3.up);
        }

        public void PlaceAt(WalkNode node)
        {
            StopWalking();
            Current = node;
            transform.SetParent(node.transform, true);
            transform.position = node.WalkPoint;
            facing = Quaternion.LookRotation(new Vector3(1f, 0f, 1f));
        }

        public void StopWalking()
        {
            if (routine != null) StopCoroutine(routine);
            routine = null;
            target = null;
            haltRequested = false;
        }

        bool haltRequested;

        /// <summary>Stop at the next cell instead of walking on (so a mechanism can be used).</summary>
        public void RequestHalt()
        {
            if (IsWalking) haltRequested = true;
        }

        /// <summary>Returns false if the node is unreachable right now.</summary>
        public bool WalkTo(WalkNode node)
        {
            var graph = PathGraph.Instance;
            if (node == null || Current == null || graph == null) return false;
            if (graph.FindPath(Current, node) == null) return false;
            target = node;
            haltRequested = false;
            if (routine == null) routine = StartCoroutine(WalkRoutine());
            return true;
        }

        IEnumerator WalkRoutine()
        {
            while (target != null && Current != target)
            {
                var path = PathGraph.Instance != null ? PathGraph.Instance.FindPath(Current, target) : null;
                if (path == null || path.Count == 0) break;

                yield return StepRoutine(path[0]);
                ArrivedAtNode?.Invoke(Current);
                if (Current.isGoal || haltRequested) break;
            }
            target = null;
            routine = null;
            haltRequested = false;
        }

        IEnumerator StepRoutine(Link link)
        {
            transform.SetParent(null, true);
            yield return MoveTo(() => link.FromPoint);
            if (link.IsIllusion)
                transform.position = link.ToPoint; // same screen position, different depth: invisible jump
            yield return MoveTo(() => link.To.WalkPoint);
            Current = link.To;
            transform.SetParent(Current.transform, true);
        }

        IEnumerator MoveTo(System.Func<Vector3> destination)
        {
            while (true)
            {
                var d = destination();
                var delta = d - transform.position;
                var flat = new Vector3(delta.x, 0f, delta.z);
                if (flat.sqrMagnitude > 1e-5f) facing = Quaternion.LookRotation(flat.normalized, Vector3.up);

                float step = walkSpeed * Time.deltaTime;
                if (delta.magnitude <= step)
                {
                    transform.position = d;
                    yield break;
                }
                transform.position += delta.normalized * step;
                yield return null;
            }
        }

        void Update()
        {
            if (model == null) return;
            model.rotation = Quaternion.Slerp(model.rotation, facing, 1f - Mathf.Exp(-14f * Time.deltaTime));

            if (IsWalking) bobPhase += Time.deltaTime * 13f;
            else bobPhase = 0f;
            float bob = Mathf.Abs(Mathf.Sin(bobPhase)) * 0.035f;
            float breathe = 1f + Mathf.Sin(Time.time * 2.2f) * 0.015f;
            model.localPosition = Vector3.up * bob;
            model.localScale = new Vector3(1f, breathe, 1f);
        }
    }
}
