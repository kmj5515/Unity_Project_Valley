using UnityEngine;

namespace MyGift
{
    /// <summary>Orthographic isometric camera that frames the level, with a gradient backdrop.</summary>
    public class CameraRig : MonoBehaviour
    {
        public Camera Cam { get; private set; }
        public float padding = 1.18f;

        Bounds framed;
        Vector2Int lastScreen;
        Transform backdrop;
        Mesh backdropMesh;
        Material backdropMat;

        public static CameraRig Create(Transform parent)
        {
            var go = new GameObject("Main Camera");
            go.transform.SetParent(parent, false);
            go.tag = "MainCamera";
            var rig = go.AddComponent<CameraRig>();
            rig.Setup();
            return rig;
        }

        void Setup()
        {
            Cam = gameObject.AddComponent<Camera>();
            Cam.orthographic = true;
            Cam.clearFlags = CameraClearFlags.SolidColor;
            Cam.nearClipPlane = 0.1f;
            Cam.farClipPlane = 200f;
            transform.rotation = Iso.CameraRotation;
            gameObject.AddComponent<AudioListener>();

            backdropMesh = Instantiate(MeshFactory.Quad);
            backdropMat = MaterialLib.NewFade(Color.white, 1000);
            var bg = new GameObject("Backdrop");
            bg.transform.SetParent(transform, false);
            bg.AddComponent<MeshFilter>().sharedMesh = backdropMesh;
            var r = bg.AddComponent<MeshRenderer>();
            r.sharedMaterial = backdropMat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            backdrop = bg.transform;
        }

        public void SetBackground(Color top, Color bottom)
        {
            Cam.backgroundColor = bottom;
            // Quad vertex order from MeshFactory.Quad: built from two tris; colour by height instead of index.
            var verts = backdropMesh.vertices;
            var colors = new Color[verts.Length];
            for (int i = 0; i < verts.Length; i++)
                colors[i] = MaterialLib.ToVertexColor(verts[i].y > 0f ? top : bottom);
            backdropMesh.colors = colors;
        }

        public void Frame(Bounds bounds)
        {
            framed = bounds;
            Apply();
        }

        void Apply()
        {
            var rot = transform.rotation;
            var inv = Quaternion.Inverse(rot);
            var min = new Vector3(float.MaxValue, float.MaxValue, 0f);
            var max = new Vector3(float.MinValue, float.MinValue, 0f);
            var e = framed.extents;
            for (int i = 0; i < 8; i++)
            {
                var corner = framed.center + new Vector3((i & 1) == 0 ? -e.x : e.x, (i & 2) == 0 ? -e.y : e.y, (i & 4) == 0 ? -e.z : e.z);
                var local = inv * (corner - framed.center);
                min = Vector3.Min(min, local);
                max = Vector3.Max(max, local);
            }

            float halfH = (max.y - min.y) * 0.5f;
            float halfW = (max.x - min.x) * 0.5f;
            float aspect = Mathf.Max(0.1f, Cam.aspect);
            Cam.orthographicSize = Mathf.Max(halfH, halfW / aspect) * padding;

            var centerLocal = new Vector3((min.x + max.x) * 0.5f, (min.y + max.y) * 0.5f, 0f);
            transform.position = framed.center + rot * centerLocal - transform.forward * 60f;

            backdrop.localPosition = new Vector3(0f, 0f, Cam.farClipPlane - 5f);
            float h = Cam.orthographicSize * 2f * 1.05f;
            backdrop.localScale = new Vector3(h * aspect, h, 1f);
            lastScreen = new Vector2Int(Screen.width, Screen.height);
        }

        void LateUpdate()
        {
            if (Screen.width != lastScreen.x || Screen.height != lastScreen.y) Apply();
        }

        void OnDestroy()
        {
            if (backdropMesh != null) Destroy(backdropMesh);
            if (backdropMat != null) Destroy(backdropMat);
        }
    }
}
