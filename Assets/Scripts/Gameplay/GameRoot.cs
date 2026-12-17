using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MyGift
{
    /// <summary>
    /// Owns every system and the stage flow: load → title → play → clear message → next stage.
    /// The Game scene only needs this one component; everything else is created at runtime.
    /// </summary>
    public class GameRoot : MonoBehaviour
    {
        const string SaveKey = "MyGift.LevelIndex";
        /// <summary>Furthest stage reached (chapters up to this one can be picked from the Esc menu).</summary>
        const string MaxKey = "MyGift.MaxLevel";
        /// <summary>1 once the finale has been cleared.</summary>
        const string CompletedKey = "MyGift.Completed";
        /// <summary>Seconds without any action before the stage hint comes back.</summary>
        const float IdleHintSeconds = 40f;

        PathGraph graph;
        CameraRig rig;
        GameUI ui;
        AudioManager audioManager;
        InputRouter input;
        Player player;

        Transform levelRoot;
        LevelDefinition level;
        int levelIndex;
        bool busy;
        bool screenshotMode;
        int resumeFrame = -10;
        float lastActionTime;

        // Hover marker on the walkable cell under the mouse.
        GameObject hoverMarker;
        Material hoverMat;
        WalkNode hoverNode;
        int hoverGraphVersion = -1;
        bool hoverReachable;

        static int MaxReached
        {
            get => PlayerPrefs.GetInt(MaxKey, PlayerPrefs.GetInt(SaveKey, 0));
            set { if (value > MaxReached) PlayerPrefs.SetInt(MaxKey, Mathf.Clamp(value, 0, LevelCatalog.Count - 1)); }
        }

        void Awake()
        {
            graph = gameObject.AddComponent<PathGraph>();
            rig = CameraRig.Create(transform);
            ui = GameUI.Create(transform);
            audioManager = AudioManager.Create(transform);
            input = gameObject.AddComponent<InputRouter>();
            input.cam = rig.Cam;
            player = Player.Create(null);

            input.NodeClicked += OnNodeClicked;
            input.DragStarted += () => { lastActionTime = Time.time; ui.HideHint(); };
            player.ArrivedAtNode += OnArrived;
            graph.LinksFormed += OnLinksFormed;

            ui.ResumeRequested += Resume;
            ui.RestartRequested += () => JumpTo(levelIndex);
            ui.ChapterRequested += JumpTo;
            ui.QuitRequested += QuitGame;

            hoverMat = MaterialLib.NewFade(Color.white);
            hoverMarker = new GameObject("HoverMarker");
            hoverMarker.AddComponent<MeshFilter>().sharedMesh = MeshFactory.Ring;
            var hr = hoverMarker.AddComponent<MeshRenderer>();
            hr.sharedMaterial = hoverMat;
            hr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            hoverMarker.SetActive(false);
        }

        void OnDestroy()
        {
            Time.timeScale = 1f;
            if (hoverMat != null) Destroy(hoverMat);
            if (hoverMarker != null) Destroy(hoverMarker);
        }

        void Start()
        {
            // Debug: -mygift-shots <dir> renders every stage to PNG and quits; -mygift-level <n> starts at stage n.
            var args = System.Environment.GetCommandLineArgs();
            int shots = System.Array.IndexOf(args, "-mygift-shots");
            if (shots >= 0 && shots + 1 < args.Length)
            {
                screenshotMode = true;
                StartCoroutine(ScreenshotAllLevels(args[shots + 1]));
                return;
            }
            int lv = System.Array.IndexOf(args, "-mygift-level");
            if (lv >= 0 && lv + 1 < args.Length && int.TryParse(args[lv + 1], out int n))
                PlayerPrefs.SetInt(SaveKey, Mathf.Clamp(n - 1, 0, LevelCatalog.Count - 1));

            int saved = PlayerPrefs.GetInt(SaveKey, 0);
            StartCoroutine(PlayLevel(Mathf.Clamp(saved, 0, LevelCatalog.Count - 1), firstTime: true));
        }

        IEnumerator PlayLevel(int index, bool firstTime)
        {
            busy = true;
            input.inputEnabled = false;
            ui.HideHint();

            if (firstTime) ui.SetFade(1f);
            else yield return ui.Fade(1f, 0.9f);

            LoadLevel(index);
            audioManager.PlayBgm(level.Bgm);
            yield return new WaitForSeconds(0.3f);
            yield return ui.Fade(0f, 1.4f);

            input.inputEnabled = true;
            busy = false;
            lastActionTime = Time.time;
            StartCoroutine(ui.ShowTitle(index + 1, level.Title, level.Subtitle));
            yield return new WaitForSeconds(1.2f);
            if (!busy) ui.ShowHint(level.Hint);
        }

        void LoadLevel(int index)
        {
            player.StopWalking();
            player.transform.SetParent(null, true);

            if (levelRoot != null)
            {
                levelRoot.gameObject.SetActive(false); // unregisters nodes immediately
                Destroy(levelRoot.gameObject);
            }

            levelIndex = index;
            level = LevelCatalog.Get(index);
            if (!screenshotMode)
            {
                PlayerPrefs.SetInt(SaveKey, index);
                MaxReached = index;
                PlayerPrefs.Save();
            }

            levelRoot = new GameObject($"Level {index + 1} - {level.Title}").transform;
            var builder = new LevelBuilder(levelRoot, level);
            level.Build(builder);
            builder.Finish();

            var pal = level.Palette;
            var env = level.Env;
            MaterialLib.SetFog(pal.Fog, env.FogStrength, env.FogTop, env.FogBottom);
            rig.SetBackground(pal.BgTop, pal.BgBottom);
            var bounds = builder.ComputeBounds();
            rig.Frame(bounds);
            EnvironmentFx.Build(levelRoot, level, bounds, rig.Cam);
            ui.SetInk(pal.DarkSky);

            graph.ResetSettled(); // the new level's links are not "just connected"
            graph.Rebuild();
            if (builder.StartNode != null) player.PlaceAt(builder.StartNode);
            player.SetHeldItem(level.HeldItem);
        }

        void OnNodeClicked(WalkNode node, Vector3 hitPoint)
        {
            if (busy) return;
            bool ok = player.WalkTo(node);
            Ripple.Spawn(node.WalkPoint, ok ? new Color(1f, 1f, 1f, 0.9f) : new Color(0.5f, 0.4f, 0.45f, 0.5f), 0.25f, ok ? 0.95f : 0.6f);
            audioManager.PlaySfx("Navi", ok ? 0.7f : 0.3f);
            lastActionTime = Time.time;
            if (ok) ui.HideHint();
        }

        /// <summary>A mechanism settled and made new connections: ring them so the "aha" is felt.</summary>
        void OnLinksFormed(System.Collections.Generic.List<Link> links)
        {
            if (busy || screenshotMode) return;
            bool illusion = false;
            foreach (var l in links)
            {
                if (l.IsIllusion)
                {
                    illusion = true;
                    // Both sides of the seam: they are far apart in 3D but meet on screen.
                    Ripple.Spawn(l.FromPoint, new Color(1f, 0.85f, 0.55f, 0.95f), 0.2f, 1.6f, 1.1f);
                    Ripple.Spawn(l.ToPoint, new Color(1f, 0.85f, 0.55f, 0.95f), 0.2f, 1.6f, 1.1f);
                    Ripple.Spawn(l.FromPoint, new Color(1f, 1f, 1f, 0.9f), 0.1f, 0.9f, 0.7f);
                }
                else
                {
                    Ripple.Spawn(l.FromPoint, new Color(1f, 1f, 1f, 0.8f), 0.15f, 0.9f, 0.6f);
                }
            }
            audioManager.PlayChime(illusion);
        }

        void OnArrived(WalkNode node)
        {
            if (node.TryGetComponent<PressurePlate>(out var plate)) plate.Press();
            if (node.isGoal && !busy) StartCoroutine(ClearRoutine(node));
        }

        IEnumerator ClearRoutine(WalkNode goal)
        {
            busy = true;
            input.inputEnabled = false;
            ui.HideHint();
            audioManager.PlaySfx("StageSelect", 0.9f);

            var gift = goal.transform.Find("Gift");
            if (gift != null) yield return OpenGift(gift);
            var partner = levelRoot.GetComponentInChildren<PartnerMarker>();
            if (partner != null) yield return MeetPartner(partner.transform, goal);
            Ripple.Spawn(goal.WalkPoint, new Color(1f, 0.75f, 0.82f, 0.9f), 0.3f, 3f, 1.2f);
            if (level.IsFinale)
            {
                // A longer shower of rings for the last gift.
                for (int i = 0; i < 7; i++)
                {
                    yield return new WaitForSeconds(0.35f);
                    var c = i % 2 == 0 ? new Color(1f, 0.6f, 0.72f, 0.9f) : new Color(1f, 0.95f, 0.85f, 0.9f);
                    Ripple.Spawn(goal.WalkPoint + Vector3.up * (0.1f * i), c, 0.3f, 2.5f + i * 0.6f, 1.4f);
                }
                yield return new WaitForSeconds(0.6f);
            }
            yield return new WaitForSeconds(0.8f);

            // Save progress now, so quitting on the message card doesn't lose the next chapter.
            bool hasNext = levelIndex + 1 < LevelCatalog.Count;
            if (hasNext)
            {
                PlayerPrefs.SetInt(SaveKey, levelIndex + 1);
                MaxReached = levelIndex + 1;
            }
            else PlayerPrefs.SetInt(CompletedKey, 1);
            PlayerPrefs.Save();

            yield return ui.Fade(0.92f, 1.2f);
            string footer = hasNext ? "클릭하면 다음 이야기로" : "클릭해서 계속";
            string head = level.IsFinale ? "마지막 선물" : $"제 {levelIndex + 1} 장 · {level.Title}";
            yield return ui.ShowMessage(head, level.ClearMessage, footer);
            yield return WaitForClick();
            audioManager.PlaySfx("BackClick", 0.6f);
            yield return ui.HideMessage();

            if (!hasNext)
            {
                // Closing card, then back to the first chapter (all chapters stay unlocked in the Esc menu).
                yield return ui.Fade(1f, 1.2f);
                yield return new WaitForSeconds(0.6f);
                yield return ui.ShowMessage("끝", level.EndingMessage, "클릭하면 처음 장으로");
                yield return WaitForClick();
                audioManager.PlaySfx("BackClick", 0.6f);
                yield return ui.HideMessage();
            }

            StartCoroutine(PlayLevel(hasNext ? levelIndex + 1 : 0, firstTime: false));
        }

        static IEnumerator OpenGift(Transform gift)
        {
            var floating = gift.Find("Floating");
            if (floating == null) yield break;
            var spinner = floating.GetComponent<Spinner>();
            var start = floating.localScale;
            for (float t = 0; t < 0.7f; t += Time.deltaTime)
            {
                if (spinner != null) spinner.degreesPerSecond = Mathf.Lerp(40f, 720f, t / 0.7f);
                floating.localScale = start * (1f + 0.35f * Mathf.Sin(t / 0.7f * Mathf.PI * 0.5f));
                yield return null;
            }
            for (float t = 0; t < 0.25f; t += Time.deltaTime)
            {
                floating.localScale = start * Mathf.Lerp(1.35f, 0f, t / 0.25f);
                yield return null;
            }
            floating.gameObject.SetActive(false);
        }

        IEnumerator MeetPartner(Transform partner, WalkNode goal)
        {
            player.FaceTowards(partner.position);
            var toPlayer = player.transform.position - partner.position;
            toPlayer.y = 0f;
            if (toPlayer.sqrMagnitude > 1e-4f) partner.rotation = Quaternion.LookRotation(toPlayer.normalized);
            yield return new WaitForSeconds(0.6f);

            // A heart rises between them.
            var mid = (player.transform.position + partner.position) * 0.5f + Vector3.up * 0.75f;
            var heart = Props2.Heart(levelRoot, mid, new Color(0.95f, 0.3f, 0.45f));
            var start = heart.transform.position;
            for (float t = 0f; t < 1.6f; t += Time.deltaTime)
            {
                float k = t / 1.6f;
                heart.transform.position = start + Vector3.up * (k * 0.5f);
                heart.transform.localScale = Vector3.one * (0.25f + 0.1f * Mathf.Sin(t * 9f)) * Mathf.Min(1f, k * 4f);
                yield return null;
            }
        }

        IEnumerator ScreenshotAllLevels(string dir)
        {
            Directory.CreateDirectory(dir);
            int savedProgress = PlayerPrefs.GetInt(SaveKey, 0);
            busy = true;
            input.inputEnabled = false;
            ui.SetFade(0f);
            for (int i = 0; i < LevelCatalog.Count; i++)
            {
                LoadLevel(i);
                yield return new WaitForSecondsRealtime(2.5f);
                yield return new WaitForEndOfFrame();
                var tex = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(dir, $"stage_{i + 1:00}.png"), tex.EncodeToPNG());
                Destroy(tex);
            }
            PlayerPrefs.SetInt(SaveKey, savedProgress);
            PlayerPrefs.Save();
            Application.Quit();
        }

        IEnumerator WaitForClick()
        {
            yield return null;
            while (true)
            {
                // Ignore the click that closed the pause menu.
                bool live = !input.paused && Time.frameCount > resumeFrame + 1;
                var m = Mouse.current;
                var k = Keyboard.current;
                if (live && ((m != null && m.leftButton.wasPressedThisFrame) || (k != null && (k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame))))
                    yield break;
                yield return null;
            }
        }

        // ---------------------------------------------------------------- pause menu

        void Pause()
        {
            input.CancelDrag();
            input.paused = true;
            Time.timeScale = 0f;
            hoverMarker.SetActive(false);
            ui.OpenPause(levelIndex, MaxReached, i => LevelCatalog.Get(i).Title);
        }

        void Resume()
        {
            ui.ClosePause();
            Time.timeScale = 1f;
            input.paused = false;
            resumeFrame = Time.frameCount;
            lastActionTime = Time.time;
        }

        /// <summary>Leave whatever is happening (even a clear sequence) and play a stage.</summary>
        void JumpTo(int index)
        {
            Resume();
            StopAllCoroutines();
            ui.HideTitle();
            ui.HideMessageImmediate();
            StartCoroutine(PlayLevel(Mathf.Clamp(index, 0, LevelCatalog.Count - 1), firstTime: false));
        }

        static void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void Update()
        {
            var k = Keyboard.current;
            if (k == null || screenshotMode) return;

            if (k.escapeKey.wasPressedThisFrame)
            {
                if (input.paused) Resume();
                else Pause();
                return;
            }
            if (input.paused || busy) return;

            if (k.rKey.wasPressedThisFrame)
            {
                JumpTo(levelIndex);
                return;
            }
            if (k.hKey.wasPressedThisFrame)
            {
                if (ui.HintVisible) ui.HideHint();
                else ui.ShowHint(level.Hint);
                lastActionTime = Time.time;
            }
            else if (Time.time - lastActionTime > IdleHintSeconds && !ui.HintVisible && !player.IsWalking)
            {
                // Stuck for a while: bring the hint back.
                if (!string.IsNullOrEmpty(level.Hint)) ui.ShowHint(level.Hint);
                lastActionTime = Time.time;
            }
#if UNITY_EDITOR
            // Debug: N / B = next / previous stage
            if (k.nKey.wasPressedThisFrame) StartCoroutine(PlayLevel((levelIndex + 1) % LevelCatalog.Count, false));
            if (k.bKey.wasPressedThisFrame) StartCoroutine(PlayLevel((levelIndex - 1 + LevelCatalog.Count) % LevelCatalog.Count, false));
#endif
        }

        /// <summary>Soft ring on the cell under the mouse: bright if she can walk there now, faint if not.</summary>
        void LateUpdate()
        {
            var node = busy || input.paused ? null : input.HoveredNode;
            if (node == null || node == player.Current)
            {
                if (hoverMarker.activeSelf) hoverMarker.SetActive(false);
                hoverNode = null;
                return;
            }

            if (node != hoverNode || graph.Version != hoverGraphVersion)
            {
                hoverNode = node;
                hoverGraphVersion = graph.Version;
                hoverReachable = graph.FindPath(player.Current, node) != null;
            }

            if (!hoverMarker.activeSelf) hoverMarker.SetActive(true);
            hoverMarker.transform.position = node.WalkPoint + Vector3.up * 0.04f;
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 4f);
            hoverMarker.transform.localScale = Vector3.one * (hoverReachable ? 0.72f + 0.05f * pulse : 0.6f);
            hoverMat.SetColor("_BaseColor", hoverReachable
                ? new Color(1f, 1f, 1f, 0.55f + 0.25f * pulse)
                : new Color(0.45f, 0.38f, 0.42f, 0.3f));
        }
    }
}
