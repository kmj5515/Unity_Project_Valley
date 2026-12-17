using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Grip the player drags along the slide direction (as it appears on screen).
    /// Arrows show which ways the slider can still move.
    /// </summary>
    public class SliderHandle : MonoBehaviour, IDraggable, IHoverable
    {
        bool hovered;
        float hoverK, nudgeTime;
        int lastNotch;

        public void SetHovered(bool on) => hovered = on;

        public Slider target;

        Transform arrowPlus, arrowMinus, knob;
        Vector2 axisScreen;
        bool everUsed;
        float idleTime;

        public static SliderHandle Create(Transform parent, Vector3 floorPos, Slider target, Color post, Color grip)
        {
            var root = new GameObject("SliderHandle");
            root.transform.SetParent(parent, false);
            root.transform.position = floorPos;

            var cylinder = MeshFactory.Primitive(PrimitiveType.Cylinder);
            var sphere = MeshFactory.Primitive(PrimitiveType.Sphere);
            Props.Part("Base", cylinder, post, root.transform, new Vector3(0, 0.04f, 0), new Vector3(0.42f, 0.04f, 0.42f));
            Props.Part("Post", cylinder, post, root.transform, new Vector3(0, 0.25f, 0), new Vector3(0.12f, 0.22f, 0.12f));

            var h = root.AddComponent<SliderHandle>();
            h.target = target;
            h.knob = Props.Part("Knob", sphere, grip, root.transform, new Vector3(0, 0.52f, 0), Vector3.one * 0.26f).transform;

            var axis = target.axis.normalized;
            Vector3 plusPos, minusPos;
            if (Mathf.Abs(axis.y) > 0.9f)
            {
                // Vertical (elevator): arrows above the knob and in front of the post.
                var front = new Vector3(0.3f, 0f, 0.3f);
                plusPos = axis.y > 0 ? new Vector3(0, 0.82f, 0) : front + Vector3.up * 0.25f;
                minusPos = axis.y > 0 ? front + Vector3.up * 0.25f : new Vector3(0, 0.82f, 0);
            }
            else
            {
                plusPos = axis * 0.3f + Vector3.up * 0.3f;
                minusPos = -axis * 0.3f + Vector3.up * 0.3f;
            }
            var arrowScale = new Vector3(0.18f, 0.2f, 0.18f);
            h.arrowPlus = Props.Part("ArrowPlus", MeshFactory.Cone, grip, root.transform, plusPos, arrowScale, Quaternion.FromToRotation(Vector3.up, axis)).transform;
            h.arrowMinus = Props.Part("ArrowMinus", MeshFactory.Cone, grip, root.transform, minusPos, arrowScale, Quaternion.FromToRotation(Vector3.up, -axis)).transform;

            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0, 0.4f, 0);
            col.size = new Vector3(1f, 0.8f, 1f);
            return h;
        }

        public bool BeginDrag(Vector2 screenPosition)
        {
            if (target == null) return false;
            if (!target.CanMove)
            {
                HandleFeel.Refuse(ref nudgeTime);
                return false;
            }
            lastNotch = target.Position;
            var cam = Camera.main;
            if (cam == null) return false;
            Vector2 p0 = cam.WorldToScreenPoint(transform.position);
            Vector2 p1 = cam.WorldToScreenPoint(transform.position + target.axis);
            axisScreen = p1 - p0; // screen pixels per world unit along the axis
            if (axisScreen.sqrMagnitude < 1f) return false;
            everUsed = true;
            target.BeginSlide();
            return true;
        }

        public void Drag(Vector2 screenPosition, Vector2 screenDelta)
        {
            target.SlideBy(Vector2.Dot(screenDelta, axisScreen) / axisScreen.sqrMagnitude);
            HandleFeel.Notch(ref lastNotch, Mathf.Clamp(target.Position, target.min, target.max));
        }

        public void EndDrag(Vector2 screenPosition)
        {
            target.EndSlide();
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx("RotateSound_2", 0.45f);
        }

        void Update()
        {
            if (target == null) return;
            arrowPlus.gameObject.SetActive(target.Offset < target.max - 0.01f);
            arrowMinus.gameObject.SetActive(target.Offset > target.min + 0.01f);

            float pulse = 1f;
            if (!everUsed)
            {
                idleTime += Time.deltaTime;
                pulse = 1f + Mathf.Max(0f, Mathf.Sin(idleTime * 4f)) * 0.12f;
            }
            if (nudgeTime > 0f)
            {
                nudgeTime -= Time.deltaTime;
                float s = Mathf.Sin(nudgeTime * 40f) * 0.06f * Mathf.Clamp01(nudgeTime / 0.45f);
                knob.localPosition = new Vector3(s, 0.52f, -s);
            }
            else knob.localPosition = new Vector3(0, 0.52f, 0);
            knob.localScale = Vector3.one * 0.26f * pulse;
            transform.localScale = Vector3.one * HandleFeel.HoverScale(ref hoverK, hovered);
        }
    }
}
