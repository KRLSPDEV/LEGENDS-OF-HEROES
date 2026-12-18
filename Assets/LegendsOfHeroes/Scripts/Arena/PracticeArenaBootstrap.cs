using UnityEngine;
using LegendsOfHeroes.Heroes;

namespace LegendsOfHeroes.Arena
{
    /// <summary>Creates an offline 5v5 practice match around the selected hero.</summary>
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
            HeroSkinSystem.Apply(character,heroId,HeroSkinSystem.GetSelectedSkinId(heroId));
            SkinCombatFX skinFX=character.GetComponent<SkinCombatFX>();
            if(skinFX==null) skinFX=character.AddComponent<SkinCombatFX>();
            skinFX.Configure(heroId,HeroSkinSystem.GetSelectedSkinId(heroId));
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
            if(character.GetComponent<TargetLockIndicator>()==null) character.AddComponent<TargetLockIndicator>();
            if(character.GetComponent<MatchEquipmentSystem>()==null) character.AddComponent<MatchEquipmentSystem>();
            if(character.GetComponent<HeroProgression>()==null) character.AddComponent<HeroProgression>();
            if(GetComponent<EquipmentShopHUD>()==null) gameObject.AddComponent<EquipmentShopHUD>();
            if(GetComponent<MatchHUD>()==null) gameObject.AddComponent<MatchHUD>();
            if(GetComponent<CombatFeedbackHUD>()==null) gameObject.AddComponent<CombatFeedbackHUD>();

            SpawnBot("Blue Bot 2",new Vector3(-3,0,-39),"bram",CombatTeam.Blue,new Vector3(43,0,35));
            SpawnBot("Blue Bot 3",new Vector3(3,0,-39),"lyra",CombatTeam.Blue,new Vector3(43,0,-35));
            SpawnBot("Blue Bot 4",new Vector3(-5,0,-41),"kael",CombatTeam.Blue,new Vector3(0,0,43));
            SpawnBot("Blue Bot 5",new Vector3(5,0,-41),"nyx",CombatTeam.Blue,new Vector3(0,0,43));
            SpawnBot("Red Bot 1",new Vector3(-2,0,39),"kael",CombatTeam.Red,new Vector3(-43,0,-35));
            SpawnBot("Red Bot 2",new Vector3(2,0,39),"nyx",CombatTeam.Red,new Vector3(-43,0,35));
            SpawnBot("Red Bot 3",new Vector3(-5,0,41),"bram",CombatTeam.Red,new Vector3(0,0,-43));
            SpawnBot("Red Bot 4",new Vector3(5,0,41),"lyra",CombatTeam.Red,new Vector3(0,0,-43));
            SpawnBot("Red Bot 5",new Vector3(0,0,43),"auren",CombatTeam.Red,new Vector3(0,0,-43));
        }
        private void SpawnBot(string label,Vector3 position,string visualId,CombatTeam team,Vector3 laneGoal)
        {
            GameObject bot=HeroVisualFactory.Create(visualId);
            bot.name=label; bot.transform.position=position;
            bot.transform.rotation=Quaternion.LookRotation(team==CombatTeam.Blue?Vector3.forward:Vector3.back);
            Combatant stats=bot.AddComponent<Combatant>();
            stats.Configure(team,1800f,true,false);
            HeroCombat heroCombat=bot.AddComponent<HeroCombat>();
            heroCombat.Configure(visualId);
            MOBABotAI ai=bot.AddComponent<MOBABotAI>();
            ai.Initialize(team,laneGoal);
        }
    }
}