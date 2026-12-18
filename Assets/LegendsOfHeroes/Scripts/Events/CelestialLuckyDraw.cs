using UnityEngine;
using LegendsOfHeroes.Economy;
using LegendsOfHeroes.Shop;

namespace LegendsOfHeroes.Events
{
    /// <summary>Local prototype celestial draw. Each draw costs 50 Diamonds and awards 1-10 Celestial Coins.</summary>
    public sealed class CelestialLuckyDraw : MonoBehaviour
    {
        public const int DiamondCost = 50;
        public const int MaxCoinsPerRoll = 10;
        public const int SkinCoinCost = 1500;

        public int Roll()
        {
            if (PlayerWallet.Instance == null || !PlayerWallet.Instance.TrySpend(CurrencyType.Diamonds, DiamondCost))
                return -1;
            int coins = Random.Range(1, MaxCoinsPerRoll + 1);
            PlayerWallet.Instance.Add(CurrencyType.CelestialCoins, coins);
            return coins;
        }

        public bool Redeem(string heroId, ShopSystem shop)
        {
            if (PlayerWallet.Instance == null || shop == null) return false;
            string id = "skin_" + (heroId ?? "auren").ToLowerInvariant() + "_celestial";
            if (shop.IsOwned(id) || PlayerWallet.Instance.CelestialCoins < SkinCoinCost) return false;
            if (!shop.GrantCelestialSkin(id)) return false;
            return PlayerWallet.Instance.TrySpend(CurrencyType.CelestialCoins, SkinCoinCost);
        }
    }
}