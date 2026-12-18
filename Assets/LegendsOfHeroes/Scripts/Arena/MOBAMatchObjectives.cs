using System.Collections.Generic;
using UnityEngine;

namespace LegendsOfHeroes.Arena
{
    /// <summary>Offline MLBB-style lane prototype: timed minion waves, defensive turrets and lane cores.</summary>
    public sealed class MOBAMatchObjectives : MonoBehaviour
    {
        private sealed class Lane
        {
            public string Name;
            public Vector3[] BlueToRed;
            public readonly List<Combatant> BlueTowers = new List<Combatant>();
            public readonly List<Combatant> RedTowers = new List<Combatant>();
            public Combatant BlueCore;
            public Combatant RedCore;
        }

        [Header("Wave settings")]
        [SerializeField] private float waveInterval = 25f;
        [SerializeField] private float minionSpeed = 2.6f;
        [SerializeField] private float minionAttackRange = 2.1f;
        private readonly List<Lane> lanes = new List<Lane>();
        private float nextWave;
        private int waveNumber;
        private bool matchEnded;
        private string victoryText = string.Empty;
        private Material blueMat, redMat, stoneMat, goldMat;
        private Transform unitsRoot;

        private void Start()
        {
            blueMat = MakeMaterial("Azure Objective", new Color(.12f,.48f,1f));
            redMat = MakeMaterial("Crimson Objective", new Color(.95f,.18f,.2f));
            stoneMat = MakeMaterial("Turret Stone", new Color(.48f,.51f,.49f));
            goldMat = MakeMaterial("Turret Gold", new Color(.9f,.66f,.22f));
            unitsRoot = new GameObject("MOBA Match Units").transform;
            CreateLanes();
            SpawnWave();
            nextWave = Time.time + waveInterval;
        }

        private void Update()
        {
            if (matchEnded) return;
            if (Time.time >= nextWave)
            {
                SpawnWave();
                nextWave = Time.time + waveInterval;
            }
            foreach (Lane lane in lanes)
            {
                if (lane.BlueCore != null && !lane.BlueCore.IsAlive) { EndMatch("RED TEAM VICTORY"); return; }
                if (lane.RedCore != null && !lane.RedCore.IsAlive) { EndMatch("BLUE TEAM VICTORY"); return; }
            }
        }

        private void EndMatch(string result) { matchEnded=true; victoryText=result; Debug.Log("LEGENDS OF HEROES: " + result); }

        private void OnGUI()
        {
            if (!matchEnded) return;
            GUIStyle style = new GUIStyle(GUI.skin.label) { alignment=TextAnchor.MiddleCenter, fontSize=Mathf.Max(28,Screen.width/18), fontStyle=FontStyle.Bold, normal={textColor=Color.white} };
            GUI.Label(new Rect(0,Screen.height*.36f,Screen.width,Screen.height*.2f),victoryText,style);
        }

        private void CreateLanes()
        {
            // Paths follow the center, upper and lower stone roads in the generated arena.
            AddLane("Mid", new[] { new Vector3(0,0,-43), new Vector3(-2,0,-25), new Vector3(0,0,0), new Vector3(2,0,25), new Vector3(0,0,43) });
            AddLane("Gold", new[] { new Vector3(-43,0,-35), new Vector3(-30,0,-30), new Vector3(-18,0,-18), new Vector3(-10,0,0), new Vector3(0,0,10), new Vector3(18,0,18), new Vector3(30,0,30), new Vector3(43,0,35) });
            AddLane("EXP", new[] { new Vector3(-43,0,35), new Vector3(-30,0,30), new Vector3(-18,0,18), new Vector3(-10,0,0), new Vector3(0,0,-10), new Vector3(18,0,-18), new Vector3(30,0,-30), new Vector3(43,0,-35) });
        }

        private void AddLane(string laneName, Vector3[] path)
        {
            Lane lane = new Lane { Name = laneName, BlueToRed = path };
            // Two gates per lane. The core is protected until both gates on its lane fall.
            int[] points = { 1, 2 };
            foreach (int p in points)
            {
                lane.BlueTowers.Add(CreateTower(laneName + " Blue Turret", path[p], CombatTeam.Blue));
                lane.RedTowers.Add(CreateTower(laneName + " Red Turret", path[path.Length - 1 - p], CombatTeam.Red));
            }
             lane.BlueCore = CreateCore(laneName + " Blue Core", path[0] + new Vector3(0,0,-1.5f), CombatTeam.Blue, lane.BlueTowers);
            lane.RedCore = CreateCore(laneName + " Red Core", path[path.Length-1] + new Vector3(0,0,1.5f), CombatTeam.Red, lane.RedTowers);
            lanes.Add(lane);
        }

        private Combatant CreateTower(string label, Vector3 position, CombatTeam team)
        {
            GameObject root = new GameObject(label);
            root.transform.SetParent(unitsRoot);
            root.transform.position = position;
            GameObject baseRing = Primitive(PrimitiveType.Cylinder, "Carved base", root.transform, new Vector3(0,.28f,0), new Vector3(2.4f,.55f,2.4f), stoneMat);
            GameObject shaft = Primitive(PrimitiveType.Cylinder, "Rounded tower shaft", root.transform, new Vector3(0,1.25f,0), new Vector3(1.25f,2.1f,1.25f), goldMat);
            GameObject crystal = Primitive(PrimitiveType.Sphere, "Team crystal", root.transform, new Vector3(0,2.55f,0), new Vector3(.8f,1.15f,.8f), team==CombatTeam.Blue?blueMat:redMat);
            Combatant c = root.AddComponent<Combatant>();
            c.Configure(team, 2600f, false, false);
            root.AddComponent<MOBAStructure>();
            return c;
        }

        private Combatant CreateCore(string label, Vector3 position, CombatTeam team, List<Combatant> protectingTowers)
        {
            GameObject root = new GameObject(label);
            root.transform.SetParent(unitsRoot);
            root.transform.position = position;
            Primitive(PrimitiveType.Cylinder, "Core pedestal", root.transform, new Vector3(0,.35f,0), new Vector3(4.8f,.7f,4.8f), stoneMat);
            Primitive(PrimitiveType.Sphere, "Nexus crystal", root.transform, new Vector3(0,1.8f,0), new Vector3(2f,3f,2f), team==CombatTeam.Blue?blueMat:redMat);
            Combatant c = root.AddComponent<Combatant>();
            c.Configure(team, 9000f, false, false);
            root.AddComponent<MOBAStructure>().ConfigureCore(protectingTowers);
            return c;
        }

        private void SpawnWave()
        {
            waveNumber++;
            foreach (Lane lane in lanes)
            {
                SpawnSide(lane, CombatTeam.Blue);
                SpawnSide(lane, CombatTeam.Red);
            }
        }

        private void SpawnSide(Lane lane, CombatTeam team)
        {
            // Four standard minions per wave; every third wave adds a siege minion.
            int count = waveNumber % 3 == 0 ? 5 : 4;
            float scaling = 1f + Mathf.Min(0.65f, (waveNumber - 1) * 0.035f);
            for (int i=0;i<count;i++)
            {
                bool siege = i == 4;
                bool ranged = i == 3 && !siege;
                Vector3 start = team==CombatTeam.Blue ? lane.BlueToRed[0] : lane.BlueToRed[lane.BlueToRed.Length-1];
                Vector3 toward = team==CombatTeam.Blue ? lane.BlueToRed[1] : lane.BlueToRed[lane.BlueToRed.Length-2];
                Vector3 side = Vector3.Cross(Vector3.up,(toward-start).normalized) * ((i%3)-1)*.8f;
                Vector3 pos = start + side + Vector3.up*.15f;
                GameObject go = GameObject.CreatePrimitive((ranged || siege)?PrimitiveType.Sphere:PrimitiveType.Capsule);
                go.name = lane.Name + (team==CombatTeam.Blue?" Blue":" Red") + (siege?" Siege Minion":ranged?" Ranged Minion":" Melee Minion");
                go.transform.SetParent(unitsRoot);
                go.transform.position = pos;
                go.transform.localScale = siege?new Vector3(1.15f,1.25f,1.15f):ranged?new Vector3(.75f,.85f,.75f):new Vector3(.65f,.9f,.65f);
                go.GetComponent<Renderer>().material = team==CombatTeam.Blue?blueMat:redMat;
                Combatant stats = go.AddComponent<Combatant>();
                float baseHealth = siege?1250f:ranged?520f:680f;
                stats.Configure(team, baseHealth*scaling, false, true);
                MOBAMinion minion = go.AddComponent<MOBAMinion>();
                minion.Initialize(lane, team, lane.BlueToRed, minionSpeed*(siege?.82f:1f), minionAttackRange, ranged, siege, scaling);
            }
        }

        internal Combatant FindMinionTarget(MOBAMinion seeker, float range)
        {
            Combatant best=null; float bestDistance=range;
            foreach (Combatant c in FindObjectsOfType<Combatant>())
            {
                if (c==null || c.Team==seeker.Team || !c.IsAlive || c.GetComponent<MOBAStructure>()==null && c.GetComponent<MOBAMinion>()==null && c.GetComponent<HeroCombat>()==null) continue;
                MOBAStructure structure=c.GetComponent<MOBAStructure>();
                if(structure!=null && !structure.CanBeTargeted) continue;
                float d=Vector3.Distance(seeker.transform.position,c.transform.position);
                if(d<bestDistance){best=c;bestDistance=d;}
            }
            return best;
        }

        internal bool IsCoreExposed(Lane lane, CombatTeam attackingTeam)
        {
            List<Combatant> enemyTowers = attackingTeam==CombatTeam.Blue?lane.RedTowers:lane.BlueTowers;
            foreach(Combatant tower in enemyTowers) if(tower!=null && tower.IsAlive) return false;
            return true;
        }

        private static GameObject Primitive(PrimitiveType type,string label,Transform parent,Vector3 localPosition,Vector3 scale,Material mat)
        {
            GameObject go=GameObject.CreatePrimitive(type);go.name=label;go.transform.SetParent(parent,false);
            go.transform.localPosition=localPosition;go.transform.localScale=scale;go.GetComponent<Renderer>().sharedMaterial=mat;
            Collider col=go.GetComponent<Collider>();if(col!=null)Destroy(col);
            return go;
        }
        private static Material MakeMaterial(string label,Color color)
        {
            Shader shader=Shader.Find("Universal Render Pipeline/Lit");if(shader==null)shader=Shader.Find("Standard");
            Material mat=new Material(shader){name=label,color=color};return mat;
        }
    }

    public sealed class MOBAStructure : MonoBehaviour
    {
        [SerializeField] private float attackRange=8.5f, damage=170f, attackInterval=1.1f;
        private Combatant owner;
        private List<Combatant> protectingTowers;
        private float nextAttack;
        public bool CanBeTargeted
        {
            get
            {
                if(protectingTowers==null) return true;
                foreach(Combatant tower in protectingTowers) if(tower!=null && tower.IsAlive) return false;
                return true;
            }
        }
        public void ConfigureCore(List<Combatant> towers) { protectingTowers=towers; }
        private void Awake(){owner=GetComponent<Combatant>();}
        private void Update()
        {
            if(owner==null||!owner.IsAlive||Time.time<nextAttack)return;
            Combatant target=null;float nearest=attackRange;
            foreach(Combatant c in FindObjectsOfType<Combatant>())
            {
                if(c==owner||c.Team==owner.Team||c.Team==CombatTeam.Neutral||!c.IsAlive)continue;
                MOBAStructure structure=c.GetComponent<MOBAStructure>();
                if(structure!=null && !structure.CanBeTargeted)continue;
                // Turrets prioritize minions; heroes are valid only when no minion is in range.
                if(c.GetComponent<MOBAStructure>()!=null)continue;
                float d=Vector3.Distance(transform.position,c.transform.position);
                if(d>nearest)continue;
                if(target!=null && target.GetComponent<MOBAMinion>()!=null && c.GetComponent<MOBAMinion>()==null)continue;
                if(target!=null && target.GetComponent<MOBAMinion>()==null && c.GetComponent<MOBAMinion>()==null && d>=nearest)continue;
                target=c;nearest=d;
            }
            if(target!=null){target.TakeDamage(damage);nextAttack=Time.time+attackInterval;}
        }
    }

    public sealed class MOBAMinion : MonoBehaviour
    {
        private MOBAMatchObjectives match;
        private Combatant stats;
        private Vector3[] path;
        private int pathIndex;
        private float speed,range,nextAttack;
        private bool ranged;
        private bool siege;
        private float damageScale = 1f;
        private CombatTeam Team;
        public void Initialize(object lane,CombatTeam team,Vector3[] lanePath,float moveSpeed,float attackRange,bool isRanged,bool isSiege,float scaling)
        {
            match=FindObjectOfType<MOBAMatchObjectives>();stats=GetComponent<Combatant>();Team=team;
            path=(Vector3[])lanePath.Clone();if(team==CombatTeam.Red)System.Array.Reverse(path);
            speed=moveSpeed;range=attackRange;ranged=isRanged;siege=isSiege;damageScale=scaling;pathIndex=1;
        }
        private void Update()
        {
            if(stats==null||!stats.IsAlive||path==null)return;
            Combatant target=match!=null?match.FindMinionTarget(this,ranged?6f:range):null;
            if(target!=null)
            {
                Vector3 look=target.transform.position-transform.position;look.y=0;
                if(look.sqrMagnitude>.01f)transform.rotation=Quaternion.LookRotation(look);
                if(Time.time>=nextAttack)
                {
                    float baseDamage = siege?185f:ranged?75f:95f;
                    target.TakeDamage(baseDamage*damageScale);
                    nextAttack=Time.time+(siege?1.6f:ranged?1.45f:1.05f);
                }
                return;
            }
            if(pathIndex>=path.Length)return;
            Vector3 destination=path[pathIndex];destination.y=transform.position.y;
            transform.position=Vector3.MoveTowards(transform.position,destination,speed*Time.deltaTime);
            Vector3 direction=destination-transform.position;if(direction.sqrMagnitude>.01f)transform.rotation=Quaternion.LookRotation(direction);
            if(Vector3.Distance(transform.position,destination)<.45f)pathIndex++;
        }
    }
}
