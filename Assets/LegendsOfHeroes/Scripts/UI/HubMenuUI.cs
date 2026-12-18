using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using LegendsOfHeroes.Economy;
using LegendsOfHeroes.Shop;
using LegendsOfHeroes.Events;
using LegendsOfHeroes.Heroes;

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
        private CelestialLuckyDraw celestialDraw;
        private HeroRoster heroRoster;
        private Text title;
        private Text balances;
        private RectTransform content;
        private Font font;
        private Camera heroPreviewCamera;
        private GameObject previewModel;
        private RenderTexture previewTexture;
        private GameObject previewLightObject;
        private string previewHeroId = "auren";
        private int roleFilter = -1;

        private void Awake()
        {
            wallet = FindObjectOfType<PlayerWallet>();
            if (wallet == null) wallet = new GameObject("PlayerWallet").AddComponent<PlayerWallet>();
            shop = FindObjectOfType<ShopSystem>();
            if (shop == null) shop = new GameObject("ShopSystem").AddComponent<ShopSystem>();
            heroRoster = FindObjectOfType<HeroRoster>();
            if (heroRoster == null) heroRoster = new GameObject("HeroRoster").AddComponent<HeroRoster>();
            celestialDraw = FindObjectOfType<CelestialLuckyDraw>();
            if (celestialDraw == null) celestialDraw = new GameObject("CelestialLuckyDraw").AddComponent<CelestialLuckyDraw>();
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

            string[] tabs = { "HOME", "HEROES", "SHOP", "EVENTS" };
            for (int i = 0; i < tabs.Length; i++)
            {
                int index = i;
                Button button = CreateButton(canvas.transform, tabs[i], new Vector2(0.04f + i * 0.115f, 0.75f), new Vector2(0.145f + i * 0.115f, 0.83f));
                button.onClick.AddListener(() => { if (index == 0) ShowHome(); else if (index == 1) ShowHeroes(); else if (index == 2) ShowShop(); else ShowEvents(); });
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
            Button practice = CreateButton(content, "ENTER PRACTICE ARENA", new Vector2(0.05f, 0.14f), new Vector2(0.42f, 0.31f));
            practice.onClick.AddListener(() => SceneManager.LoadScene("PracticeArena"));
        }

        private void ShowHeroes()
        {
            ClearContent();
            SetHeader();
            AddLine("CHOOSE YOUR HERO", 26, 35);
            AddLine("Filter by role • preview any hero • select heroes you own.", 14, 76);
            string[] filters = { "ALL", "VANGUARD", "ASSASSIN", "GUARDIAN", "MAGE", "MARKSMAN" };
            for (int i = 0; i < filters.Length; i++)
            {
                int filterIndex = i - 1;
                Button filterButton = CreateButton(content, filters[i], Vector2.zero, Vector2.zero);
                RectTransform filterRect = filterButton.GetComponent<RectTransform>();
                filterRect.anchorMin = filterRect.anchorMax = new Vector2(.035f + i * .097f, 1f);
                filterRect.pivot = new Vector2(0f, 1f);
                filterRect.anchoredPosition = new Vector2(0f, -105f);
                filterRect.sizeDelta = new Vector2(105f, 38f);
                filterButton.GetComponent<Image>().color = roleFilter == filterIndex ? new Color(.30f,.43f,.68f,1f) : new Color(.12f,.17f,.28f,1f);
                filterButton.onClick.AddListener(() => { roleFilter = filterIndex; ShowHeroes(); });
            }

            HeroDefinition[] roster = heroRoster.Heroes;
            HeroDefinition previewHero = heroRoster.Get(previewHeroId);
            if (previewHero == null) previewHero = heroRoster.Get(heroRoster.SelectedHeroId);
            if (previewHero != null) BuildHeroPreview(previewHero);

            int visibleIndex = 0;
            for (int i = 0; i < roster.Length; i++)
            {
                HeroDefinition hero = roster[i];
                if (roleFilter >= 0 && (int)hero.role != roleFilter) continue;
                int y = 158 + visibleIndex * 82;
                visibleIndex++;
                Image card = CreateImage(content, "Hero Card " + hero.displayName, new Color(0.11f, 0.14f, 0.23f, 1f));
                RectTransform cardRt = card.rectTransform;
                cardRt.anchorMin = new Vector2(0.035f, 1f); cardRt.anchorMax = new Vector2(0.60f, 1f);
                cardRt.pivot = new Vector2(0.5f, 1f); cardRt.anchoredPosition = new Vector2(0, -y); cardRt.sizeDelta = new Vector2(0, 72);
                Image accent = CreateImage(card.transform, "Role Accent", hero.accent);
                accent.rectTransform.anchorMin = new Vector2(0, 0); accent.rectTransform.anchorMax = new Vector2(0, 1);
                accent.rectTransform.sizeDelta = new Vector2(7, 0); accent.rectTransform.anchoredPosition = Vector2.zero;
                string state = heroRoster.IsSelected(hero.id) ? "ACTIVE" : (hero.goldCost == 0 ? "FREE" : hero.goldCost + " GOLD");
                Text info = CreateText(card.transform, hero.displayName + "  •  " + hero.role.ToString().ToUpperInvariant() + "  •  " + state + "
" + hero.tagline, 13, TextAnchor.MiddleLeft);
                info.rectTransform.anchorMin = new Vector2(0.035f, 0); info.rectTransform.anchorMax = new Vector2(0.65f, 1);
                info.rectTransform.offsetMin = new Vector2(8, 0); info.rectTransform.offsetMax = Vector2.zero;
                Button view = CreateButton(card.transform, "VIEW", new Vector2(.66f,.18f), new Vector2(.81f,.82f));
                view.onClick.AddListener(() => { previewHeroId = hero.id; ShowHeroes(); });
                Button select = CreateButton(card.transform, heroRoster.IsSelected(hero.id) ? "ACTIVE" : "SELECT", new Vector2(.82f,.18f), new Vector2(.99f,.82f));
                select.interactable = !heroRoster.IsSelected(hero.id) && (hero.goldCost == 0 || shop.IsOwned("hero_" + hero.id));
                select.onClick.AddListener(() => { heroRoster.Select(hero.id); previewHeroId = hero.id; ShowHeroes(); });
            }
            if (visibleIndex == 0) AddLine("No heroes in this role yet.", 16, 190);
        }

        private void BuildHeroPreview(HeroDefinition hero)
        {
            Image previewPanel=CreateImage(content,"3D Hero Preview Panel",new Color(.035f,.05f,.095f,1f));
            RectTransform panel=previewPanel.rectTransform; panel.anchorMin=new Vector2(.63f,.08f); panel.anchorMax=new Vector2(.97f,.91f); panel.offsetMin=Vector2.zero; panel.offsetMax=Vector2.zero;
            GameObject imageObject=new GameObject("Hero 3D Render",typeof(RectTransform),typeof(RawImage)); imageObject.transform.SetParent(previewPanel.transform,false);
            RawImage image=imageObject.GetComponent<RawImage>(); RectTransform imageRect=image.rectTransform; imageRect.anchorMin=new Vector2(.02f,.44f); imageRect.anchorMax=new Vector2(.98f,.98f); imageRect.offsetMin=Vector2.zero; imageRect.offsetMax=Vector2.zero;
            if(previewTexture!=null){previewTexture.Release();Destroy(previewTexture);} previewTexture=new RenderTexture(512,512,16,RenderTextureFormat.ARGB32); previewTexture.name="Hero Preview Texture"; image.texture=previewTexture;
            if(previewModel!=null) Destroy(previewModel); previewModel=HeroVisualFactory.Create(hero.id); previewModel.name="Hero Selection Preview"; previewModel.transform.position=new Vector3(1000f,0f,1000f); previewModel.transform.rotation=Quaternion.identity; HeroSkinSystem.Apply(previewModel,hero.id,HeroSkinSystem.GetSelectedSkinId(hero.id)); SetLayerRecursively(previewModel,30);
            if(heroPreviewCamera==null){
                GameObject cameraObject=new GameObject("Hero Preview Camera"); heroPreviewCamera=cameraObject.AddComponent<Camera>(); heroPreviewCamera.clearFlags=CameraClearFlags.SolidColor; heroPreviewCamera.backgroundColor=new Color(.035f,.05f,.095f,1f); heroPreviewCamera.fieldOfView=32f; heroPreviewCamera.nearClipPlane=.1f; heroPreviewCamera.farClipPlane=20f; heroPreviewCamera.cullingMask=1<<30;
                cameraObject.transform.position=new Vector3(1000f,1.35f,1005.5f); cameraObject.transform.LookAt(new Vector3(1000f,1.25f,1000f));
                previewLightObject=new GameObject("Hero Preview Key Light"); Light previewLight=previewLightObject.AddComponent<Light>(); previewLight.type=LightType.Directional; previewLight.intensity=1.35f; previewLightObject.transform.rotation=Quaternion.Euler(35f,-25f,0f);
            }
            heroPreviewCamera.targetTexture=previewTexture;
            heroPreviewCamera.enabled=true;
            Text name=CreateText(previewPanel.transform,hero.displayName.ToUpperInvariant(),22,TextAnchor.MiddleCenter); name.rectTransform.anchorMin=new Vector2(.03f,.395f); name.rectTransform.anchorMax=new Vector2(.97f,.435f); name.rectTransform.offsetMin=Vector2.zero; name.rectTransform.offsetMax=Vector2.zero;
            string equippedSkin=HeroSkinSystem.GetSelectedSkinId(hero.id);
            Text skinTitle=CreateText(previewPanel.transform,"SKIN  •  "+HeroSkinSystem.GetSkinName(hero.id,equippedSkin),11,TextAnchor.MiddleCenter); skinTitle.color=new Color(.72f,.85f,1f); skinTitle.rectTransform.anchorMin=new Vector2(.04f,.35f); skinTitle.rectTransform.anchorMax=new Vector2(.96f,.39f); skinTitle.rectTransform.offsetMin=Vector2.zero; skinTitle.rectTransform.offsetMax=Vector2.zero;
            AddSkinOption(previewPanel.transform,hero.id,"default",new Vector2(.025f,.30f),new Vector2(.335f,.34f));
            AddSkinOption(previewPanel.transform,hero.id,"epic",new Vector2(.345f,.30f),new Vector2(.655f,.34f));
            AddSkinOption(previewPanel.transform,hero.id,"collector",new Vector2(.665f,.30f),new Vector2(.975f,.34f));
            AddSkinOption(previewPanel.transform,hero.id,"event",new Vector2(.18f,.255f),new Vector2(.49f,.295f));
            AddSkinOption(previewPanel.transform,hero.id,"celestial",new Vector2(.51f,.255f),new Vector2(.82f,.295f));
            Text role=CreateText(previewPanel.transform,hero.role.ToString().ToUpperInvariant(),13,TextAnchor.MiddleCenter); role.color=hero.accent; role.rectTransform.anchorMin=new Vector2(.03f,.205f); role.rectTransform.anchorMax=new Vector2(.97f,.245f); role.rectTransform.offsetMin=Vector2.zero; role.rectTransform.offsetMax=Vector2.zero;
            int masteryLevel=HeroMasterySystem.Level(hero.id); int masteryXp=HeroMasterySystem.ExperienceIntoLevel(hero.id); int masteryNext=HeroMasterySystem.ExperienceToNext(hero.id);
            Text mastery=CreateText(previewPanel.transform,masteryNext>0?"MASTERY  LV. "+masteryLevel+"   •   "+masteryXp+" / "+masteryNext+" XP":"MASTERY  LV. 10   •   MAX",11,TextAnchor.MiddleCenter);
            mastery.color=new Color(1f,.82f,.38f); mastery.rectTransform.anchorMin=new Vector2(.03f,.16f); mastery.rectTransform.anchorMax=new Vector2(.97f,.205f); mastery.rectTransform.offsetMin=Vector2.zero; mastery.rectTransform.offsetMax=Vector2.zero;
            Image masteryTrack=CreateImage(previewPanel.transform,"Mastery Progress Track",new Color(.12f,.15f,.22f,1f)); masteryTrack.rectTransform.anchorMin=new Vector2(.12f,.145f); masteryTrack.rectTransform.anchorMax=new Vector2(.88f,.16f); masteryTrack.rectTransform.offsetMin=Vector2.zero; masteryTrack.rectTransform.offsetMax=Vector2.zero;
            Image masteryFill=CreateImage(masteryTrack.transform,"Mastery Progress Fill",new Color(1f,.72f,.22f,1f)); masteryFill.rectTransform.anchorMin=Vector2.zero; masteryFill.rectTransform.anchorMax=new Vector2(masteryNext>0?Mathf.Clamp01((float)masteryXp/masteryNext):1f,1f); masteryFill.rectTransform.offsetMin=masteryFill.rectTransform.offsetMax=Vector2.zero;
            Text abilities=CreateText(previewPanel.transform,GetAbilityDetails(hero.id),11,TextAnchor.MiddleCenter); abilities.rectTransform.anchorMin=new Vector2(.04f,.015f); abilities.rectTransform.anchorMax=new Vector2(.96f,.14f); abilities.rectTransform.offsetMin=Vector2.zero; abilities.rectTransform.offsetMax=Vector2.zero;
        }
        private void AddSkinOption(Transform parent,string heroId,string tier,Vector2 min,Vector2 max)
        {
            string skinId=HeroSkinSystem.GetSkinId(heroId,tier);
            bool isDefault=tier=="default";
            bool owned=isDefault||shop.IsOwned(skinId);
            ShopItem item=isDefault?null:shop.GetItem(skinId);
            string label=isDefault?"DEFAULT":tier.ToUpperInvariant();
            
            if(tier=="celestial") label="CELESTIAL";
            if(tier=="default") label=HeroSkinSystem.GetSelectedSkinId(heroId)==HeroSkinSystem.GetDefaultSkinId(heroId)?"DEFAULT • EQUIPPED":"DEFAULT";
            else if(owned) label=HeroSkinSystem.GetSelectedSkinId(heroId)==skinId?"EQUIPPED": "EQUIP "+label;
            else if(tier=="celestial") label="1,500 CELESTIAL COINS";
            else if(tier=="collector") label=label+" • 500 EVENT TOKENS";
            else if(tier=="event") label=label+" • 100 EVENT TOKENS";
            else if(tier=="celestial") label=label+" • LUCKY DRAW ONLY";
            else if(item!=null) label=label+" • "+item.price+" DIAMONDS";
            Button button=CreateButton(parent,label,min,max);
            Text buttonText=button.GetComponentInChildren<Text>(); if(buttonText!=null) buttonText.fontSize=10;
            button.onClick.AddListener(()=>
            {
                if(isDefault){HeroSkinSystem.Equip(heroId,HeroSkinSystem.GetDefaultSkinId(heroId));ShowHeroes();return;}
                if(shop.IsOwned(skinId)){HeroSkinSystem.Equip(heroId,skinId);ShowHeroes();return;}
                if(tier=="celestial" && celestialDraw.Redeem(heroId,shop)){HeroSkinSystem.Equip(heroId,skinId);ShowHeroes();return;}
                if(tier=="collector" || tier=="event"){ShowEvents();return;}
                SetHeader();
            });
        }
        private static string GetAbilityDetails(string id)
        {
            switch ((id ?? "").ToLowerInvariant())
            {
                case "nyx": return "VEIL STEP • Dash toward a target and strike.
RIFT MARK • Damage enemies around the marked target.
NIGHTFALL • Heavy area burst around the target.";
                case "bram": return "BULWARK • Strike a target and restore health.
GROUNDING ROAR • Damage nearby enemies and heal.
SANCTUARY • Large burst that also restores health.";
                case "lyra": return "ARC SPARK • Launch an arcane strike at range.
ASTRAL FIELD • Damage enemies in an area.
COMET RAIN • Powerful large-area magic burst.";
                case "kael": return "QUICKDRAW • Fire a focused ranged strike.
PINPOINT • Damage enemies around the target.
STORM VOLLEY • Powerful area volley.";
                default: return "IRON RUSH • Dash into a target and strike.
AEGIS PULSE • Damage enemies around the target.
LAST STAND • Powerful area strike.";
            }
        }

        private void LateUpdate(){if(previewModel!=null) previewModel.transform.Rotate(Vector3.up,22f*Time.unscaledDeltaTime,Space.World);}
        private static void SetLayerRecursively(GameObject target,int layer){target.layer=layer;foreach(Transform child in target.transform) SetLayerRecursively(child.gameObject,layer);}
        private void OnDestroy(){if(heroPreviewCamera!=null) Destroy(heroPreviewCamera.gameObject);if(previewLightObject!=null) Destroy(previewLightObject);if(previewModel!=null) Destroy(previewModel);if(previewTexture!=null){previewTexture.Release();Destroy(previewTexture);}}
        private void ShowShop()
        {
            ClearContent();
            SetHeader();
            AddLine("HERO & COSMETIC SHOP", 26, 105);
            RectTransform viewport = new GameObject("Shop Scroll Viewport", typeof(RectTransform), typeof(Image), typeof(Mask)).GetComponent<RectTransform>();
            viewport.SetParent(content, false); viewport.anchorMin = new Vector2(.03f,.03f); viewport.anchorMax = new Vector2(.97f,.78f); viewport.offsetMin = Vector2.zero; viewport.offsetMax = Vector2.zero;
            Image viewportImage = viewport.GetComponent<Image>(); viewportImage.color = new Color(1f,1f,1f,.025f); viewport.GetComponent<Mask>().showMaskGraphic = false;
            RectTransform listContent = new GameObject("Shop Scroll Content", typeof(RectTransform)).GetComponent<RectTransform>();
            listContent.SetParent(viewport, false); listContent.anchorMin = new Vector2(0f,1f); listContent.anchorMax = new Vector2(1f,1f); listContent.pivot = new Vector2(.5f,1f);
            int count = shop.Catalog.Count; listContent.sizeDelta = new Vector2(0f, count * 66f + 12f);
            ScrollRect scroll = content.gameObject.AddComponent<ScrollRect>(); scroll.viewport = viewport; scroll.content = listContent; scroll.horizontal = false; scroll.vertical = true; scroll.movementType = ScrollRect.MovementType.Clamped; scroll.scrollSensitivity = 34f;
            int y = 10;
            foreach (ShopItem item in shop.Catalog)
            {
                string tier = item.kind == ShopItemKind.Skin && item.skinRarity != SkinRarity.None ? "[" + item.skinRarity.ToString().ToUpperInvariant() + "] " : "";
                string status = shop.IsOwned(item.id) ? "OWNED" : item.skinRarity == SkinRarity.Celestial ? "MASTERY LV. 10 REWARD" : (item.skinRarity == SkinRarity.Collector || item.skinRarity == SkinRarity.Event) ? "EVENT REWARD ONLY" : item.price == 0 ? "FREE" : item.price + " DIAMONDS";
                Button button = CreateButton(listContent, tier + item.displayName + "  •  " + status, new Vector2(0.02f, 1f), new Vector2(0.98f, 1f));
                button.GetComponent<RectTransform>().pivot = new Vector2(.5f,1f); button.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f,-y); button.GetComponent<RectTransform>().sizeDelta = new Vector2(0f,58f);
                button.onClick.AddListener(() => { shop.TryPurchase(item.id); ShowShop(); });
                y += 66;
            }
        }
        private void ShowEvents()
        {
            ClearContent();
            SetHeader();
            AddLine("LIVE EVENT REWARDS  •  TOKENS: " + wallet.EventTokens, 26, 105);
            AddLine("Collector: 500 event tokens • Event: 100 event tokens.", 13, 145);
            AddLine("Celestial Draw: 50 Diamonds per roll • receive 1–10 Celestial Coins.", 13, 170);
            AddLine("Redeem a Celestial skin for 1,500 Celestial Coins.", 13, 195);
            Button roll = CreateButton(content, "ROLL CELESTIAL DRAW  •  50 DIAMONDS", new Vector2(.04f,1f), new Vector2(.48f,1f));
            roll.GetComponent<RectTransform>().pivot=new Vector2(.5f,1f); roll.GetComponent<RectTransform>().anchoredPosition=new Vector2(0,-230); roll.GetComponent<RectTransform>().sizeDelta=new Vector2(0,54);
            roll.onClick.AddListener(()=>{int won=celestialDraw.Roll(); AddLine(won<0?"NOT ENOUGH DIAMONDS":"YOU WON "+won+" CELESTIAL COINS!",18,285); SetHeader();});
            Button redeem = CreateButton(content, "REDEEM CELESTIAL SKIN  •  1,500 COINS", new Vector2(.52f,1f), new Vector2(.96f,1f));
            redeem.GetComponent<RectTransform>().pivot=new Vector2(.5f,1f); redeem.GetComponent<RectTransform>().anchoredPosition=new Vector2(0,-230); redeem.GetComponent<RectTransform>().sizeDelta=new Vector2(0,54);
            string celestialHero = heroRoster.SelectedHeroId;
            redeem.interactable=wallet.CelestialCoins>=1500 && !shop.IsOwned("skin_"+celestialHero+"_celestial");
            redeem.onClick.AddListener(()=>{if(celestialDraw.Redeem(celestialHero,shop)){HeroSkinSystem.Equip(celestialHero,"skin_"+celestialHero+"_celestial");ShowEvents();}});
            string eventHero = heroRoster.SelectedHeroId;
            Button eventSkin = CreateButton(content, "EVENT SKIN  •  100 TOKENS", new Vector2(.04f,1f), new Vector2(.48f,1f));
            eventSkin.GetComponent<RectTransform>().pivot=new Vector2(.5f,1f); eventSkin.GetComponent<RectTransform>().anchoredPosition=new Vector2(0,-185); eventSkin.GetComponent<RectTransform>().sizeDelta=new Vector2(0,54);
            eventSkin.interactable=wallet.EventTokens>=100 && !shop.IsOwned("skin_"+eventHero+"_event");
            eventSkin.onClick.AddListener(()=>{if(eventsManager.TryClaimSkinEventReward(eventHero,"event",shop)){HeroSkinSystem.Equip(eventHero,"skin_"+eventHero+"_event");ShowEvents();}});
            Button collectorSkin = CreateButton(content, "COLLECTOR SKIN  •  500 TOKENS", new Vector2(.52f,1f), new Vector2(.96f,1f));
            collectorSkin.GetComponent<RectTransform>().pivot=new Vector2(.5f,1f); collectorSkin.GetComponent<RectTransform>().anchoredPosition=new Vector2(0,-185); collectorSkin.GetComponent<RectTransform>().sizeDelta=new Vector2(0,54);
            collectorSkin.interactable=wallet.EventTokens>=500 && !shop.IsOwned("skin_"+eventHero+"_collector");
            collectorSkin.onClick.AddListener(()=>{if(eventsManager.TryClaimSkinEventReward(eventHero,"collector",shop)){HeroSkinSystem.Equip(eventHero,"skin_"+eventHero+"_collector");ShowEvents();}});
            Button daily = CreateButton(content, eventsManager.CanClaimDailyReward() ? "CLAIM DAILY REWARD  •  300 DIAMONDS + 1 EVENT TOKEN" : "DAILY REWARD CLAIMED", new Vector2(0.04f, 1f), new Vector2(0.96f, 1f));
            daily.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 1f);
            daily.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -145);
            daily.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 58);
            daily.interactable = eventsManager.CanClaimDailyReward();
            daily.onClick.AddListener(() => { eventsManager.TryClaimDailyReward(); ShowEvents(); });

            int y = 340;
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
            balances.text = "DIAMONDS  " + wallet.Diamonds + "     EVENT TOKENS  " + wallet.EventTokens + "     CELESTIAL COINS  " + wallet.CelestialCoins;
        }

        private void ClearContent()
        {
            if(heroPreviewCamera!=null) heroPreviewCamera.enabled=false;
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
