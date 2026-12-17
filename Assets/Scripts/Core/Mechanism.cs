using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Base for anything that moves level geometry (rotators, sliders, elevators...).
    /// Call BeginMove/EndMove around motion: nodes it carries are disconnected while moving,
    /// and the graph is rebuilt when it settles. Nothing else needs to know about the mechanism.
    /// </summary>
    public abstract class Mechanism : MonoBehaviour
    {
        public bool IsMoving { get; private set; }

        protected void BeginMove()
        {
            if (IsMoving) return;
            IsMoving = true;
            PathGraph.MarkDirty();
        }

        protected void EndMove()
        {
            if (!IsMoving) return;
            IsMoving = false;
            PathGraph.MarkDirty();
        }
    }

    /// <summary>Things the player can drag (handles, sliders). Return false from BeginDrag to refuse.</summary>
    public interface IDraggable
    {
        bool BeginDrag(Vector2 screenPosition);
        void Drag(Vector2 screenPosition, Vector2 screenDelta);
        void EndDrag(Vector2 screenPosition);
    }

    /// <summary>Things that react when the mouse is over them (or while they are being dragged).</summary>
    public interface IHoverable
    {
        void SetHovered(bool hovered);
    }

    /// <summary>Shared feel for handles: hover pop, "not now" nudge, and notch ticks.</summary>
    public static class HandleFeel
    {
        /// <summary>
        /// Called when a handle refuses a drag. If the player is walking, ask her to stop at the next
        /// cell (the InputRouter keeps retrying while the button is held, so the drag then starts).
        /// Returns true if a new nudge should start.
        /// </summary>
        public static bool Refuse(ref float nudgeTime)
        {
            // Still settling from the last drag: no fuss, the router retries in a moment.
            if (Player.Active == null || !Player.Active.IsWalking) return false;
            Player.Active.RequestHalt();
            if (nudgeTime > 0f) return false;
            nudgeTime = 0.45f;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayTick(0.25f);
            return true;
        }

        public static void Notch(ref int last, int now)
        {
            if (now == last) return;
            last = now;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayTick();
        }

        public static float HoverScale(ref float k, bool hovered)
        {
            k = Mathf.MoveTowards(k, hovered ? 1f : 0f, Time.unscaledDeltaTime * 8f);
            float e = k * k * (3f - 2f * k);
            return Mathf.Lerp(1f, 1.12f, e);
        }
    }
}
