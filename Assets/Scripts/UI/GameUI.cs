using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace MyGift
{
    /// <summary>Runtime-built overlay: fade curtain, stage title, hint, and clear message card.</summary>
    public class GameUI : MonoBehaviour
    {
        static readonly Color Ink = new Color(0.36f, 0.27f, 0.32f);
        static readonly Color Curtain = new Color(1f, 0.965f, 0.94f);

        Font font;
        Image fade;
        CanvasGroup titleGroup, hintGroup, messageGroup;
        Text titleNumber, titleText, subtitleText, hintText, messageHead, messageBody, messageFooter;
        Coroutine hintRoutine;

        public static GameUI Create(Transform parent)
        {
            var go = new GameObject("UI");
            go.transform.SetParent(parent, false);
            var ui = go.AddComponent<GameUI>();
            ui.Build();
            return ui;
        }

        void Build()
        {
            font = Font.CreateDynamicFontFromOSFont(new[] { "Malgun Gothic", "맑은 고딕", "Apple SD Gothic Neo", "Arial" }, 32);

            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            gameObject.AddComponent<GraphicRaycaster>(); // pause-menu buttons

            // Title (top-left, like a book chapter)
            titleGroup = Group("Title", new Vector2(0, 1), new Vector2(90, -80), new Vector2(900, 260));
            titleNumber = Label(titleGroup.transform, "Number", 34, TextAnchor.UpperLeft, new Vector2(0, 0), FontStyle.Normal);
            titleText = Label(titleGroup.transform, "Title", 72, TextAnchor.UpperLeft, new Vector2(0, -50), FontStyle.Bold);
            subtitleText = Label(titleGroup.transform, "Subtitle", 30, TextAnchor.UpperLeft, new Vector2(0, -150), FontStyle.Normal);
            titleGroup.alpha = 0;

            // Hint (bottom centre)
            hintGroup = Group("Hint", new Vector2(0.5f, 0), new Vector2(-600, 230), new Vector2(1200, 80));
            hintText = Label(hintGroup.transform, "HintText", 32, TextAnchor.MiddleCenter, Vector2.zero, FontStyle.Normal);
            hintGroup.alpha = 0;

            // Fade curtain
            var fadeGo = new GameObject("Fade", typeof(RectTransform), typeof(Image));
            fadeGo.transform.SetParent(transform, false);
            Stretch(fadeGo.GetComponent<RectTransform>());
            fade = fadeGo.GetComponent<Image>();
            fade.color = Curtain;
            fade.raycastTarget = false;

            // Message card (above the curtain)
            messageGroup = Group("Message", new Vector2(0.5f, 0.5f), new Vector2(-700, 300), new Vector2(1400, 600));
            messageHead = Label(messageGroup.transform, "Head", 34, TextAnchor.UpperCenter, new Vector2(0, 0), FontStyle.Normal);
            messageBody = Label(messageGroup.transform, "Body", 46, TextAnchor.MiddleCenter, new Vector2(0, -60), FontStyle.Normal, 420);
            messageFooter = Label(messageGroup.transform, "Footer", 26, TextAnchor.LowerCenter, new Vector2(0, -540), FontStyle.Normal);
            messageBody.lineSpacing = 1.3f;
            messageGroup.alpha = 0;

            BuildPauseMenu();
        }

        // ---------------------------------------------------------------- pause menu

        public event System.Action ResumeRequested, RestartRequested, QuitRequested;
        public event System.Action<int> ChapterRequested;

        CanvasGroup pauseGroup;
        Text chapterLabel, volumeLabel;
        Button chapterPrev, chapterNext, chapterGo;
        int chapterPick, chapterCurrent, chapterMax;
        System.Func<int, string> chapterTitle;

        public bool IsPaused => pauseGroup != null && pauseGroup.alpha > 0.5f;

        void BuildPauseMenu()
        {
            if (FindAnyObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                es.transform.SetParent(transform.parent, false);
            }

            var root = new GameObject("Pause", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            root.transform.SetParent(transform, false);
            Stretch(root.GetComponent<RectTransform>());
            var dim = root.GetComponent<Image>();
            dim.color = new Color(Curtain.r, Curtain.g, Curtain.b, 0.88f);
            pauseGroup = root.GetComponent<CanvasGroup>();

            var card = new GameObject("Card", typeof(RectTransform)).GetComponent<RectTransform>();
            card.SetParent(root.transform, false);
            card.anchorMin = card.anchorMax = new Vector2(0.5f, 0.5f);
            card.pivot = new Vector2(0.5f, 0.5f);
            card.sizeDelta = new Vector2(760, 820);

            float y = 0f;
            var head = Label(card, "Head", 54, TextAnchor.UpperCenter, new Vector2(0, y), FontStyle.Bold);
            head.text = "잠시 쉬어 가요";
            head.color = Ink;
            y -= 130f;

            MenuButton(card, "계속하기", new Vector2(0, y), new Vector2(520, 84), () => ResumeRequested?.Invoke());
            y -= 104f;
            MenuButton(card, "이 장 다시 하기", new Vector2(0, y), new Vector2(520, 84), () => RestartRequested?.Invoke());
            y -= 124f;

            // Chapter picker: ◀ 제 n 장 · 제목 ▶   [이 장으로]
            chapterPrev = MenuButton(card, "◀", new Vector2(-300, y), new Vector2(84, 84), () => PickChapter(-1));
            chapterNext = MenuButton(card, "▶", new Vector2(300, y), new Vector2(84, 84), () => PickChapter(+1));
            chapterLabel = Label(card, "Chapter", 32, TextAnchor.MiddleCenter, new Vector2(0, y), FontStyle.Normal, 84);
            chapterLabel.rectTransform.anchorMin = chapterLabel.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            chapterLabel.rectTransform.sizeDelta = new Vector2(500, 84);
            chapterLabel.color = Ink;
            y -= 100f;
            chapterGo = MenuButton(card, "이 장으로 가기", new Vector2(0, y), new Vector2(520, 84), () => ChapterRequested?.Invoke(chapterPick));
            y -= 124f;

            var vol = MenuButton(card, "", new Vector2(0, y), new Vector2(520, 84), () =>
            {
                AudioManager.CycleVolume();
                RefreshVolume();
            });
            volumeLabel = vol.GetComponentInChildren<Text>();
            y -= 104f;
            MenuButton(card, "게임 끄기", new Vector2(0, y), new Vector2(520, 84), () => QuitRequested?.Invoke());
            y -= 120f;

            var help = Label(card, "Help", 24, TextAnchor.UpperCenter, new Vector2(0, y), FontStyle.Normal);
            help.text = "Esc 계속하기 · R 다시 하기 · H 힌트 보기";
            help.color = new Color(Ink.r, Ink.g, Ink.b, 0.7f);

            SetPauseVisible(false);
        }

        Button MenuButton(RectTransform parent, string text, Vector2 topCenter, Vector2 size, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject("Button " + text, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = topCenter;
            rt.sizeDelta = size;

            var img = go.GetComponent<Image>();
            img.color = Color.white;
            var b = go.GetComponent<Button>();
            var colors = b.colors;
            colors.normalColor = new Color(1f, 1f, 1f, 0.75f);
            colors.highlightedColor = new Color(1f, 0.86f, 0.89f, 1f);
            colors.pressedColor = new Color(0.96f, 0.72f, 0.78f, 1f);
            colors.selectedColor = colors.normalColor;
            colors.disabledColor = new Color(1f, 1f, 1f, 0.3f);
            colors.fadeDuration = 0.08f;
            b.colors = colors;
            b.onClick.AddListener(() =>
            {
                if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx("BackClick", 0.5f);
            });
            b.onClick.AddListener(onClick);
            var nav = b.navigation;
            nav.mode = Navigation.Mode.None; // keep Space/Enter from re-firing the last clicked button
            b.navigation = nav;

            var label = Label(go.transform, "Text", 34, TextAnchor.MiddleCenter, Vector2.zero, FontStyle.Normal, size.y);
            label.text = text;
            label.color = Ink;
            return b;
        }

        /// <summary>Show the pause menu. Chapters 0..maxUnlocked can be picked.</summary>
        public void OpenPause(int current, int maxUnlocked, System.Func<int, string> titleOf)
        {
            chapterCurrent = chapterPick = current;
            chapterMax = Mathf.Max(current, maxUnlocked);
            chapterTitle = titleOf;
            RefreshChapter();
            RefreshVolume();
            pauseGroup.transform.SetAsLastSibling();
            SetPauseVisible(true);
        }

        public void ClosePause() => SetPauseVisible(false);

        void SetPauseVisible(bool on)
        {
            pauseGroup.alpha = on ? 1f : 0f;
            pauseGroup.blocksRaycasts = on;
            pauseGroup.interactable = on;
            if (!on && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        }

        void PickChapter(int delta)
        {
            chapterPick = Mathf.Clamp(chapterPick + delta, 0, chapterMax);
            RefreshChapter();
        }

        void RefreshChapter()
        {
            string title = chapterTitle != null ? chapterTitle(chapterPick) : "";
            chapterLabel.text = $"제 {chapterPick + 1} 장 · {title}";
            chapterPrev.interactable = chapterPick > 0;
            chapterNext.interactable = chapterPick < chapterMax;
            chapterGo.interactable = chapterPick != chapterCurrent;
        }

        void RefreshVolume()
        {
            float v = AudioManager.MasterVolume;
            volumeLabel.text = v <= 0.001f ? "소리: 끔" : $"소리: {Mathf.RoundToInt(v * 100f)}%";
        }

        CanvasGroup Group(string name, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasGroup));
            go.transform.SetParent(transform, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = pos; // pos = top-left corner relative to the anchor
            rt.sizeDelta = size;
            var g = go.GetComponent<CanvasGroup>();
            g.blocksRaycasts = false;
            g.interactable = false;
            return g;
        }

        Text Label(Transform parent, string name, int size, TextAnchor anchor, Vector2 offset, FontStyle style, float height = 0)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.anchoredPosition = offset;
            rt.sizeDelta = new Vector2(0, height > 0 ? height : size * 1.6f);
            var t = go.GetComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = anchor;
            t.color = Ink;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        /// <summary>Light text for dark skies (title + hint only; the message card stays dark on the curtain).</summary>
        public void SetInk(bool lightText)
        {
            var c = lightText ? new Color(1f, 0.96f, 0.97f) : Ink;
            titleNumber.color = titleText.color = subtitleText.color = hintText.color = c;
        }

        // ---------------------------------------------------------------- fade

        public void SetFade(float alpha)
        {
            var c = fade.color;
            c.a = alpha;
            fade.color = c;
        }

        public IEnumerator Fade(float to, float duration)
        {
            float from = fade.color.a;
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                SetFade(Mathf.Lerp(from, to, Smooth(t / duration)));
                yield return null;
            }
            SetFade(to);
        }

        // ---------------------------------------------------------------- title

        public IEnumerator ShowTitle(int number, string title, string subtitle, float hold = 2.6f)
        {
            titleNumber.text = $"제 {number} 장";
            titleText.text = title;
            subtitleText.text = subtitle;
            yield return FadeGroup(titleGroup, 1f, 0.9f);
            yield return new WaitForSeconds(hold);
            yield return FadeGroup(titleGroup, 0.35f, 1.2f);
        }

        public void HideTitle() => titleGroup.alpha = 0f;

        // ---------------------------------------------------------------- hint

        public bool HintVisible => hintGroup.alpha > 0.01f;

        public void ShowHint(string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            hintText.text = text;
            if (hintRoutine != null) StopCoroutine(hintRoutine);
            hintRoutine = StartCoroutine(FadeGroup(hintGroup, 0.85f, 0.8f));
        }

        public void HideHint()
        {
            if (hintGroup.alpha <= 0f) return;
            if (hintRoutine != null) StopCoroutine(hintRoutine);
            hintRoutine = StartCoroutine(FadeGroup(hintGroup, 0f, 0.6f));
        }

        // ---------------------------------------------------------------- message

        public IEnumerator ShowMessage(string head, string body, string footer)
        {
            messageHead.text = head;
            messageBody.text = body;
            messageFooter.text = footer;
            messageGroup.transform.SetAsLastSibling();
            yield return FadeGroup(messageGroup, 1f, 1f);
        }

        public IEnumerator HideMessage()
        {
            yield return FadeGroup(messageGroup, 0f, 0.6f);
        }

        public void HideMessageImmediate() => messageGroup.alpha = 0f;

        // ---------------------------------------------------------------- helpers

        static IEnumerator FadeGroup(CanvasGroup g, float to, float duration)
        {
            float from = g.alpha;
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                g.alpha = Mathf.Lerp(from, to, Smooth(t / duration));
                yield return null;
            }
            g.alpha = to;
        }

        static float Smooth(float t) => t * t * (3f - 2f * t);
    }
}
