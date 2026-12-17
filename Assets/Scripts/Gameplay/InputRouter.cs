using UnityEngine;
using UnityEngine.InputSystem;

namespace MyGift
{
    /// <summary>
    /// Single entry point for mouse input. A press first goes to an IDraggable under the cursor
    /// (mechanism handles), otherwise to the WalkNode under the cursor. Also tracks what the mouse
    /// is hovering over, for highlights.
    /// </summary>
    public class InputRouter : MonoBehaviour
    {
        public Camera cam;
        public bool inputEnabled = true;
        /// <summary>Pause menu open: ignore the world entirely.</summary>
        public bool paused;

        public event System.Action<WalkNode, Vector3> NodeClicked;
        /// <summary>A handle drag actually started.</summary>
        public event System.Action DragStarted;

        /// <summary>Walkable node under the cursor (null over handles / empty space / while dragging).</summary>
        public WalkNode HoveredNode { get; private set; }

        IDraggable dragging;
        Vector2 lastPos;

        // A handle that refused the press (e.g. the player was walking). While the button stays down
        // we keep asking, so the drag starts as soon as she stops at the next cell.
        IDraggable pending;
        float pendingUntil;

        IHoverable hovered;

        void Update()
        {
            var mouse = Mouse.current;
            if (mouse == null || cam == null) return;
            var pos = mouse.position.ReadValue();

            if (dragging != null)
            {
                if (mouse.leftButton.isPressed && !paused)
                {
                    dragging.Drag(pos, pos - lastPos);
                    lastPos = pos;
                }
                else
                {
                    dragging.EndDrag(pos);
                    dragging = null;
                }
                return;
            }

            if (paused || !inputEnabled)
            {
                pending = null;
                SetHover(null, null);
                return;
            }

            if (pending != null)
            {
                if (!mouse.leftButton.isPressed || Time.time > pendingUntil) pending = null;
                else if (pending.BeginDrag(pos)) { StartDrag(pending, pos); return; }
            }

            var ray = cam.ScreenPointToRay(pos);
            IDraggable drag = null;
            WalkNode node = null;
            Vector3 hitPoint = default;
            if (Physics.Raycast(ray, out var hit, 1000f))
            {
                drag = hit.collider.GetComponentInParent<IDraggable>();
                if (drag == null)
                {
                    node = hit.collider.GetComponentInParent<WalkNode>();
                    if (node != null && !node.enabled) node = null;
                }
                hitPoint = hit.point;
            }
            SetHover(drag as IHoverable, node);

            if (!mouse.leftButton.wasPressedThisFrame) return;

            if (drag != null)
            {
                if (drag.BeginDrag(pos)) StartDrag(drag, pos);
                else
                {
                    pending = drag;
                    pendingUntil = Time.time + 1.5f;
                }
                return;
            }

            if (node != null) NodeClicked?.Invoke(node, hitPoint);
        }

        void StartDrag(IDraggable drag, Vector2 pos)
        {
            pending = null;
            dragging = drag;
            lastPos = pos;
            HoveredNode = null;
            DragStarted?.Invoke();
        }

        void SetHover(IHoverable h, WalkNode node)
        {
            HoveredNode = node;
            if (ReferenceEquals(h, hovered)) return;
            if (hovered != null && !(hovered is Object o && o == null)) hovered.SetHovered(false);
            hovered = h;
            if (hovered != null) hovered.SetHovered(true);
        }

        /// <summary>Drop any drag in progress (e.g. when the pause menu opens or a level unloads).</summary>
        public void CancelDrag()
        {
            if (dragging != null)
            {
                var m = Mouse.current;
                dragging.EndDrag(m != null ? m.position.ReadValue() : Vector2.zero);
                dragging = null;
            }
            pending = null;
            SetHover(null, null);
        }
    }
}
