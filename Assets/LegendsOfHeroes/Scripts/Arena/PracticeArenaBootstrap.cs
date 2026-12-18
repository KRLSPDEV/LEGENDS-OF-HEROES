using UnityEngine;
using LegendsOfHeroes.Heroes;

namespace LegendsOfHeroes.Arena
{
    /// <summary>Spawns the selected hero and three practice opponents.</summary>
    public sealed class PracticeArenaBootstrap : MonoBehaviour
    {
        [SerializeField] private Transform spawnPoint;
        private void Start()
        {
            if (FindObjectOfType<MOBAMatchObjectives>() == null) gameObject.AddComponent<MOBAMatchObjectives>();
            if (FindObjectOfType<JungleObjectiveSpawner>() == null) gameObject.AddComponent<JungleObjectiveSpawner>();
            HeroRoster roster=HeroRoster.Instance;
            HeroDefinition hero=roster!=null?roster.Get(roster.SelectedHeroId):null;
            string heroId=hero!=null?hero.id:"auren";
            Vector3 position=spawnPoint!=null?spawnPoint.position:Vector3.zero;
            Quaternion rotation=spawnPoint!=null?spawnPoint.rotation:Quaternion.identity;
            GameObject character=hero!=null && hero.characterPrefab!=null
                ? Instantiate(hero.characterPrefab,position,rotation)
                : HeroVisualFactory.Create(heroId);
            character.name=heroId.ToUpperInvariant()+" (Player)";
            character.transform.SetPositionAndRotation(position,rotation);
            if(character.GetComponent<CharacterController>()==null)
            {
                CharacterController motor=character.AddComponent<CharacterController>();
                motor.height=2.1f; motor.radius=.38f; motor.center=new Vector3(0,1.05f,0);
            }
            if(character.GetComponent<PracticeArenaController>()==null) character.AddComponent<PracticeArenaController>();
            Combatant playerCombat=character.GetComponent<Combatant>();
            if(playerCombat==null) playerCombat=character.AddComponent<Combatant>();
            playerCombat.Configure(CombatTeam.Blue,1400f);
            HeroCombat combat=character.GetComponent<HeroCombat>();
            if(combat==null) combat=character.AddComponent<HeroCombat>();
            combat.Configure(heroId);

            SpawnOpponent("Training Rival One",new Vector3(0,0,8), "kael");
            SpawnOpponent("Training Rival Two",new Vector3(4,0,10), "nyx");
            SpawnOpponent("Training Rival Three",new Vector3(-4,0,10), "bram");
        }
        private void SpawnOpponent(string label,Vector3 position,string visualId)
        {
            GameObject enemy=HeroVisualFactory.Create(visualId);
            enemy.name=label;
            enemy.transform.position=position;
            enemy.transform.rotation=Quaternion.LookRotation(Vector3.forward*-1f);
            Combatant stats=enemy.AddComponent<Combatant>();
            stats.Configure(CombatTeam.Red,1800f);
        }
    }
}