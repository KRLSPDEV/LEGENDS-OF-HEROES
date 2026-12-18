using System;
using UnityEngine;

namespace LegendsOfHeroes.Economy
{
    public enum CurrencyType { Diamonds, Gold, Tickets, HeroFragments, EventTokens, CelestialCoins }

    /// <summary>Local demo wallet. Diamonds are the hub/shop premium currency; match gold is separate.</summary>
    public sealed class PlayerWallet : MonoBehaviour
    {
        public static PlayerWallet Instance { get; private set; }
        private const string DiamondsKey = "LOH_DIAMONDS";
        private const string LegacyGoldKey = "LOH_GOLD";
        private const string TicketsKey = "LOH_TICKETS";
        private const string FragmentsKey = "LOH_FRAGMENTS";
        private const string EventTokensKey = "LOH_EVENT_TOKENS";
        private const string CelestialCoinsKey = "LOH_CELESTIAL_COINS";

        public int Diamonds { get; private set; }
        [Obsolete("Use Diamonds. Match equipment gold is a separate match-only currency.")]
        public int Gold => Diamonds;
        public int Tickets { get; private set; }
        public int HeroFragments { get; private set; }
        public int EventTokens { get; private set; }
        public int CelestialCoins { get; private set; }
        public event Action<CurrencyType, int> BalanceChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            if (PlayerPrefs.HasKey(DiamondsKey)) Diamonds = PlayerPrefs.GetInt(DiamondsKey, 0);
            else
            {
                Diamonds = PlayerPrefs.GetInt(LegacyGoldKey, 2500);
                PlayerPrefs.SetInt(DiamondsKey, Diamonds);
            }
            Tickets = PlayerPrefs.GetInt(TicketsKey, 5);
            HeroFragments = PlayerPrefs.GetInt(FragmentsKey, 0);
            EventTokens = PlayerPrefs.GetInt(EventTokensKey, 0);
            CelestialCoins = PlayerPrefs.GetInt(CelestialCoinsKey, 0);
            PlayerPrefs.Save();
        }

        public int GetBalance(CurrencyType type)
        {
            switch (type)
            {
                case CurrencyType.Tickets: return Tickets;
                case CurrencyType.HeroFragments: return HeroFragments;
                case CurrencyType.EventTokens: return EventTokens;
                case CurrencyType.CelestialCoins: return CelestialCoins;
                default: return Diamonds;
            }
        }

        public bool TrySpend(CurrencyType type, int amount)
        {
            if (amount < 0 || GetBalance(type) < amount) return false;
            SetBalance(type, GetBalance(type) - amount);
            return true;
        }

        public void Add(CurrencyType type, int amount)
        {
            if (amount <= 0) return;
            SetBalance(type, Mathf.Clamp(GetBalance(type) + amount, 0, 999999999));
        }

        private void SetBalance(CurrencyType type, int value)
        {
            value = Mathf.Max(0, value);
            switch (type)
            {
                case CurrencyType.Tickets:
                    Tickets = value; PlayerPrefs.SetInt(TicketsKey, Tickets); break;
                case CurrencyType.HeroFragments:
                    HeroFragments = value; PlayerPrefs.SetInt(FragmentsKey, HeroFragments); break;
                case CurrencyType.EventTokens:
                    EventTokens = value; PlayerPrefs.SetInt(EventTokensKey, EventTokens); break;
                case CurrencyType.CelestialCoins:
                    CelestialCoins = value; PlayerPrefs.SetInt(CelestialCoinsKey, CelestialCoins); break;
                default:
                    Diamonds = value; PlayerPrefs.SetInt(DiamondsKey, Diamonds); break;
            }
            PlayerPrefs.Save();
            BalanceChanged?.Invoke(type == CurrencyType.Gold ? CurrencyType.Diamonds : type, value);
        }
    }
}