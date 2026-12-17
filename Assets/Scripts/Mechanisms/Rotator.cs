using System.Collections;
using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Rotates its children around a world axis through its own position, snapping to steps
    /// (default 90°). Driven by RotatorHandle (or code via TurnTo). Blocks parented to it keep
    /// their WalkNodes; the PathGraph reconnects them after each snap.
    /// </summary>
    public class Rotator : Mechanism
    {
        public Vector3 axis = Vector3.up;
        public float step = 90f;
        public float snapDuration = 0.35f;

        [Tooltip("Clamp the angle to [minAngle, maxAngle] (e.g. drawbridges).")]
        public bool limited;
        public float minAngle;
        public float maxAngle;

        /// <summary>Raised after every snap with the new angle (0..360).</summary>
        public event System.Action<float> Snapped;

        Quaternion baseRotation;
        float angle;
        Coroutine snapRoutine;

        public float Angle => angle;
        public bool IsSnapping => snapRoutine != null;

        /// <summary>Not while the player is mid-step (they could be left between cells).</summary>
        public bool CanRotate => snapRoutine == null && (Player.Active == null || !Player.Active.IsWalking);

        void Awake() => baseRotation = transform.rotation;

        public void BeginTurn() => BeginMove();

        public void TurnBy(float degrees)
        {
            angle += degrees;
            if (limited) angle = Mathf.Clamp(angle, minAngle - 12f, maxAngle + 12f); // slight rubber-band
            Apply();
        }

        public void EndTurn() => SnapTo(ClampTarget(Mathf.Round(angle / step) * step));

        /// <summary>Animate to an absolute angle (used by plates and scripted events).</summary>
        public void TurnTo(float target)
        {
            if (snapRoutine != null) return;
            BeginMove();
            SnapTo(ClampTarget(target));
        }

        /// <summary>Set the angle without animation (level setup).</summary>
        public void SetAngleImmediate(float value)
        {
            angle = value;
            Apply();
            PathGraph.MarkDirty();
        }

        float ClampTarget(float target) => limited ? Mathf.Clamp(target, minAngle, maxAngle) : target;

        void SnapTo(float target)
        {
            if (snapRoutine != null) StopCoroutine(snapRoutine);
            snapRoutine = StartCoroutine(SnapRoutine(target));
        }

        IEnumerator SnapRoutine(float target)
        {
            float from = angle;
            float duration = snapDuration * Mathf.Clamp01(Mathf.Abs(target - from) / step + 0.3f);
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                float k = t / duration;
                k = 1f - (1f - k) * (1f - k) * (1f - k); // ease-out
                angle = Mathf.Lerp(from, target, k);
                Apply();
                yield return null;
            }
            if (limited) angle = target;
            else
            {
                angle = Mathf.Repeat(target, 360f);
                if (angle > 359.5f) angle = 0f;
            }
            Apply();
            snapRoutine = null;
            EndMove();
            Snapped?.Invoke(angle);
        }

        void Apply() => transform.rotation = Quaternion.AngleAxis(angle, axis) * baseRotation;
    }
}
