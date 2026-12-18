using System;
using UnityEngine;

namespace LegendsOfHeroes.Arena
{
    /// <summary>Local match-only hero XP and level scaling for the offline prototype.</summary>
    [RequireComponent(typeof(Combatant))]
    public sealed class HeroProgression : MonoBehaviour
    {
        public const int MaxLevel = 15;
        [SerializeField] private int level = 1;
        [SerializeField] private int experience;
        private Combatant owner;
        public int Level => level;
        public int Experience => experience;
        public int ExperienceToNext => level >= MaxLevel ? 0 : RequiredExperience(level);
        public float DamageMultiplier => 1f + (level - 1) * .035f;
        public event Action<int,int,int> ProgressChanged;

        private void Awake()
        {
            owner = GetComponent<Combatant>();
            ProgressChanged?.Invoke(level, experience, ExperienceToNext);
        }

        public void AwardExperience(int amount)
        {
            if (amount <= 0 || level >= MaxLevel) return;
            experience += amount;
            while (level < MaxLevel && experience >= RequiredExperience(level))
            {
                experience -= RequiredExperience(level);
                level++;
                Debug.Log(name + " reached hero level " + level);
            }
            if (level >= MaxLevel) experience = 0;
            ProgressChanged?.Invoke(level, experience, ExperienceToNext);
        }

        private static int RequiredExperience(int currentLevel)
        {
            return 100 + (currentLevel - 1) * 55;
        }
    }
}