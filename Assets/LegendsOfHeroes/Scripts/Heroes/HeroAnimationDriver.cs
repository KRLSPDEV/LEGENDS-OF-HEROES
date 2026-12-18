using UnityEngine;

namespace LegendsOfHeroes.Heroes
{
    /// <summary>Lightweight procedural third-person animation for the generated hero rigs.</summary>
    public sealed class HeroAnimationDriver : MonoBehaviour
    {
        private Transform armL, armR, legL, legR, weapon, torso;
        private Vector3 lastPosition;
        private float gait, attackPulse, skillPulse, hitPulse;
        private void Awake()
        {
            armL=transform.Find("Arm L Pivot");
            armR=transform.Find("Arm R Pivot");
            legL=transform.Find("Leg L Pivot");
            legR=transform.Find("Leg R Pivot");
            weapon=transform.Find("Weapon Grip");
            torso=transform.Find("Tunic");
            lastPosition=transform.position;
        }
        private void Update()
        {
            Vector3 velocity=(transform.position-lastPosition)/Mathf.Max(Time.deltaTime,.0001f);
            lastPosition=transform.position;
            Vector3 localVelocity=transform.InverseTransformDirection(velocity);
            float movement=Mathf.Clamp01(new Vector2(localVelocity.x,localVelocity.z).magnitude/2.2f);
            gait+=Time.deltaTime*(movement>0.08f?10f:3f);
            float swing=Mathf.Sin(gait)*38f*movement;
            float idle=Mathf.Sin(Time.time*2.1f)*2.2f;
            SetRotation(armL,new Vector3(-8f-swing*.55f,0,-5f));
            SetRotation(armR,new Vector3(-8f+swing*.55f,0,5f));
            SetRotation(legL,new Vector3(swing,0,0));
            SetRotation(legR,new Vector3(-swing,0,0));
            if(torso!=null) torso.localPosition=new Vector3(0,1.12f+idle*.006f,0);
            if(attackPulse>0f)
            {
                attackPulse=Mathf.MoveTowards(attackPulse,0f,Time.deltaTime*4.5f);
                SetRotation(armR,new Vector3(-105f*attackPulse,0,-18f*attackPulse));
                if(weapon!=null) weapon.localRotation=Quaternion.Euler(-65f*attackPulse,0,-12f*attackPulse);
            }
            if(hitPulse>0f)
            {
                hitPulse=Mathf.MoveTowards(hitPulse,0f,Time.deltaTime*5.5f);
                if(torso!=null) torso.localRotation=Quaternion.Euler(0f,0f,Mathf.Sin(Time.time*35f)*7f*hitPulse);
            }
            if(skillPulse>0f)
            {
                skillPulse=Mathf.MoveTowards(skillPulse,0f,Time.deltaTime*2.8f);
                SetRotation(armL,new Vector3(-75f*skillPulse,0,35f*skillPulse));
            }
        }
        public void PlayAttack(){attackPulse=1f;}
        public void PlaySkill(){skillPulse=1f;}
        public void PlayHit(){hitPulse=1f;}
        private static void SetRotation(Transform part,Vector3 euler)
        {
            if(part!=null) part.localRotation=Quaternion.Euler(euler);
        }
    }
}