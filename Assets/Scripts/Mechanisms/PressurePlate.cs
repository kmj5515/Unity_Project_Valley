using System.Collections;
using UnityEngine;

namespace MyGift
{
    /// <summary>
    /// A glowing pad on a walkable block. When the player stops on it, it sinks and runs its action
    /// (e.g. raise stairs, lower a bridge). GameRoot calls Press when the player arrives.
    /// </summary>
    public class PressurePlate : MonoBehaviour
    {
        public bool once = true;
        public System.Action onPressed;

        Transform pad;
        GameObject glow;
        bool used;

        public static PressurePlate Add(WalkNode node, Color color, System.Action onPressed)
        {
            var plate = node.gameObject.AddComponent<PressurePlate>();
            plate.onPressed = onPressed;

            var cube = MeshFactory.Primitive(PrimitiveType.Cube);
            var top = node.localWalkPoint;
            plate.pad = Props.Part("PlatePad", cube, color, node.transform, top + Vector3.up * 0.03f, new Vector3(0.62f, 0.06f, 0.62f)).transform;

            plate.glow = Props.Part("PlateGlow", MeshFactory.Ring, Color.Lerp(color, Color.white, 0.4f), node.transform, top + Vector3.up * 0.07f, new Vector3(0.85f, 1f, 0.85f));
            plate.glow.AddComponent<Spinner>().degreesPerSecond = 45f;
            var bob = plate.glow.AddComponent<Bobber>();
            bob.amplitude = 0.03f;
            bob.speed = 3f;
            return plate;
        }

        public void Press()
        {
            if (once && used) return;
            used = true;
            if (once && glow != null) glow.SetActive(false);
            if (pad != null) StartCoroutine(Sink());
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx("RotateSound_3", 0.5f);
            Ripple.Spawn(transform.TransformPoint(GetComponent<WalkNode>().localWalkPoint), new Color(1f, 1f, 1f, 0.8f), 0.3f, 1.6f, 0.8f);
            onPressed?.Invoke();
        }

        IEnumerator Sink()
        {
            var from = pad.localPosition;
            var to = from - Vector3.up * 0.025f;
            for (float t = 0f; t < 0.2f; t += Time.deltaTime)
            {
                pad.localPosition = Vector3.Lerp(from, to, t / 0.2f);
                yield return null;
            }
            pad.localPosition = to;
            if (once) yield break;
            // Toggle plates pop back up.
            yield return new WaitForSeconds(0.25f);
            pad.localPosition = from;
        }
    }
}
