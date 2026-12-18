using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace LegendsOfHeroes.Arena
{
    public sealed class PracticeTouchControls : MonoBehaviour
    {
        private Font font;
        private PracticeArenaController player;
        private RectTransform lookArea;
        private readonly Text[] skillLabels = new Text[3];
        private static readonly string[] SkillNames = { "SKILL 1", "SKILL 2", "ULTIMATE" };
        private HeroCombat heroCombat;
        private Text targetLabel;
        private CombatFeedbackHUD feedback;
        private void Start()
        {
            font=Resources.GetBuiltinResource<Font>("Arial.ttf");
            GameObject canvasObject=new GameObject("Practice Touch HUD",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            Canvas canvas=canvasObject.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler=canvasObject.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1600,900); scaler.matchWidthOrHeight=.5f;
            if(FindObjectOfType<EventSystem>()==null) new GameObject("Practice EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
            Image baseImage=MakeImage(canvas.transform,"Move Stick",new Color(.08f,.12f,.2f,.58f));
            RectTransform stickRect=baseImage.rectTransform; stickRect.anchorMin=stickRect.anchorMax=new Vector2(.05f,.08f);
            stickRect.pivot=new Vector2(.5f,.5f); stickRect.sizeDelta=new Vector2(190,190);
            StickInput stick=baseImage.gameObject.AddComponent<StickInput>();
            Image knob=MakeImage(baseImage.transform,"Stick Knob",new Color(.55f,.68f,.88f,.82f));
            knob.rectTransform.anchorMin=knob.rectTransform.anchorMax=new Vector2(.5f,.5f);
            knob.rectTransform.pivot=new Vector2(.5f,.5f); knob.rectTransform.sizeDelta=new Vector2(78,78); stick.Initialize(knob.rectTransform);
            Image look=MakeImage(canvas.transform,"Camera Look Area",new Color(1,1,1,.001f));
            lookArea=look.rectTransform; lookArea.anchorMin=new Vector2(.48f,.2f); lookArea.anchorMax=new Vector2(.70f,.88f);
            lookArea.offsetMin=lookArea.offsetMax=Vector2.zero; look.gameObject.AddComponent<LookDragInput>();
            Image aimBase=MakeImage(canvas.transform,"Directional Aim Stick",new Color(.08f,.12f,.2f,.66f));
            RectTransform aimRect=aimBase.rectTransform; aimRect.anchorMin=aimRect.anchorMax=new Vector2(.89f,.69f);
            aimRect.pivot=new Vector2(.5f,.5f); aimRect.sizeDelta=new Vector2(142,142);
            AimStickInput aimStick=aimBase.gameObject.AddComponent<AimStickInput>();
            Image aimKnob=MakeImage(aimBase.transform,"Aim Stick Knob",new Color(.9f,.68f,.25f,.9f));
            aimKnob.rectTransform.anchorMin=aimKnob.rectTransform.anchorMax=new Vector2(.5f,.5f);
            aimKnob.rectTransform.pivot=new Vector2(.5f,.5f); aimKnob.rectTransform.sizeDelta=new Vector2(58,58); aimStick.Initialize(aimKnob.rectTransform);
            Button back=MakeButton(canvas.transform,"BACK TO HUB");
            RectTransform backRect=back.GetComponent<RectTransform>(); backRect.anchorMin=backRect.anchorMax=new Vector2(.03f,.93f);
            backRect.pivot=new Vector2(0,.5f); backRect.sizeDelta=new Vector2(190,54);
            back.onClick.AddListener(()=>SceneManager.LoadScene("Lobby"));
            AddActionButton(canvas.transform,"ATTACK",.685f,()=>{FindPlayer();if(player!=null)player.BasicAttack();});
            targetLabel=AddActionButton(canvas.transform,"TARGET",.60f,()=>{FindPlayer();if(heroCombat!=null)heroCombat.CycleTarget();});
            AddUtilityButton(canvas.transform,"RANGE",.14f,.91f,()=>{if(feedback==null)feedback=FindObjectOfType<CombatFeedbackHUD>();if(feedback!=null)feedback.ToggleRangePreview();});
            string[] labels={"SKILL 1","SKILL 2","ULTIMATE"};
            for(int i=0;i<3;i++){int slot=i;float x=.765f+i*.075f;skillLabels[i]=AddActionButton(canvas.transform,labels[i],x,()=>{if(feedback==null)feedback=FindObjectOfType<CombatFeedbackHUD>();if(feedback!=null)feedback.SetSkillRange(slot);FindPlayer();if(player!=null)player.UseSkill(slot);});}
        }
        private void Update()
        {
            FindPlayer();
            if(heroCombat==null && player!=null) heroCombat=player.GetComponent<HeroCombat>();
            UpdateSkillCooldownLabels();
            if(targetLabel!=null && heroCombat!=null) targetLabel.text=heroCombat.LockedTargetName;
            LookDragInput drag=lookArea!=null?lookArea.GetComponent<LookDragInput>():null;
            if(drag!=null && player!=null && drag.Consume(out Vector2 delta)) player.SetLookInput(delta);
        }
        private void FindPlayer(){if(player==null)player=FindObjectOfType<PracticeArenaController>();}
        private void AddUtilityButton(Transform parent,string label,float x,float y,UnityEngine.Events.UnityAction action)
        {
            Button b=MakeButton(parent,label); RectTransform rt=b.GetComponent<RectTransform>();
            rt.anchorMin=rt.anchorMax=new Vector2(x,y); rt.pivot=new Vector2(.5f,.5f); rt.sizeDelta=new Vector2(112,48);
            b.onClick.AddListener(action);
        }
        private Text AddActionButton(Transform parent,string label,float x,UnityEngine.Events.UnityAction action)
        {
            Button b=MakeButton(parent,label); RectTransform rt=b.GetComponent<RectTransform>();
            rt.anchorMin=rt.anchorMax=new Vector2(x,.08f); rt.pivot=new Vector2(.5f,.5f); rt.sizeDelta=new Vector2(105,72);
            b.onClick.AddListener(action);
            return b.GetComponentInChildren<Text>();
        }
        private void UpdateSkillCooldownLabels()
        {
            if(heroCombat==null) return;
            for(int i=0;i<skillLabels.Length;i++)
            {
                Text label=skillLabels[i]; if(label==null) continue;
                float remaining=heroCombat.GetSkillCooldownRemaining(i);
                label.text=remaining>0.05f ? (SkillNames[i]+"\n"+remaining.ToString("0.0")+"s") : SkillNames[i];
                label.color=remaining>0.05f ? new Color(.72f,.78f,.88f) : Color.white;
            }
        }
        private Image MakeImage(Transform parent,string name,Color color)
        {
            GameObject go=new GameObject(name,typeof(RectTransform),typeof(Image)); go.transform.SetParent(parent,false);
            Image image=go.GetComponent<Image>(); image.color=color; return image;
        }
        private Button MakeButton(Transform parent,string label)
        {
            Image image=MakeImage(parent,label,new Color(.15f,.23f,.38f,.88f));
            Button button=image.gameObject.AddComponent<Button>();
            Text text=new GameObject("Label",typeof(RectTransform),typeof(Text)).GetComponent<Text>();
            text.transform.SetParent(image.transform,false); text.font=font; text.text=label; text.fontSize=15;
            text.color=Color.white; text.alignment=TextAnchor.MiddleCenter;
            RectTransform rt=text.rectTransform; rt.anchorMin=Vector2.zero; rt.anchorMax=Vector2.one;
            rt.offsetMin=rt.offsetMax=Vector2.zero; return button;
        }
        private sealed class StickInput:MonoBehaviour,IPointerDownHandler,IDragHandler,IPointerUpHandler
        {
            private RectTransform root,knob; private PracticeArenaController controller; private const float Radius=65f;
            public void Initialize(RectTransform value){root=(RectTransform)transform;knob=value;}
            public void OnPointerDown(PointerEventData e)=>OnDrag(e);
            public void OnDrag(PointerEventData e)
            {
                if(knob==null || !RectTransformUtility.ScreenPointToLocalPointInRectangle(root,e.position,e.pressEventCamera,out Vector2 local))return;
                Vector2 value=Vector2.ClampMagnitude(local/Radius,1f);knob.anchoredPosition=value*Radius;
                if(controller==null)controller=FindObjectOfType<PracticeArenaController>();if(controller!=null)controller.SetMoveInput(value);
            }
            public void OnPointerUp(PointerEventData e){if(knob!=null)knob.anchoredPosition=Vector2.zero;if(controller==null)controller=FindObjectOfType<PracticeArenaController>();if(controller!=null)controller.ResetMoveInput();}
        }
        private sealed class AimStickInput:MonoBehaviour,IPointerDownHandler,IDragHandler,IPointerUpHandler
        {
            private RectTransform root,knob; private PracticeArenaController controller; private const float Radius=48f;
            public void Initialize(RectTransform value){root=(RectTransform)transform;knob=value;}
            public void OnPointerDown(PointerEventData e)=>OnDrag(e);
            public void OnDrag(PointerEventData e)
            {
                if(knob==null || !RectTransformUtility.ScreenPointToLocalPointInRectangle(root,e.position,e.pressEventCamera,out Vector2 local)) return;
                Vector2 value=Vector2.ClampMagnitude(local/Radius,1f); knob.anchoredPosition=value*Radius;
                if(controller==null) controller=FindObjectOfType<PracticeArenaController>();
                if(controller!=null) controller.SetAimInput(value);
            }
            public void OnPointerUp(PointerEventData e){if(knob!=null) knob.anchoredPosition=Vector2.zero;}
        }
        private sealed class LookDragInput:MonoBehaviour,IPointerDownHandler,IDragHandler,IPointerUpHandler
        {
            private Vector2 delta;private bool dragging;
            public void OnPointerDown(PointerEventData e){dragging=true;}
            public void OnDrag(PointerEventData e){delta+=e.delta;}
            public void OnPointerUp(PointerEventData e){dragging=false;}
            public bool Consume(out Vector2 value){value=delta;delta=Vector2.zero;return dragging&&value.sqrMagnitude>.01f;}
        }
    }
}