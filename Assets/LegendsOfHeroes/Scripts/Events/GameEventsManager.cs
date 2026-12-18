using System;
using System.Collections.Generic;
using UnityEngine;
using LegendsOfHeroes.Economy;
using LegendsOfHeroes.Shop;

namespace LegendsOfHeroes.Events
{
    [Serializable]
    public class MissionDefinition
    {
        public string id;
        public string title;
        [TextArea] public string description;
        [Min(1)] public int target = 1;
        [Min(0)] public int goldReward = 100;
    }

    [Serializable]
    public class MissionProgress
    {
        public string id;
        public int progress;
        public bool claimed;
    }

    /// <summary>Local prototype events. Production rewards require trusted server time and validation.</summary>
    public sealed class GameEventsManager : MonoBehaviour
    {
        [SerializeField] private List<MissionDefinition> missions = new List<MissionDefinition>();
        private readonly Dictionary<string, MissionProgress> states = new Dictionary<string, MissionProgress>();
        private const string DailyKey = "LOH_DAILY_UTC";
        private const string MissionKey = "LOH_MISSION_";

        public IReadOnlyList<MissionDefinition> Missions => missions;
        public event Action<MissionDefinition> MissionReadyToClaim;

        private void Awake()
        {
            if (missions.Count == 0) SeedMissions();
            foreach (MissionDefinition mission in missions) LoadState(mission);
        }

        public bool CanClaimDailyReward()
        {
            return PlayerPrefs.GetString(DailyKey, "") != DateTime.UtcNow.ToString("yyyy-MM-dd");
        }

        public bool TryClaimDailyReward()
        {
            if (!CanClaimDailyReward() || PlayerWallet.Instance == null) return false;
            PlayerWallet.Instance.Add(CurrencyType.Diamonds, 300);
            PlayerWallet.Instance.Add(CurrencyType.EventTokens, 1);
            PlayerWallet.Instance.Add(CurrencyType.Tickets, 1);
            PlayerPrefs.SetString(DailyKey, DateTime.UtcNow.ToString("yyyy-MM-dd"));
            PlayerPrefs.Save();
            return true;
        }

        public bool TryClaimSkinEventReward(string heroId, string tier, ShopSystem shop)
        {
            if (shop == null || PlayerWallet.Instance == null) return false;
            string id = "skin_" + (heroId ?? "auren").ToLowerInvariant() + "_" + (tier ?? "").ToLowerInvariant();
            int cost = tier == "collector" ? 500 : tier == "event" ? 100 : -1;
            if (cost < 0 || PlayerWallet.Instance.EventTokens < cost) return false;
            if (!shop.GrantEventSkin(id)) return false;
            return PlayerWallet.Instance.TrySpend(CurrencyType.EventTokens, cost);
        }

        public int GetProgress(string id)
        {
            return states.TryGetValue(id, out MissionProgress state) ? state.progress : 0;
        }

        public bool IsClaimed(string id)
        {
            return states.TryGetValue(id, out MissionProgress state) && state.claimed;
        }

        public void RecordProgress(string id, int amount = 1)
        {
            MissionDefinition definition = missions.Find(m => m != null && m.id == id);
            if (definition == null || amount <= 0) return;
            MissionProgress state = GetOrCreate(definition);
            if (state.claimed) return;
            int previous = state.progress;
            state.progress = Mathf.Min(definition.target, state.progress + amount);
            SaveState(state);
            if (previous < definition.target && state.progress >= definition.target)
                MissionReadyToClaim?.Invoke(definition);
        }

        public bool TryClaimMission(string id)
        {
            MissionDefinition definition = missions.Find(m => m != null && m.id == id);
            if (definition == null || PlayerWallet.Instance == null) return false;
            MissionProgress state = GetOrCreate(definition);
            if (state.claimed || state.progress < definition.target) return false;
            PlayerWallet.Instance.Add(CurrencyType.Diamonds, definition.goldReward);
            PlayerWallet.Instance.Add(CurrencyType.EventTokens, 2);
            state.claimed = true;
            SaveState(state);
            return true;
        }

        private MissionProgress GetOrCreate(MissionDefinition definition)
        {
            if (!states.TryGetValue(definition.id, out MissionProgress state))
            {
                state = new MissionProgress { id = definition.id };
                states.Add(definition.id, state);
            }
            return state;
        }

        private void LoadState(MissionDefinition definition)
        {
            if (definition == null || string.IsNullOrEmpty(definition.id)) return;
            string key = MissionKey + definition.id;
            states[definition.id] = new MissionProgress
            {
                id = definition.id,
                progress = PlayerPrefs.GetInt(key + "_PROGRESS", 0),
                claimed = PlayerPrefs.GetInt(key + "_CLAIMED", 0) == 1
            };
        }

        private void SaveState(MissionProgress state)
        {
            string key = MissionKey + state.id;
            PlayerPrefs.SetInt(key + "_PROGRESS", state.progress);
            PlayerPrefs.SetInt(key + "_CLAIMED", state.claimed ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void SeedMissions()
        {
            missions.Add(new MissionDefinition { id = "play_1", title = "First Battle", description = "Play one match", target = 1, goldReward = 150 });
            missions.Add(new MissionDefinition { id = "win_1", title = "Victory Path", description = "Win one match", target = 1, goldReward = 250 });
            missions.Add(new MissionDefinition { id = "assist_5", title = "Team Player", description = "Earn five assists", target = 5, goldReward = 200 });
        }
    }
}
