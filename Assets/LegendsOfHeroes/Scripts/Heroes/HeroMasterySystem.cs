using UnityEngine;

namespace LegendsOfHeroes.Heroes
{
    /// <summary>Local prototype hero mastery progression, saved separately for each hero.</summary>
    public static class HeroMasterySystem
    {
        public const int MaxLevel = 10;
        private static string Key(string heroId) => "LOH_MASTERY_" + (heroId ?? "auren").ToUpperInvariant() + "_XP";

        public static int Experience(string heroId) => PlayerPrefs.GetInt(Key(heroId), 0);

        public static int Level(string heroId)
        {
            int xp = Experience(heroId);
            int level = 1;
            while (level < MaxLevel && xp >= RequiredExperience(level)) level++;
            return level;
        }

        public static int RequiredExperience(int currentLevel) => 250 + Mathf.Max(0, currentLevel - 1) * 125;

        public static int ExperienceIntoLevel(string heroId)
        {
            int xp = Experience(heroId);
            for (int level = 1; level < Level(heroId); level++) xp -= RequiredExperience(level);
            return xp;
        }

        public static int ExperienceToNext(string heroId)
        {
            int level = Level(heroId);
            return level >= MaxLevel ? 0 : RequiredExperience(level);
        }

        public static int AwardMatch(string heroId, bool won, float durationSeconds, int playerLevel)
        {
            int reward = 80 + Mathf.Clamp(Mathf.FloorToInt(durationSeconds / 60f), 0, 30) * 5
                + Mathf.Clamp(playerLevel, 1, 15) * 10 + (won ? 100 : 0);
            string key = Key(heroId);
            PlayerPrefs.SetInt(key, Experience(heroId) + reward);
            PlayerPrefs.Save();
            return reward;
        }
    }
}
