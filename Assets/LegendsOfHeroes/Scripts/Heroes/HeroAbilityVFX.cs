using UnityEngine;

namespace LegendsOfHeroes.Heroes
{
    /// <summary>Small pooled-style procedural spell burst visuals for mobile combat.</summary>
    public static class HeroAbilityVFX
    {
        public static void Play(string heroId,int skillSlot,Vector3 position,float radius)
        {
            Color baseColor=ColorFor(heroId);
            Color color=skillSlot==2?Color.Lerp(baseColor,Color.white,.35f):baseColor;
            GameObject root=new GameObject("Hero Ability VFX");
            root.transform.position=position+Vector3.up*.12f;
            LineRenderer ring=root.AddComponent<LineRenderer>();
            ring.useWorldSpace=false; ring.loop=true; ring.positionCount=40;
            ring.startWidth=skillSlot==2?.13f:.075f; ring.endWidth=.015f;
            ring.material=new Material(Shader.Find("Sprites/Default"));
            ring.startColor=color; ring.endColor=new Color(color.r,color.g,color.b,0f);
            for(int i=0;i<40;i++)
            {
                float a=i*Mathf.PI*2f/40f;
                ring.SetPosition(i,new Vector3(Mathf.Cos(a)*radius,.025f,Mathf.Sin(a)*radius));
            }
            ParticleSystem particles=root.AddComponent<ParticleSystem>();
            var main=particles.main;
            main.duration=.55f; main.loop=false; main.startLifetime=new ParticleSystem.MinMaxCurve(.25f,.55f);
            main.startSpeed=new ParticleSystem.MinMaxCurve(1.2f,4.2f);
            main.startSize=new ParticleSystem.MinMaxCurve(.07f,.2f);
            main.startColor=color; main.maxParticles=36; main.simulationSpace=ParticleSystemSimulationSpace.World;
            var emission=particles.emission; emission.rateOverTime=0;
            emission.SetBursts(new[]{new ParticleSystem.Burst(0f,(short)(skillSlot==2?30:18))});
            var shape=particles.shape; shape.shapeType=ParticleSystemShapeType.Circle; shape.radius=Mathf.Max(.35f,radius*.22f);
            var velocity=particles.velocityOverLifetime; velocity.enabled=true;
            velocity.y=new ParticleSystem.MinMaxCurve(.35f,1.5f);
            var renderer=particles.GetComponent<ParticleSystemRenderer>();
            Shader particleShader=Shader.Find("Particles/Standard Unlit");
            if(particleShader==null) particleShader=Shader.Find("Sprites/Default");
            if(particleShader!=null) renderer.material=new Material(particleShader);
            particles.Play();
            if(heroId=="lyra" && skillSlot==2) CreateArcanePillars(root.transform.position,color,radius);
            if(heroId=="nyx" && skillSlot==0) CreateSlash(root.transform.position,color);
            Object.Destroy(root,1.1f);
        }

        public static void PlayBasicAttack(string heroId,Vector3 from,Vector3 to)
        {
            Color color=ColorFor(heroId);
            if(heroId=="kael" || heroId=="lyra")
            {
                GameObject shot=GameObject.CreatePrimitive(PrimitiveType.Sphere);
                shot.name=heroId=="kael"?"Arrow Energy Bolt":"Arcane Orb";
                shot.transform.position=from+Vector3.up*.95f;
                shot.transform.localScale=Vector3.one*(heroId=="kael"?.2f:.32f);
                Collider collider=shot.GetComponent<Collider>(); if(collider!=null) Object.Destroy(collider);
                Renderer renderer=shot.GetComponent<Renderer>();
                Shader shader=Shader.Find("Standard");
                if(shader!=null){Material material=new Material(shader);material.color=color;material.EnableKeyword("_EMISSION");material.SetColor("_EmissionColor",color*1.8f);renderer.material=material;}
                HeroProjectileVisual mover=shot.AddComponent<HeroProjectileVisual>();
                mover.Launch(to+Vector3.up*.8f,heroId=="kael"?17f:12f);
            }
            else
            {
                Vector3 direction=to-from; direction.y=0f;
                if(direction.sqrMagnitude<.01f) direction=Vector3.forward;
                direction.Normalize();
                Vector3 side=Vector3.Cross(Vector3.up,direction).normalized;
                GameObject slash=new GameObject("Melee Attack Arc");
                slash.transform.position=from+Vector3.up*.95f+direction*.8f;
                LineRenderer line=slash.AddComponent<LineRenderer>();
                line.useWorldSpace=true; line.positionCount=7; line.startWidth=.16f; line.endWidth=.015f;
                line.material=new Material(Shader.Find("Sprites/Default")); line.startColor=color; line.endColor=new Color(color.r,color.g,color.b,0f);
                for(int i=0;i<7;i++)
                {
                    float t=i/6f; float angle=Mathf.Lerp(-1.1f,1.1f,t);
                    Vector3 point=slash.transform.position+direction*Mathf.Cos(angle)*.75f+side*Mathf.Sin(angle)*.75f;
                    line.SetPosition(i,point);
                }
                Object.Destroy(slash,.18f);
            }
        }

        private static Color ColorFor(string id)
        {
            switch((id??"").ToLowerInvariant())
            {
                case "nyx": return new Color(.62f,.25f,1f);
                case "bram": return new Color(.25f,.9f,.58f);
                case "lyra": return new Color(.2f,.72f,1f);
                case "kael": return new Color(1f,.48f,.22f);
                default: return new Color(1f,.72f,.25f);
            }
        }

        private static void CreateSlash(Vector3 position,Color color)
        {
            GameObject slash=new GameObject("Shadow Rift Slash");
            slash.transform.position=position+Vector3.up*.9f;
            LineRenderer line=slash.AddComponent<LineRenderer>();
            line.useWorldSpace=false; line.positionCount=3; line.startWidth=.2f; line.endWidth=.025f;
            line.material=new Material(Shader.Find("Sprites/Default")); line.startColor=color; line.endColor=new Color(color.r,color.g,color.b,0);
            line.SetPosition(0,new Vector3(-1.1f,-.35f,0));
            line.SetPosition(1,new Vector3(0,.45f,.1f));
            line.SetPosition(2,new Vector3(1.1f,-.35f,0));
            Object.Destroy(slash,.35f);
        }

        private static void CreateArcanePillars(Vector3 position,Color color,float radius)
        {
            for(int i=0;i<3;i++)
            {
                float angle=i*Mathf.PI*2f/3f;
                GameObject pillar=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pillar.name="Arcane Comet Marker";
                pillar.transform.position=position+new Vector3(Mathf.Cos(angle)*radius*.55f,.65f,Mathf.Sin(angle)*radius*.55f);
                pillar.transform.localScale=new Vector3(.18f,1.15f,.18f);
                Collider collider=pillar.GetComponent<Collider>(); if(collider!=null) Object.Destroy(collider);
                Renderer renderer=pillar.GetComponent<Renderer>();
                Shader shader=Shader.Find("Standard");
                if(shader!=null){Material material=new Material(shader);material.color=color;renderer.material=material;}
                Object.Destroy(pillar,.65f);
            }
        }
    }
}

namespace LegendsOfHeroes.Heroes
{
    public sealed class HeroProjectileVisual : MonoBehaviour
    {
        private Vector3 destination;
        private float speed=12f;
        private bool launched;
        public void Launch(Vector3 target,float velocity){destination=target;speed=Mathf.Max(1f,velocity);launched=true;}
        private void Update()
        {
            if(!launched)return;
            transform.position=Vector3.MoveTowards(transform.position,destination,speed*Time.deltaTime);
            if(Vector3.Distance(transform.position,destination)<.12f) Destroy(gameObject);
        }
    }
}
