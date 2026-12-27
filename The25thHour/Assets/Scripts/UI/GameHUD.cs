using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace TwentyFifthHour
{
    // Attach to: the GameManager object (an empty GameObject).
    // The HUD builds its own Canvas when the game starts, so no UI setup is needed.
    // Inspector: assign Time Debt (the TimeDebtManager on the same GameManager object).
    //
    // Layout:
    //   Top-left      THE 25TH HOUR, and a small Time Debt bar underneath it
    //   Top-right     25:00
    //   Bottom-centre interaction prompt, with subtitles just above it
    public class GameHUD : MonoBehaviour
    {
        [SerializeField] private TimeDebtManager timeDebt;

        private static readonly Color SoftText = new Color(0.82f, 0.88f, 1f, 0.92f);
        private static readonly Color MutedText = new Color(0.6f, 0.68f, 0.9f, 0.75f);
        private static readonly Color BarBackground = new Color(1f, 1f, 1f, 0.12f);

        private const float DebtBarWidth = 220f;
        private const float DebtBarHeight = 6f;

        private Text promptText;
        private Text subtitleText;
        private RectTransform debtFill;
        private Image debtFillImage;
        private Coroutine subtitleRoutine;

        private GameObject endingPanel;
        private Image endingPanelImage;
        private Text endingTitleText;
        private Text endingBodyText;

        private void Awake()
        {
            BuildInterface();
        }

        private void OnEnable()
        {
            if (timeDebt != null)
            {
                timeDebt.DebtChanged += HandleDebtChanged;
            }
        }

        private void OnDisable()
        {
            if (timeDebt != null)
            {
                timeDebt.DebtChanged -= HandleDebtChanged;
            }
        }

        private void Start()
        {
            if (timeDebt != null)
            {
                RefreshDebt(timeDebt.CurrentDebt);
            }
        }

        // Shows or clears the bottom-centre prompt. Pass "" to hide it.
        public void SetPrompt(string text)
        {
            if (promptText != null)
            {
                promptText.text = text;
            }
        }

        // Shows a subtitle line above the prompt for a few seconds.
        public void ShowMessage(string message, float duration = 4f)
        {
            if (subtitleText == null)
            {
                return;
            }

            if (subtitleRoutine != null)
            {
                StopCoroutine(subtitleRoutine);
            }

            subtitleRoutine = StartCoroutine(ShowMessageRoutine(message, duration));
        }

        // Fades the screen to dark and shows an ending title and text. Stays until the game is closed.
        public void ShowEnding(string title, string body)
        {
            if (endingPanel == null)
            {
                return;
            }

            endingPanel.SetActive(true);
            endingTitleText.text = title;
            endingBodyText.text = body;
            StartCoroutine(FadeInEnding());
        }

        private IEnumerator FadeInEnding()
        {
            float alpha = 0f;
            while (alpha < 0.92f)
            {
                alpha += Time.deltaTime * 0.4f;
                endingPanelImage.color = new Color(0f, 0f, 0f, Mathf.Min(alpha, 0.92f));
                yield return null;
            }

            endingTitleText.color = SoftText;
            endingBodyText.color = MutedText;
        }

        private IEnumerator ShowMessageRoutine(string message, float duration)
        {
            subtitleText.text = message;
            yield return new WaitForSeconds(duration);
            subtitleText.text = "";
            subtitleRoutine = null;
        }

        private void HandleDebtChanged(int newDebt, TimeDebtStage stage)
        {
            RefreshDebt(newDebt);
        }

        private void RefreshDebt(int debt)
        {
            if (debtFill == null)
            {
                return;
            }

            float fraction = Mathf.Clamp01(debt / (float)TimeDebtManager.MaximumDebt);
            debtFill.sizeDelta = new Vector2(DebtBarWidth * fraction, DebtBarHeight);
            debtFillImage.color = StageColor(TimeDebtManager.GetStageFor(debt));
        }

        // Stable = cold blue-white, Fractured = amber, Unstable = red.
        private static Color StageColor(TimeDebtStage stage)
        {
            switch (stage)
            {
                case TimeDebtStage.Fractured:
                    return new Color(1f, 0.75f, 0.4f, 0.95f);
                case TimeDebtStage.Unstable:
                    return new Color(1f, 0.35f, 0.35f, 0.95f);
                default:
                    return new Color(0.7f, 0.85f, 1f, 0.9f);
            }
        }

        private void BuildInterface()
        {
            GameObject canvasObject = new GameObject("GameHUD Canvas", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);

            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            // LegacyRuntime.ttf is Unity's built-in font in Unity 2022.2 and later, including Unity 6.
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Transform canvasTransform = canvasObject.transform;

            // Top-left: game title.
            CreateText("Title", canvasTransform, font, "THE 25TH HOUR", 26, TextAnchor.UpperLeft, SoftText,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -30f), new Vector2(600f, 50f));

            // Top-left: small Time Debt label and bar.
            CreateText("Debt Label", canvasTransform, font, "TIME DEBT", 16, TextAnchor.UpperLeft, MutedText,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -88f), new Vector2(300f, 30f));

            Image barImage = CreateImage("Debt Bar", canvasTransform, BarBackground,
                new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(40f, -120f), new Vector2(DebtBarWidth, DebtBarHeight));
            RectTransform barBackground = barImage.rectTransform;

            Image fillImage = CreateImage("Debt Fill", barBackground, StageColor(TimeDebtStage.Stable),
                new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(0f, DebtBarHeight));
            debtFill = fillImage.rectTransform;
            debtFillImage = fillImage;

            // Top-right: the clock.
            CreateText("Clock", canvasTransform, font, "25:00", 56, TextAnchor.UpperRight, SoftText,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-40f, -30f), new Vector2(300f, 80f));

            // Bottom-centre: subtitles, then the interaction prompt underneath.
            subtitleText = CreateText("Subtitle", canvasTransform, font, "", 30, TextAnchor.LowerCenter, SoftText,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 190f), new Vector2(1200f, 120f));

            promptText = CreateText("Prompt", canvasTransform, font, "", 26, TextAnchor.LowerCenter, MutedText,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 120f), new Vector2(900f, 50f));

            // Full-screen ending panel. It stays hidden until ShowEnding is called.
            endingPanel = new GameObject("Ending Panel", typeof(RectTransform), typeof(Image));
            endingPanel.transform.SetParent(canvasTransform, false);
            RectTransform panelRect = endingPanel.GetComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;
            endingPanelImage = endingPanel.GetComponent<Image>();
            endingPanelImage.color = new Color(0f, 0f, 0f, 0f);

            endingTitleText = CreateText("Ending Title", endingPanel.transform, font, "", 56, TextAnchor.MiddleCenter,
                new Color(SoftText.r, SoftText.g, SoftText.b, 0f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 60f), new Vector2(1400f, 120f));

            endingBodyText = CreateText("Ending Body", endingPanel.transform, font, "", 28, TextAnchor.UpperCenter,
                new Color(MutedText.r, MutedText.g, MutedText.b, 0f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -60f), new Vector2(1200f, 300f));

            endingPanel.SetActive(false);
        }

        private static Text CreateText(string objectName, Transform parent, Font font, string content, int fontSize,
            TextAnchor alignment, Color color, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);

            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            Text text = textObject.GetComponent<Text>();
            text.font = font;
            text.text = content;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = color;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static Image CreateImage(string objectName, Transform parent, Color color,
            Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            GameObject imageObject = new GameObject(objectName, typeof(RectTransform), typeof(Image));
            imageObject.transform.SetParent(parent, false);

            RectTransform rect = imageObject.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            Image image = imageObject.GetComponent<Image>();
            image.color = color;
            return image;
        }
    }
}
