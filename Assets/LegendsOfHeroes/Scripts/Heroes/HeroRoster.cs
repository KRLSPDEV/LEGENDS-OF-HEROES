using System;
using UnityEngine;

namespace LegendsOfHeroes.Heroes
{
    public enum HeroRole { Vanguard, Assassin, Guardian, Mage, Marksman }

    [Serializable]
    public sealed class HeroDefinition
    {
        public string id;
        public string displayName;
        public HeroRole role;
        public string tagline;
        public string abilitySummary;
        public int goldCost;
        public Color accent;
        public GameObject characterPrefab;
    }

    public sealed class HeroRoster : MonoBehaviour
    {
        public static HeroRoster Instance { get; private set; }
        public const string SelectedHeroKey = "LOH_SELECTED_HERO";
        [SerializeField] private HeroDefinition[] heroes;

        public HeroDefinition[] Heroes => heroes;
        public string SelectedHeroId => PlayerPrefs.GetString(SelectedHeroKey, "auren");

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            if (heroes == null || heroes.Length == 0) BuildDefaultRoster();
        }

        private void OnValidate()
        {
            if (heroes == null || heroes.Length == 0) BuildDefaultRoster();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void BuildDefaultRoster()
        {
            heroes = new[]
            {
                new HeroDefinition { id="auren", displayName="Auren", role=HeroRole.Vanguard, tagline="The frontline never breaks.", abilitySummary="Iron Rush • Aegis Pulse • Last Stand", goldCost=0, accent=new Color(0.95f,0.62f,0.22f) },
                new HeroDefinition { id="nyx", displayName="Nyx", role=HeroRole.Assassin, tagline="A shadow between heartbeats.", abilitySummary="Veil Step • Rift Mark • Nightfall", goldCost=3200, accent=new Color(0.62f,0.42f,0.95f) },
                new HeroDefinition { id="bram", displayName="Bram", role=HeroRole.Guardian, tagline="Stand firm. Protect the team.", abilitySummary="Bulwark • Grounding Roar • Sanctuary", goldCost=2800, accent=new Color(0.25f,0.72f,0.58f) },
                new HeroDefinition { id="lyra", displayName="Lyra", role=HeroRole.Mage, tagline="Shape the battlefield with starlight.", abilitySummary="Arc Spark • Astral Field • Comet Rain", goldCost=3000, accent=new Color(0.34f,0.72f,0.98f) },
                new HeroDefinition { id="kael", displayName="Kael", role=HeroRole.Marksman, tagline="Every shot has a purpose.", abilitySummary="Quickdraw • Pinpoint • Storm Volley", goldCost=3000, accent=new Color(0.94f,0.43f,0.38f) }
            };
        }

        public bool IsSelected(string id) => SelectedHeroId == id;
        public void Select(string id)
        {
            if (Array.Exists(heroes, h => h.id == id))
            {
                PlayerPrefs.SetString(SelectedHeroKey, id);
                PlayerPrefs.Save();
            }
        }

        public HeroDefinition Get(string id) => Array.Find(heroes, h => h.id == id);
    }
}