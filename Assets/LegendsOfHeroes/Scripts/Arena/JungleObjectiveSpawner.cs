using UnityEngine;

namespace LegendsOfHeroes.Arena
{
    /// <summary>Spawns neutral jungle camps, Turtle and Lord for the offline practice match.</summary>
    public sealed class JungleObjectiveSpawner : MonoBehaviour
    {
        private Material beastMat, buffMat, turtleMat, lordMat, runeMat;
        private Transform root;

        private void Start()
        {
            root = new GameObject("Jungle and River Objectives").transform;
            beastMat = Mat("Jungle Beast", new Color(.31f,.22f,.16f));
            buffMat = Mat("Ancient Buff Aura", new Color(.25f,.72f,.35f));
            turtleMat = Mat("Turtle Shell", new Color(.12f,.55f,.42f));
            lordMat = Mat("Lord Armor", new Color(.34f,.29f,.48f));
            runeMat = Mat("Objective Rune", new Color(.95f,.72f,.25f));

            Camp("Azure Sentinel", new Vector3(-16,0,-13), 1700f, beastMat, buffMat, 120f, true);
            Camp("Crimson Sentinel", new Vector3(16,0,13), 1700f, beastMat, buffMat, 120f, true);
            Camp("Stone Crawler", new Vector3(16,0,-13), 1050f, beastMat, runeMat, 75f, false);
            Camp("Stone Crawler", new Vector3(-16,0,13), 1050f, beastMat, runeMat, 75f, false);
            Boss("Turtle", new Vector3(-7,0,0), 6500f, turtleMat, 180f, 150f);
            Boss("Lord", new Vector3(7,0,0), 10500f, lordMat, 260f, 180f);
        }

        private void Camp(string label, Vector3 position, float health, Material body, Material aura, float damage, bool buffCamp)
        {
            GameObject monster = new GameObject(label);
            monster.transform.SetParent(root);
            monster.transform.position = position;
            Shape(PrimitiveType.Capsule, "Beast body", monster.transform, new Vector3(0,.9f,0), new Vector3(1.5f,1.6f,1.2f), body);
            Shape(PrimitiveType.Sphere, "Beast head", monster.transform, new Vector3(0,1.85f,.25f), new Vector3(.9f,.8f,.85f), body);
            Shape(PrimitiveType.Sphere, "Rune glow", monster.transform, new Vector3(0,2.15f,-.15f), new Vector3(.42f,.42f,.42f), aura);
            Combatant stats = monster.AddComponent<Combatant>();
            stats.Configure(CombatTeam.Neutral, health, false, false);
            JungleMonster ai = monster.AddComponent<JungleMonster>();
            ai.Configure(damage, 5.5f, buffCamp?90f:60f, health, label, buffCamp);
            Label(monster.transform, label);
        }

        private void Boss(string label, Vector3 position, float health, Material material, float damage, float range)
        {
            GameObject monster = new GameObject(label);
            monster.transform.SetParent(root);
            monster.transform.position = position;
            Shape(PrimitiveType.Sphere, "Boss body", monster.transform, new Vector3(0,1.1f,0), label=="Lord"?new Vector3(3.3f,2.6f,2.8f):new Vector3(3.1f,1.8f,3.1f), material);
            Shape(PrimitiveType.Sphere, "Boss head", monster.transform, new Vector3(0,2.15f,.9f), new Vector3(1.35f,1.25f,1.35f), material);
            Shape(PrimitiveType.Sphere, "Objective core", monster.transform, new Vector3(0,2.3f,-.25f), new Vector3(.9f,.9f,.9f), runeMat);
            for(int i=0;i<4;i++)
            {
                float a=i*Mathf.PI*.5f;
                Shape(PrimitiveType.Capsule, "Boss armor limb", monster.transform, new Vector3(Mathf.Cos(a)*1.2f,.7f,Mathf.Sin(a)*1.2f), new Vector3(.48f,.9f,.48f), material);
            }
            Combatant stats = monster.AddComponent<Combatant>();
            stats.Configure(CombatTeam.Neutral, health, true, false);
            JungleMonster ai = monster.AddComponent<JungleMonster>();
            ai.Configure(damage, range, label=="Lord"?180f:120f, health, label, false);
            Label(monster.transform, label);
        }

        private static void Label(Transform parent, string value)
        {
            GameObject label = new GameObject("Objective Name");
            label.transform.SetParent(parent,false);
            label.transform.localPosition = new Vector3(0,3.25f,0);
            TextMesh text = label.AddComponent<TextMesh>();
            text.text=value; text.anchor=TextAnchor.MiddleCenter; text.alignment=TextAlignment.Center;
            text.characterSize=.12f; text.fontSize=48; text.color=Color.white;
        }

        private static GameObject Shape(PrimitiveType type,string label,Transform parent,Vector3 pos,Vector3 scale,Material material)
        {
            GameObject go=GameObject.CreatePrimitive(type);go.name=label;go.transform.SetParent(parent,false);
            go.transform.localPosition=pos;go.transform.localScale=scale;go.GetComponent<Renderer>().sharedMaterial=material;
            Collider col=go.GetComponent<Collider>();if(col!=null)Destroy(col);
            return go;
        }

        private static Material Mat(string name,Color color)
        {
            Shader shader=Shader.Find("Universal Render Pipeline/Lit");if(shader==null)shader=Shader.Find("Standard");
            return new Material(shader){name=name,color=color};
        }
    }

    public sealed class JungleMonster : MonoBehaviour
    {
        [SerializeField] private float attackDamage=100f, aggroRange=5f, respawnDelay=90f;
        private Combatant stats;
        private Combatant target;
        private float nextAttack;
        private float respawnAt;
        private string monsterName;
        private bool grantsBuff;
        private float maxHealth;
        private Vector3 home;
        private bool wasAlive=true;

        public void Configure(float damage,float range,float respawn,float hp,string label,bool buff)
        {
            attackDamage=damage;aggroRange=range;respawnDelay=respawn;maxHealth=hp;monsterName=label;grantsBuff=buff;
        }

        private void Awake(){stats=GetComponent<Combatant>();home=transform.position;}

        private void Update()
        {
            if(stats==null)return;
            if(!stats.IsAlive)
            {
                if(wasAlive)
                {
                    wasAlive=false; respawnAt=Time.time+respawnDelay; target=null;
                    Combatant nearestHero=null; float nearest=14f;
                    foreach(Combatant candidate in FindObjectsOfType<Combatant>())
                    {
                        if(candidate.Team==CombatTeam.Neutral || !candidate.IsAlive || candidate.GetComponent<HeroCombat>()==null) continue;
                        float distance=Vector3.Distance(transform.position,candidate.transform.position);
                        if(distance<nearest){nearest=distance;nearestHero=candidate;}
                    }
                    if(nearestHero!=null)
                    {
                        MOBAMatchRewards.AwardNearbyTeam(transform.position,nearestHero.Team,monsterName);
                        if(monsterName=="Lord") SpawnAlliedLord(nearestHero.Team);
                    }
                }
                if(Time.time>=respawnAt){transform.position=home;stats.Configure(CombatTeam.Neutral,maxHealth,false,false);wasAlive=true;}
                return;
            }
            if(!wasAlive)wasAlive=true;
            if(target==null||!target.IsAlive||target.Team==CombatTeam.Neutral||Vector3.Distance(transform.position,target.transform.position)>aggroRange)
                target=FindTarget();
            if(target==null)return;
            Vector3 direction=target.transform.position-transform.position;direction.y=0;
            if(direction.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(direction),5f*Time.deltaTime);
            if(Time.time>=nextAttack){target.TakeDamage(attackDamage);nextAttack=Time.time+1.4f;}
        }

        private void SpawnAlliedLord(CombatTeam team)
        {
            GameObject lord = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            lord.name = team + " Allied Lord";
            lord.transform.position = new Vector3(0,1.4f,0);
            lord.transform.localScale = new Vector3(3.2f,2.8f,3.2f);
            Renderer renderer = lord.GetComponent<Renderer>();
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if(shader==null) shader=Shader.Find("Standard");
            renderer.material = new Material(shader){color=team==CombatTeam.Blue?new Color(.15f,.55f,1f):new Color(.95f,.22f,.2f)};
            Combatant lordStats=lord.AddComponent<Combatant>();
            lordStats.Configure(team,8000f,false,true);
            MOBALordLanePusher pusher=lord.AddComponent<MOBALordLanePusher>();
            Vector3[] path = team==CombatTeam.Blue
                ? new[]{new Vector3(0,1.4f,0),new Vector3(0,1.4f,12),new Vector3(0,1.4f,25),new Vector3(0,1.4f,38),new Vector3(0,1.4f,44)}
                : new[]{new Vector3(0,1.4f,0),new Vector3(0,1.4f,-12),new Vector3(0,1.4f,-25),new Vector3(0,1.4f,-38),new Vector3(0,1.4f,-44)};
            pusher.Initialize(team,path);
        }

        private Combatant FindTarget()
        {
            Combatant best=null;float nearest=aggroRange;
            foreach(Combatant c in FindObjectsOfType<Combatant>())
            {
                if(c==stats||c.Team==CombatTeam.Neutral||!c.IsAlive)continue;
                if(c.GetComponent<HeroCombat>()==null&&c.GetComponent<MOBAMinion>()==null)continue;
                float distance=Vector3.Distance(transform.position,c.transform.position);
                if(distance<nearest){nearest=distance;best=c;}
            }
            return best;
        }
    }
}
