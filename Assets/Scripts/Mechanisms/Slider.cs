using System.Collections;
using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Moves its children along a world axis between integer offsets [min, max], snapping to
    /// whole cells. Works horizontally (sliding platforms) or vertically (elevators).
    /// The player rides along when standing on it.
    /// </summary>
    public class Slider : Mechanism
    {
        public Vector3 axis = Vector3.right;
        public int min;
        public int max = 1;
        public float snapDuration = 0.3f;

        public event System.Action<int> Snapped;

        Vector3 basePosition;
        float offset;
        Coroutine snapRoutine;

        public float Offset => offset;
        public int Position => Mathf.RoundToInt(offset);
        public bool CanMove => snapRoutine == null && (Player.Active == null || !Player.Active.IsWalking);

        void Awake() => basePosition = transform.position;

        public void BeginSlide() => BeginMove();

        public void SlideBy(float units)
        {
            offset = Mathf.Clamp(offset + units, min - 0.2f, max + 0.2f); // slight rubber-band past the ends
            Apply();
        }

        public void EndSlide() => SnapTo(Mathf.Clamp(Mathf.Round(offset), min, max));

        /// <summary>Set the offset without animation (level setup).</summary>
        public void SetOffsetImmediate(int value)
        {
            offset = value;
            Apply();
            PathGraph.MarkDirty();
        }

        /// <summary>Scripted move to an absolute cell offset.</summary>
        public void MoveTo(int position)
        {
            if (snapRoutine != null) return;
            BeginMove();
            SnapTo(Mathf.Clamp(position, min, max));
        }

        void SnapTo(float target)
        {
            if (snapRoutine != null) StopCoroutine(snapRoutine);
            snapRoutine = StartCoroutine(SnapRoutine(target));
        }

        IEnumerator SnapRoutine(float target)
        {
            float from = offset;
            float duration = snapDuration * Mathf.Clamp(Mathf.Abs(target - from) + 0.3f, 0.3f, 3f);
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                float k = t / duration;
                k = 1f - (1f - k) * (1f - k) * (1f - k);
                offset = Mathf.Lerp(from, target, k);
                Apply();
                yield return null;
            }
            offset = target;
            Apply();
            snapRoutine = null;
            EndMove();
            Snapped?.Invoke(Position);
        }

        void Apply() => transform.position = basePosition + axis * offset;
    }
}
