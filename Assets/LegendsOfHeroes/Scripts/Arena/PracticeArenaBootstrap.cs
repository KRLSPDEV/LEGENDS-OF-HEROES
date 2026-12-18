using UnityEngine;
using LegendsOfHeroes.Heroes;

namespace LegendsOfHeroes.Arena
{
    /// <summary>Spawns the selected authored hero prefab in the practice scene.</summary>
    public sealed class PracticeArenaBootstrap : MonoBehaviour
    {
        [SerializeField] private Transform spawnPoint;
        private void Start()
        {
            HeroRoster roster = HeroRoster.Instance;
            HeroDefinition hero = roster != null ? roster.Get(roster.SelectedHeroId) : null;
            if (hero == null || hero.characterPrefab == null)
            {
                Debug.LogWarning("Practice Arena: assign an authored 3D character prefab to the selected HeroDefinition in HeroRoster. No block or capsule placeholder will be spawned.");
                return;
            }

            Vector3 position = spawnPoint != null ? spawnPoint.position : Vector3.zero;
            Quaternion rotation = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;
            GameObject character = Instantiate(hero.characterPrefab, position, rotation);
            if (character.GetComponent<CharacterController>() == null)
                character.AddComponent<CharacterController>();
            if (character.GetComponent<PracticeArenaController>() == null)
                character.AddComponent<PracticeArenaController>();
        }
    }
}