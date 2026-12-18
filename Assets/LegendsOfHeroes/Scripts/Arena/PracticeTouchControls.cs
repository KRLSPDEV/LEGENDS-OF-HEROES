using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace LegendsOfHeroes.Arena
{
    /// <summary>Runtime touch HUD: left movement stick, right-side camera drag, and three skill buttons.</summary>
    public sealed class PracticeTouchControls : MonoBehaviour
    {
        private Font font;
        private PracticeArenaController player;
        private RectTransform lookArea;

        private void Start()
        {
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            GameObject canvasObject = new GameObject("Practice Touch HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600, 900);
            scaler.matchWidthOrHeight = 0.5f;

            if (FindObjectOfType<EventSystem>() == null)
                new GameObject("Practice EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            Image stickBase = MakeImage(canvas.transform, "Move Stick", new Color(0.08f, 0.12f, 0.2f, 0.58f));
            RectTransform stickRect = stickBase.rectTransform;
            stickRect.anchorMin = new Vector2(0.05f, 0.08f);
            stickRect.anchorMax = new Vector2(0.05f, 0.08f);
            stickRect.pivot = new Vector2(0.5f, 0.5f);
            stickRect.sizeDelta = new Vector2(190, 190);
            StickInput stick = stickBase.gameObject.AddComponent<StickInput>();

            Image knob = MakeImage(stickBase.transform, "Stick Knob", new Color(0.55f, 0.68f, 0.88f, 0.82f));
            knob.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            knob.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            knob.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            knob.rectTransform.sizeDelta = new Vector2(78, 78);
            stick.Initialize(knob.rectTransform);

            Image look = MakeImage(canvas.transform, "Camera Look Area", new Color(1, 1, 1, 0.001f));
            lookArea = look.rectTransform;
            lookArea.anchorMin = new Vector2(0.48f, 0.2f);
            lookArea.anchorMax = new Vector2(0.98f, 0.88f);
            lookArea.offsetMin = Vector2.zero;
            lookArea.offsetMax = Vector2.zero;
            look.gameObject.AddComponent<LookDragInput>();

            Button back = MakeButton(canvas.transform, "BACK TO HUB");
            RectTransform backRect = back.GetComponent<RectTransform>();
            backRect.anchorMin = new Vector2(0.03f, 0.93f);
            backRect.anchorMax = new Vector2(0.03f, 0.93f);
            backRect.pivot = new Vector2(0f, 0.5f);
            backRect.sizeDelta = new Vector2(190, 54);
            back.onClick.AddListener(() => SceneManager.LoadScene("Lobby"));

            string[] labels = { "SKILL 1", "SKILL 2", "ULTIMATE" };
            for (int i = 0; i < labels.Length; i++)
            {
                int slot = i;
                Button button = MakeButton(canvas.transform, labels[i]);
                RectTransform rt = button.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.76f + i * 0.075f, 0.08f);
                rt.anchorMax = new Vector2(0.76f + i * 0.075f, 0.08f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(105, 72);
                button.onClick.AddListener(() =>
                {
                    if (player == null) player = FindObjectOfType<PracticeArenaController>();
                    if (player != null) player.UseSkill(slot);
                });
            }
        }

        private void Update()
        {
            if (player == null) player = FindObjectOfType<PracticeArenaController>();
            LookDragInput drag = lookArea != null ? lookArea.GetComponent<LookDragInput>() : null;
            if (drag != null && player != null && drag.Consume(out Vector2 delta))
                player.SetLookInput(delta);
        }

        private Image MakeImage(Transform parent, string name, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Image image = go.GetComponent<Image>();
            image.color = color;
            return image;
        }

        private Button MakeButton(Transform parent, string label)
        {
            Image image = MakeImage(parent, label, new Color(0.15f, 0.23f, 0.38f, 0.86f));
            Button button = image.gameObject.AddComponent<Button>();
            Text text = new GameObject("Label", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            text.transform.SetParent(image.transform, false);
            text.font = font;
            text.text = label;
            text.fontSize = 15;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            RectTransform rt = text.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return button;
        }

        private sealed class StickInput : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
        {
            private RectTransform root;
            private RectTransform knob;
            private PracticeArenaController controller;
            private float radius;

            public void Initialize(RectTransform knobTransform)
            {
                root = (RectTransform)transform;
                knob = knobTransform;
                radius = 65f;
            }

            public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);
            public void OnDrag(PointerEventData eventData)
            {
                if (knob == null) return;
                if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(root, eventData.position, eventData.pressEventCamera, out Vector2 local)) return;
                Vector2 value = Vector2.ClampMagnitude(local / radius, 1f);
                knob.anchoredPosition = value * radius;
                if (controller == null) controller = FindObjectOfType<PracticeArenaController>();
                if (controller != null) controller.SetMoveInput(value);
            }
            public void OnPointerUp(PointerEventData eventData)
            {
                if (knob != null) knob.anchoredPosition = Vector2.zero;
                if (controller == null) controller = FindObjectOfType<PracticeArenaController>();
                if (controller != null) controller.ResetMoveInput();
            }
        }

        private sealed class LookDragInput : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
        {
            private Vector2 delta;
            private bool dragging;
            public void OnPointerDown(PointerEventData eventData) { dragging = true; }
            public void OnDrag(PointerEventData eventData) { delta += eventData.delta; }
            public void OnPointerUp(PointerEventData eventData) { dragging = false; }
            public bool Consume(out Vector2 value)
            {
                value = delta;
                delta = Vector2.zero;
                return dragging && value.sqrMagnitude > 0.01f;
            }
        }
    }
}