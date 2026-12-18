using System.Collections.Generic;
using UnityEngine;

namespace LegendsOfHeroes.Arena
{
    /// <summary>Lightweight world-space combat feedback for the practice match.</summary>
    public sealed class CombatFeedbackHUD : MonoBehaviour
    {
        private sealed class DamagePopup
        {
            public Vector3 Position;
            public int Amount;
            public float Started;
            public bool Friendly;
        }
        private static readonly List<DamagePopup> Popups = new List<DamagePopup>();
        private static CombatFeedbackHUD active;
        private PracticeArenaController player;
        private LineRenderer rangeRing;
        private bool showRange;
        private float range = 5.5f;
        private GUIStyle healthText;
        private GUIStyle damageText;

        public static void ShowDamage(Vector3 position, int amount, bool friendly)
        {
            if (active == null || amount <= 0) return;
            Popups.Add(new DamagePopup { Position=position, Amount=amount, Started=Time.time, Friendly=friendly });
            if (Popups.Count > 32) Popups.RemoveAt(0);
        }

        private void Awake()
        {
            active=this;
            player=FindObjectOfType<PracticeArenaController>();
            GameObject ringObject=new GameObject("Skill Range Preview Ring");
            rangeRing=ringObject.AddComponent<LineRenderer>();
            rangeRing.useWorldSpace=true;
            rangeRing.loop=true;
            rangeRing.positionCount=64;
            rangeRing.startWidth=.045f;
            rangeRing.endWidth=.045f;
            rangeRing.material=new Material(Shader.Find("Sprites/Default"));
            rangeRing.startColor=new Color(.35f,.82f,1f,.72f);
            rangeRing.endColor=rangeRing.startColor;
            rangeRing.enabled=false;
            healthText=new GUIStyle(GUI.skin.label) { alignment=TextAnchor.MiddleCenter, fontSize=11, fontStyle=FontStyle.Bold };
            damageText=new GUIStyle(GUI.skin.label) { alignment=TextAnchor.MiddleCenter, fontSize=18, fontStyle=FontStyle.Bold };
        }

        public void ToggleRangePreview()
        {
            showRange=!showRange;
            if(rangeRing!=null) rangeRing.enabled=showRange;
        }
        public void SetSkillRange(int slot)
        {
            range=slot==0?5.5f:slot==1?8f:8f;
            if(showRange) UpdateRangeRing();
        }

        private void LateUpdate()
        {
            if(player==null) player=FindObjectOfType<PracticeArenaController>();
            if(showRange) UpdateRangeRing();
            for(int i=Popups.Count-1;i>=0;i--)
                if(Time.time-Popups[i].Started>0.85f) Popups.RemoveAt(i);
        }

        private void UpdateRangeRing()
        {
            if(rangeRing==null || player==null) return;
            Vector3 center=player.transform.position+Vector3.up*.07f;
            for(int i=0;i<rangeRing.positionCount;i++)
            {
                float angle=i*Mathf.PI*2f/rangeRing.positionCount;
                rangeRing.SetPosition(i,center+new Vector3(Mathf.Cos(angle)*range,0,Mathf.Sin(angle)*range));
            }
        }

        private void OnGUI()
        {
            Camera camera=Camera.main;
            if(camera==null) return;
            Combatant[] units=FindObjectsOfType<Combatant>();
            foreach(Combatant unit in units)
            {
                if(unit==null || !unit.IsAlive) continue;
                if(unit.GetComponent<HeroCombat>()==null && unit.GetComponent<MOBAMinion>()==null && unit.GetComponent<MOBAStructure>()==null) continue;
                Vector3 screen=camera.WorldToScreenPoint(unit.transform.position+Vector3.up*2.35f);
                if(screen.z<=0) continue;
                float width=unit.GetComponent<HeroCombat>()!=null?62f:unit.GetComponent<MOBAStructure>()!=null?54f:34f;
                Rect bar=new Rect(screen.x-width*.5f,Screen.height-screen.y,width,6f);
                GUI.color=new Color(.04f,.05f,.07f,.9f); GUI.DrawTexture(bar,Texture2D.whiteTexture);
                float fill=Mathf.Clamp01(unit.Health/Mathf.Max(1f,unit.MaxHealth));
                GUI.color=unit.Team==CombatTeam.Blue?new Color(.18f,.72f,1f):unit.Team==CombatTeam.Red?new Color(1f,.25f,.22f):new Color(.95f,.72f,.2f);
                GUI.DrawTexture(new Rect(bar.x+1f,bar.y+1f,(bar.width-2f)*fill,bar.height-2f),Texture2D.whiteTexture);
                if(unit.GetComponent<HeroCombat>()!=null)
                {
                    GUI.color=Color.white;
                    GUI.Label(new Rect(bar.x-18f,bar.y-17f,width+36f,16f),unit.name.Replace(" (Player)",""),healthText);
                }
            }
            for(int i=0;i<Popups.Count;i++)
            {
                DamagePopup popup=Popups[i];
                Vector3 screen=camera.WorldToScreenPoint(popup.Position+Vector3.up*(Time.time-popup.Started)*1.25f);
                if(screen.z<=0) continue;
                float alpha=1f-Mathf.Clamp01((Time.time-popup.Started)/.85f);
                damageText.normal.textColor=popup.Friendly?new Color(.4f,1f,.55f,alpha):new Color(1f,.83f,.35f,alpha);
                GUI.Label(new Rect(screen.x-42f,Screen.height-screen.y-16f,84f,30f),popup.Amount.ToString(),damageText);
            }
            GUI.color=Color.white;
        }

        private void OnDestroy()
        {
            if(active==this) active=null;
            if(rangeRing!=null)
            {
                if(rangeRing.material!=null) Destroy(rangeRing.material);
                Destroy(rangeRing.gameObject);
            }
            Popups.Clear();
        }
    }
}
