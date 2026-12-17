using System.Collections.Generic;
using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Explicit connection for special cases the automatic rules can't express
    /// (e.g. "a bridge appears when switch A is pressed"). Call SetOpen or PathGraph.MarkDirty
    /// whenever the condition may have changed.
    /// </summary>
    public class ManualLink : MonoBehaviour
    {
        static readonly List<ManualLink> all = new List<ManualLink>();
        public static IReadOnlyList<ManualLink> All => all;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => all.Clear();

        public WalkNode a;
        public WalkNode b;
        [SerializeField] bool open = true;

        /// <summary>Optional extra condition, evaluated on each graph rebuild.</summary>
        public System.Func<bool> condition;

        public bool IsOpen => open && (condition == null || condition());

        public void SetOpen(bool value)
        {
            if (open == value) return;
            open = value;
            PathGraph.MarkDirty();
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
    }
}
