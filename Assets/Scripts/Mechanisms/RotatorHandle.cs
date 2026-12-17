using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// A wheel the player drags in a circle to turn a Rotator (can be placed anywhere, even far
    /// from the rotator). The wheel spins along with the rotator.
    /// </summary>
    public class RotatorHandle : MonoBehaviour, IDraggable, IHoverable
    {
        bool hovered;
        float hoverK, nudgeTime;
        int lastNotch;

        public void SetHovered(bool on) => hovered = on;

        public Rotator target;
        public Transform wheel;
        [Tooltip("Optional second rotator that turns together (e.g. -1 = opposite direction).")]
        public Rotator linked;
        public float linkFactor = -1f;

        Camera cam;
        Vector2 centerScreen;
        float lastScreenAngle;
        bool everUsed;
        float idleTime;

        public static RotatorHandle Create(Transform parent, Vector3 floorPos, Rotator target, Color post, Color wheelColor)
        {
            var root = new GameObject("RotatorHandle");
            root.transform.SetParent(parent, false);
            root.transform.position = floorPos;

            var cylinder = MeshFactory.Primitive(PrimitiveType.Cylinder);
            var sphere = MeshFactory.Primitive(PrimitiveType.Sphere);
            Props.Part("Post", cylinder, post, root.transform, new Vector3(0, 0.22f, 0), new Vector3(0.16f, 0.22f, 0.16f));

            var wheel = new GameObject("Wheel").transform;
            wheel.SetParent(root.transform, false);
            wheel.localPosition = new Vector3(0, 0.48f, 0);
            Props.Part("Disk", cylinder, wheelColor, wheel, Vector3.zero, new Vector3(0.5f, 0.04f, 0.5f));
            Props.Part("Hub", sphere, post, wheel, new Vector3(0, 0.04f, 0), new Vector3(0.14f, 0.08f, 0.14f));
            for (int i = 0; i < 4; i++)
            {
                var dir = Quaternion.Euler(0, i * 90f, 0) * Vector3.forward;
                Props.Part("Spoke" + i, cylinder, wheelColor, wheel, dir * 0.3f, new Vector3(0.05f, 0.15f, 0.05f), Quaternion.FromToRotation(Vector3.up, dir));
                Props.Part("Knob" + i, sphere, post, wheel, dir * 0.4f + Vector3.up * 0.04f, Vector3.one * 0.11f);
            }

            var pad = Props.Part("Pad", MeshFactory.Ring, wheelColor, root.transform, new Vector3(0, 0.02f, 0), new Vector3(0.95f, 1f, 0.95f));
            pad.AddComponent<Spinner>().degreesPerSecond = -20f;

            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0, 0.4f, 0);
            col.size = new Vector3(1f, 0.8f, 1f);

            var h = root.AddComponent<RotatorHandle>();
            h.target = target;
            h.wheel = wheel;
            return h;
        }

        public bool BeginDrag(Vector2 screenPosition)
        {
            if (target == null) return false;
            if (!target.CanRotate || (linked != null && !linked.CanRotate))
            {
                HandleFeel.Refuse(ref nudgeTime);
                return false;
            }
            cam = Camera.main;
            if (cam == null) return false;
            lastNotch = Mathf.RoundToInt(target.Angle / target.step);
            centerScreen = cam.WorldToScreenPoint(wheel.position);
            lastScreenAngle = ScreenAngle(screenPosition);
            everUsed = true;
            target.BeginTurn();
            if (linked != null) linked.BeginTurn();
            return true;
        }

        public void Drag(Vector2 screenPosition, Vector2 screenDelta)
        {
            if ((screenPosition - centerScreen).sqrMagnitude < 18f * 18f) return; // too close to centre: unstable
            float a = ScreenAngle(screenPosition);
            float delta = Mathf.DeltaAngle(lastScreenAngle, a);
            lastScreenAngle = a;
            // Counter-clockwise on screen = counter-clockwise seen from the camera side of the axis.
            float sign = -Mathf.Sign(Vector3.Dot(target.axis, Iso.TowardCamera));
            target.TurnBy(delta * sign);
            if (linked != null) linked.TurnBy(delta * sign * linkFactor);
            HandleFeel.Notch(ref lastNotch, Mathf.RoundToInt(target.Angle / target.step));
        }

        public void EndDrag(Vector2 screenPosition)
        {
            target.EndTurn();
            if (linked != null) linked.EndTurn();
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx("RotateSound_1", 0.5f);
        }

        float ScreenAngle(Vector2 p) => Mathf.Atan2(p.y - centerScreen.y, p.x - centerScreen.x) * Mathf.Rad2Deg;

        void Update()
        {
            if (target == null || wheel == null) return;
            float wobble = 0f;
            if (!everUsed)
            {
                // Gentle "try me" nudge until the player first uses it.
                idleTime += Time.deltaTime;
                float cycle = Mathf.Repeat(idleTime, 3f);
                if (cycle < 0.6f) wobble = Mathf.Sin(cycle / 0.6f * Mathf.PI * 2f) * 12f;
            }
            if (nudgeTime > 0f)
            {
                // "Not right now" shake (player is walking or the mechanism is still settling).
                nudgeTime -= Time.deltaTime;
                wobble += Mathf.Sin(nudgeTime * 40f) * 9f * Mathf.Clamp01(nudgeTime / 0.45f);
            }
            transform.localScale = Vector3.one * HandleFeel.HoverScale(ref hoverK, hovered);
            wheel.localRotation = Quaternion.AngleAxis(target.Angle + wobble, Vector3.up);
        }
    }
}
