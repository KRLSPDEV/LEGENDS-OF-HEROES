using System;
using UnityEngine;

namespace LegendsOfHeroes.Economy
{
    public enum CurrencyType { Gold, Tickets, HeroFragments }

    /// <summary>Local prototype wallet. Production balances must be server-authoritative.</summary>
    public sealed class PlayerWallet : MonoBehaviour
    {
        public static PlayerWallet Instance { get; private set; }

        private const string GoldKey = "LOH_GOLD";
        private const string TicketsKey = "LOH_TICKETS";
        private const string FragmentsKey = "LOH_FRAGMENTS";

        public int Gold { get; private set; }
        public int Tickets { get; private set; }
        public int HeroFragments { get; private set; }
        public event Action<CurrencyType, int> BalanceChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Gold = PlayerPrefs.GetInt(GoldKey, 2500);
            Tickets = PlayerPrefs.GetInt(TicketsKey, 5);
            HeroFragments = PlayerPrefs.GetInt(FragmentsKey, 0);
        }

        public int GetBalance(CurrencyType type)
        {
            switch (type)
            {
                case CurrencyType.Tickets: return Tickets;
                case CurrencyType.HeroFragments: return HeroFragments;
                default: return Gold;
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
                default:
                    Gold = value; PlayerPrefs.SetInt(GoldKey, Gold); break;
            }
            PlayerPrefs.Save();
            BalanceChanged?.Invoke(type, value);
        }
    }
}
