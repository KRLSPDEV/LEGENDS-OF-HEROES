using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using LegendsOfHeroes.Economy;
using LegendsOfHeroes.Shop;
using LegendsOfHeroes.Events;

namespace LegendsOfHeroes.UI
{
    /// <summary>
    /// Runtime prototype hub UI. Add this component to an empty GameObject in a scene.
    /// It creates its own Canvas and local demo managers.
    /// </summary>
    public sealed class HubMenuUI : MonoBehaviour
    {
        private PlayerWallet wallet;
        private ShopSystem shop;
        private GameEventsManager eventsManager;
        private Text title;
        private Text balances;
        private RectTransform content;
        private Font font;

        private void Awake()
        {
            wallet = FindObjectOfType<PlayerWallet>();
            if (wallet == null) wallet = new GameObject("PlayerWallet").AddComponent<PlayerWallet>();
            shop = FindObjectOfType<ShopSystem>();
            if (shop == null) shop = new GameObject("ShopSystem").AddComponent<ShopSystem>();
            eventsManager = FindObjectOfType<GameEventsManager>();
            if (eventsManager == null) eventsManager = new GameObject("GameEventsManager").AddComponent<GameEventsManager>();
        }

        private void Start()
        {
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            BuildCanvas();
            ShowHome();
        }

        private void BuildCanvas()
        {
            if (FindObjectOfType<EventSystem>() == null)
            {
                GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            }

            GameObject canvasObject = new GameObject("LEGENDS Hub Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600, 900);
            scaler.matchWidthOrHeight = 0.5f;

            Image backdrop = CreateImage(canvas.transform, "Backdrop", new Color(0.035f, 0.045f, 0.09f, 1f));
            Stretch(backdrop.rectTransform);

            title = CreateText(canvas.transform, "LEGENDS OF HEROES", 34, TextAnchor.MiddleLeft);
            title.rectTransform.anchorMin = new Vector2(0.04f, 0.84f);
            title.rectTransform.anchorMax = new Vector2(0.6f, 0.98f);
            title.rectTransform.offsetMin = Vector2.zero;
            title.rectTransform.offsetMax = Vector2.zero;

            balances = CreateText(canvas.transform, "", 20, TextAnchor.MiddleRight);
            balances.rectTransform.anchorMin = new Vector2(0.62f, 0.86f);
            balances.rectTransform.anchorMax = new Vector2(0.96f, 0.97f);
            balances.rectTransform.offsetMin = Vector2.zero;
            balances.rectTransform.offsetMax = Vector2.zero;

            string[] tabs = { "HOME", "SHOP", "EVENTS" };
            for (int i = 0; i < tabs.Length; i++)
            {
                int index = i;
                Button button = CreateButton(canvas.transform, tabs[i], new Vector2(0.04f + i * 0.13f, 0.75f), new Vector2(0.16f + i * 0.13f, 0.83f));
                button.onClick.AddListener(() => { if (index == 0) ShowHome(); else if (index == 1) ShowShop(); else ShowEvents(); });
            }

            Image contentBackground = CreateImage(canvas.transform, "Content Panel", new Color(0.075f, 0.09f, 0.16f, 0.96f));
            content = contentBackground.rectTransform;
            content.anchorMin = new Vector2(0.04f, 0.07f);
            content.anchorMax = new Vector2(0.96f, 0.72f);
            content.offsetMin = Vector2.zero;
            content.offsetMax = Vector2.zero;
        }

        private void ShowHome()
        {
            ClearContent();
            SetHeader();
            AddLine("Welcome, Hero", 30, 90);
            AddLine("Your journey begins in the Arena.", 20, 35);
            AddLine("Choose SHOP to unlock heroes and cosmetics, or EVENTS to earn rewards.", 18, -15);
        }

        private void ShowShop()
        {
            ClearContent();
            SetHeader();
            AddLine("HERO & COSMETIC SHOP", 26, 105);
            int y = 50;
            foreach (ShopItem item in shop.Catalog)
            {
                string status = shop.IsOwned(item.id) ? "OWNED" : item.price == 0 ? "FREE" : item.price + " " + item.currency;
                Button button = CreateButton(content, item.displayName + "  •  " + status, new Vector2(0.04f, 0f), new Vector2(0.96f, 0f));
                button.GetComponent<RectTransform>().anchorMin = new Vector2(0.04f, 1f);
                button.GetComponent<RectTransform>().anchorMax = new Vector2(0.96f, 1f);
                button.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 1f);
                button.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -y);
                button.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 58);
                button.onClick.AddListener(() => { shop.TryPurchase(item.id); ShowShop(); });
                y += 68;
            }
            AddLine("Prototype shop uses local demo currency only.", 15, -Mathf.Min(y + 5, 330));
        }

        private void ShowEvents()
        {
            ClearContent();
            SetHeader();
            AddLine("DAILY REWARD", 26, 105);
            Button daily = CreateButton(content, eventsManager.CanClaimDailyReward() ? "CLAIM DAILY REWARD  •  300 GOLD + 1 TICKET" : "DAILY REWARD CLAIMED", new Vector2(0.04f, 1f), new Vector2(0.96f, 1f));
            daily.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 1f);
            daily.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -145);
            daily.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 58);
            daily.interactable = eventsManager.CanClaimDailyReward();
            daily.onClick.AddListener(() => { eventsManager.TryClaimDailyReward(); ShowEvents(); });

            int y = 230;
            foreach (MissionDefinition mission in eventsManager.Missions)
            {
                int progress = eventsManager.GetProgress(mission.id);
                bool claimed = eventsManager.IsClaimed(mission.id);
                string label = mission.title + "  •  " + progress + "/" + mission.target + "  •  " +
                    (claimed ? "CLAIMED" : progress >= mission.target ? "CLAIM " + mission.goldReward + " GOLD" : mission.description);
                Button button = CreateButton(content, label, new Vector2(0.04f, 1f), new Vector2(0.96f, 1f));
                button.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 1f);
                button.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -y);
                button.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 58);
                button.interactable = !claimed && progress >= mission.target;
                button.onClick.AddListener(() => { eventsManager.TryClaimMission(mission.id); ShowEvents(); });
                y += 68;
            }
        }

        private void SetHeader()
        {
            balances.text = "GOLD  " + wallet.Gold + "     TICKETS  " + wallet.Tickets + "     FRAGMENTS  " + wallet.HeroFragments;
        }

        private void ClearContent()
        {
            for (int i = content.childCount - 1; i >= 0; i--) Destroy(content.GetChild(i).gameObject);
        }

        private void AddLine(string value, int size, float y)
        {
            Text text = CreateText(content, value, size, TextAnchor.MiddleLeft);
            RectTransform rt = text.rectTransform;
            rt.anchorMin = new Vector2(0.05f, 1f);
            rt.anchorMax = new Vector2(0.95f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0, -y);
            rt.sizeDelta = new Vector2(0, 48);
        }

        private Text CreateText(Transform parent, string value, int size, TextAnchor anchor)
        {
            GameObject go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            Text text = go.GetComponent<Text>();
            text.font = font;
            text.text = value;
            text.fontSize = size;
            text.color = Color.white;
            text.alignment = anchor;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private Image CreateImage(Transform parent, string name, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Image image = go.GetComponent<Image>();
            image.color = color;
            return image;
        }

        private Button CreateButton(Transform parent, string label, Vector2 min, Vector2 max)
        {
            Image image = CreateImage(parent, "Button - " + label, new Color(0.16f, 0.24f, 0.42f, 1f));
            RectTransform rt = image.rectTransform;
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.sizeDelta = new Vector2(0, 58);
            Button button = image.gameObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(0.27f, 0.39f, 0.64f);
            colors.pressedColor = new Color(0.11f, 0.17f, 0.3f);
            button.colors = colors;
            Text text = CreateText(image.transform, label, 18, TextAnchor.MiddleCenter);
            Stretch(text.rectTransform);
            return button;
        }

        private void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
