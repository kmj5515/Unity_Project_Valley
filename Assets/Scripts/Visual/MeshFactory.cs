using System.Collections.Generic;
using UnityEngine;

namespace MyGift
{
    /// <summary>Procedural low-poly meshes (faceted: every face has its own vertices/normal).</summary>
    public static class MeshFactory
    {
        static Mesh stairs, cone, ring, quad;
        static readonly Dictionary<PrimitiveType, Mesh> primitives = new Dictionary<PrimitiveType, Mesh>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            stairs = cone = ring = quad = null;
            primitives.Clear();
        }

        public static Mesh Primitive(PrimitiveType type)
        {
            if (primitives.TryGetValue(type, out var m) && m != null) return m;
            var go = GameObject.CreatePrimitive(type);
            m = go.GetComponent<MeshFilter>().sharedMesh;
            Object.Destroy(go);
            primitives[type] = m;
            return m;
        }

        /// <summary>4-step stairs in a unit cell centred on origin, rising toward +Z.</summary>
        public static Mesh Stairs
        {
            get
            {
                if (stairs != null) return stairs;
                var b = new Builder();
                const int steps = 4;
                for (int i = 0; i < steps; i++)
                {
                    float z0 = -0.5f + i / (float)steps;
                    float y1 = -0.5f + (i + 1) / (float)steps;
                    b.Box(new Vector3(-0.5f, -0.5f, z0), new Vector3(0.5f, y1, 0.5f));
                }
                return stairs = b.ToMesh("Stairs");
            }
        }

        /// <summary>Faceted cone, base radius 0.5 at y=0, tip at y=1.</summary>
        public static Mesh Cone
        {
            get
            {
                if (cone != null) return cone;
                var b = new Builder();
                const int seg = 14;
                var tip = new Vector3(0f, 1f, 0f);
                for (int i = 0; i < seg; i++)
                {
                    float a0 = i * Mathf.PI * 2f / seg, a1 = (i + 1) * Mathf.PI * 2f / seg;
                    var p0 = new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0)) * 0.5f;
                    var p1 = new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1)) * 0.5f;
                    var outward = ((p0 + p1) * 0.5f).normalized + Vector3.up * 0.5f;
                    b.Tri(p0, p1, tip, outward, true);
                    b.Tri(Vector3.zero, p0, p1, Vector3.down, true);
                }
                return cone = b.ToMesh("Cone");
            }
        }

        /// <summary>Flat ring in XZ facing up, outer radius 0.5, inner radius 0.4.</summary>
        public static Mesh Ring
        {
            get
            {
                if (ring != null) return ring;
                var b = new Builder();
                const int seg = 40;
                for (int i = 0; i < seg; i++)
                {
                    float a0 = i * Mathf.PI * 2f / seg, a1 = (i + 1) * Mathf.PI * 2f / seg;
                    var o0 = new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0));
                    var o1 = new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1));
                    b.Quad(o0 * 0.4f, o0 * 0.5f, o1 * 0.5f, o1 * 0.4f, Vector3.up);
                }
                return ring = b.ToMesh("Ring");
            }
        }

        /// <summary>Unit quad in XY facing -Z, with white vertex colours.</summary>
        public static Mesh Quad
        {
            get
            {
                if (quad != null) return quad;
                var b = new Builder();
                b.Quad(new Vector3(-0.5f, -0.5f, 0f), new Vector3(-0.5f, 0.5f, 0f), new Vector3(0.5f, 0.5f, 0f), new Vector3(0.5f, -0.5f, 0f), Vector3.back);
                return quad = b.ToMesh("Quad");
            }
        }

        /// <summary>Small helper that fixes winding from the intended outward normal.</summary>
        public sealed class Builder
        {
            readonly List<Vector3> v = new List<Vector3>();
            readonly List<Vector3> n = new List<Vector3>();
            readonly List<int> t = new List<int>();

            public void Tri(Vector3 a, Vector3 b, Vector3 c, Vector3 normal, bool useFaceNormal = false)
            {
                var face = Vector3.Cross(b - a, c - a);
                if (Vector3.Dot(face, normal) < 0f) { var tmp = b; b = c; c = tmp; face = -face; }
                var nn = useFaceNormal ? face.normalized : normal.normalized;
                int i = v.Count;
                v.Add(a); v.Add(b); v.Add(c);
                n.Add(nn); n.Add(nn); n.Add(nn);
                t.Add(i); t.Add(i + 1); t.Add(i + 2);
            }

            public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal)
            {
                Tri(a, b, c, normal);
                Tri(a, c, d, normal);
            }

            public void Box(Vector3 min, Vector3 max)
            {
                var p000 = new Vector3(min.x, min.y, min.z); var p100 = new Vector3(max.x, min.y, min.z);
                var p010 = new Vector3(min.x, max.y, min.z); var p110 = new Vector3(max.x, max.y, min.z);
                var p001 = new Vector3(min.x, min.y, max.z); var p101 = new Vector3(max.x, min.y, max.z);
                var p011 = new Vector3(min.x, max.y, max.z); var p111 = new Vector3(max.x, max.y, max.z);
                Quad(p010, p110, p111, p011, Vector3.up);
                Quad(p000, p001, p101, p100, Vector3.down);
                Quad(p100, p101, p111, p110, Vector3.right);
                Quad(p000, p010, p011, p001, Vector3.left);
                Quad(p001, p011, p111, p101, Vector3.forward);
                Quad(p000, p100, p110, p010, Vector3.back);
            }

            public Mesh ToMesh(string name)
            {
                var m = new Mesh { name = name };
                m.SetVertices(v);
                m.SetNormals(n);
                var colors = new Color[v.Count];
                for (int i = 0; i < colors.Length; i++) colors[i] = Color.white;
                m.colors = colors;
                m.SetTriangles(t, 0);
                m.RecalculateBounds();
                return m;
            }
        }
    }
}
