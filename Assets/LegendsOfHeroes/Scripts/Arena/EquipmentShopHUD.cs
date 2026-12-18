using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace LegendsOfHeroes.Arena
{
    /// <summary>Touch-first in-match equipment shop panel.</summary>
    public sealed class EquipmentShopHUD : MonoBehaviour
    {
        private MatchEquipmentSystem equipment;
        private Font font;
        private Text goldText;
        private GameObject panel;
        private bool built;

        private void Start()
        {
            font=Resources.GetBuiltinResource<Font>("Arial.ttf");
            if(FindObjectOfType<EventSystem>()==null) new GameObject("Equipment Shop EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
            Build();
        }

        private void Update()
        {
            if(equipment==null)
            {
                PracticeArenaController player=FindObjectOfType<PracticeArenaController>();
                if(player!=null)
                {
                    equipment=player.GetComponent<MatchEquipmentSystem>();
                    if(equipment!=null) equipment.Changed+=Refresh;
                }
            }
            if(goldText!=null && equipment!=null) goldText.text="MATCH GOLD  "+Mathf.FloorToInt(equipment.Gold);
        }

        private void Build()
        {
            if(built)return; built=true;
            GameObject canvasObject=new GameObject("Equipment Shop HUD",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            Canvas canvas=canvasObject.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler=canvasObject.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1600,900);scaler.matchWidthOrHeight=.5f;

            Button open=ButtonAt(canvas.transform,"EQUIPMENT",new Vector2(.88f,.91f),new Vector2(150,58));
            open.onClick.AddListener(()=>{if(panel!=null)panel.SetActive(!panel.activeSelf);Refresh();});

            panel=new GameObject("Equipment Shop Panel",typeof(RectTransform),typeof(Image));
            panel.transform.SetParent(canvas.transform,false);
            RectTransform pr=panel.GetComponent<RectTransform>();pr.anchorMin=pr.anchorMax=new Vector2(.5f,.5f);pr.pivot=new Vector2(.5f,.5f);pr.sizeDelta=new Vector2(1120,650);
            panel.GetComponent<Image>().color=new Color(.035f,.055f,.10f,.97f);

            Text title=TextAt(panel.transform,"BATTLE EQUIPMENT",30,new Vector2(.04f,.87f),new Vector2(.52f,.98f),TextAnchor.MiddleLeft);
            goldText=TextAt(panel.transform,"MATCH GOLD  600",22,new Vector2(.58f,.87f),new Vector2(.83f,.98f),TextAnchor.MiddleRight);
            Button close=ButtonAt(panel.transform,"CLOSE",new Vector2(.86f,.88f),new Vector2(130,52));
            close.onClick.AddListener(()=>panel.SetActive(false));

            Text hint=TextAt(panel.transform,"Tap an item to purchase. Sell equipped items from the six slots below for 60% of their cost.",15,new Vector2(.04f,.78f),new Vector2(.95f,.86f),TextAnchor.MiddleLeft);

            MatchEquipmentSystem temp=FindObjectOfType<MatchEquipmentSystem>();
            var items=temp!=null?temp.GetCatalog():null;
            if(items!=null)
            {
                int i=0;
                foreach(MatchEquipmentItem item in items)
                {
                    int col=i%3,row=i/3;
                    float x=.04f+col*.315f, y=.75f-row*.145f;
                    Button b=ButtonAt(panel.transform,item.title+"\n"+item.description+"  •  "+item.cost+"G",new Vector2(x,y-.12f),new Vector2(300,88));
                    string id=item.id;
                    b.onClick.AddListener(()=>{if(equipment!=null)equipment.TryBuy(id);Refresh();});
                    i++;
                }
            }

            Text slotsTitle=TextAt(panel.transform,"YOUR SIX EQUIPMENT SLOTS  •  TAP TO SELL",17,new Vector2(.04f,.17f),new Vector2(.95f,.25f),TextAnchor.MiddleLeft);
            for(int slot=0;slot<MatchEquipmentSystem.SlotCount;slot++)
            {
                int index=slot;
                float x=.04f+slot*.155f;
                Button slotButton=ButtonAt(panel.transform,"EMPTY",new Vector2(x,.055f),new Vector2(145,92));
                slotButton.name="Equipment Slot "+slot;
                slotButton.onClick.AddListener(()=>{if(equipment!=null)equipment.SellSlot(index);Refresh();});
            }
            panel.SetActive(false);
            Refresh();
        }

        private void Refresh()
        {
            if(panel==null)return;
            if(equipment==null)
            {
                PracticeArenaController player=FindObjectOfType<PracticeArenaController>();
                if(player!=null)equipment=player.GetComponent<MatchEquipmentSystem>();
            }
            if(equipment==null)return;
            if(goldText!=null)goldText.text="MATCH GOLD  "+Mathf.FloorToInt(equipment.Gold);
            for(int i=0;i<MatchEquipmentSystem.SlotCount;i++)
            {
                Transform slot=panel.transform.Find("Equipment Slot "+i);
                if(slot==null)continue;
                Text label=slot.GetComponentInChildren<Text>();
                string id=equipment.Slots[i];
                MatchEquipmentItem item=string.IsNullOrEmpty(id)?null:equipment.FindItem(id);
                if(label!=null)label.text=item!=null?item.title+"\nSELL": "EMPTY";
            }
        }

        private Button ButtonAt(Transform parent,string label,Vector2 anchor,Vector2 size)
        {
            GameObject go=new GameObject(label,typeof(RectTransform),typeof(Image),typeof(Button));go.transform.SetParent(parent,false);
            RectTransform rt=go.GetComponent<RectTransform>();rt.anchorMin=rt.anchorMax=anchor;rt.pivot=new Vector2(.5f,.5f);rt.sizeDelta=size;
            Image image=go.GetComponent<Image>();image.color=new Color(.13f,.23f,.39f,.98f);
            Button button=go.GetComponent<Button>();
            Text text=new GameObject("Label",typeof(RectTransform),typeof(Text)).GetComponent<Text>();text.transform.SetParent(go.transform,false);
            text.font=font;text.text=label;text.fontSize=15;text.color=Color.white;text.alignment=TextAnchor.MiddleCenter;
            text.horizontalOverflow=HorizontalWrapMode.Wrap;text.verticalOverflow=VerticalWrapMode.Overflow;
            RectTransform tr=text.rectTransform;tr.anchorMin=Vector2.zero;tr.anchorMax=Vector2.one;tr.offsetMin=new Vector2(5,3);tr.offsetMax=new Vector2(-5,-3);
            return button;
        }

        private Text TextAt(Transform parent,string value,int size,Vector2 min,Vector2 max,TextAnchor align)
        {
            GameObject go=new GameObject("Shop Text",typeof(RectTransform),typeof(Text));go.transform.SetParent(parent,false);
            RectTransform rt=go.GetComponent<RectTransform>();rt.anchorMin=min;rt.anchorMax=max;rt.offsetMin=rt.offsetMax=Vector2.zero;
            Text text=go.GetComponent<Text>();text.font=font;text.text=value;text.fontSize=size;text.color=Color.white;text.alignment=align;
            text.horizontalOverflow=HorizontalWrapMode.Wrap;text.verticalOverflow=VerticalWrapMode.Overflow;return text;
        }
    }
}
