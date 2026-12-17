using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// Isometric projection helpers. The camera looks along -(1,1,1), so every point
    /// p + k*(1,1,1) lands on the same screen position. That is what makes
    /// "impossible" connections possible: two edges that touch on screen are treated as touching.
    /// </summary>
    public static class Iso
    {
        public static readonly Vector3 TowardCamera = new Vector3(1f, 1f, 1f).normalized;

        public static Quaternion CameraRotation => Quaternion.LookRotation(-TowardCamera, Vector3.up);

        /// <summary>2D key that is identical for all points on the same screen position.</summary>
        public static Vector2 ScreenKey(Vector3 p) => new Vector2(p.x - p.y, p.z - p.y);

        public static bool SameOnScreen(Vector3 a, Vector3 b, float eps = 0.05f)
            => (ScreenKey(a) - ScreenKey(b)).sqrMagnitude < eps * eps;

        /// <summary>Larger = closer to the camera.</summary>
        public static float Depth(Vector3 p) => Vector3.Dot(p, TowardCamera);
    }

    /// <summary>World directions on the grid. North = +Z, East = +X.</summary>
    public enum Dir { North, East, South, West }

    public static class DirExtensions
    {
        public static Vector3Int ToVector(this Dir d)
        {
            switch (d)
            {
                case Dir.North: return new Vector3Int(0, 0, 1);
                case Dir.East: return new Vector3Int(1, 0, 0);
                case Dir.South: return new Vector3Int(0, 0, -1);
                default: return new Vector3Int(-1, 0, 0);
            }
        }

        public static Quaternion ToRotation(this Dir d) => Quaternion.LookRotation(d.ToVector(), Vector3.up);
    }
}
