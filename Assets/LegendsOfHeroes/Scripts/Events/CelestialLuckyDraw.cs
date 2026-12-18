using UnityEngine;
using LegendsOfHeroes.Economy;
using LegendsOfHeroes.Shop;

namespace LegendsOfHeroes.Events
{
    /// <summary>Local cosmetic lucky draw using demo Diamonds only.</summary>
    public sealed class CelestialLuckyDraw : MonoBehaviour
    {
        public const int DiamondCost = 50;
        public const int SkinCoinCost = 1500;
        public const int DuplicateCompensation = 5;

        // Weighted 100-entry table: coin amounts and cosmetic drops.
        private static readonly string[] RewardIds =
        {
            "coins_1","coins_3","coins_4","coins_5","coins_9","coins_10",
            "emote_victory","emote_laugh","emote_mvp",
            "recall_celestial","recall_starlight","recall_royal",
            "skin_auren_epic","skin_nyx_epic","skin_bram_epic","skin_lyra_epic","skin_kael_epic"
        };
        private static readonly int[] RewardWeights = {204,192,168,144,96,66,50,30,20,5,5,5,3,3,3,3,3};

        public string Roll(ShopSystem shop)
        {
            if (shop == null || PlayerWallet.Instance == null ||
                !PlayerWallet.Instance.TrySpend(CurrencyType.Diamonds, DiamondCost))
                return "NOT ENOUGH DIAMONDS";

            int total = 0;
            for (int i = 0; i < RewardWeights.Length; i++) total += RewardWeights[i];
            int ticket = Random.Range(0, total);
            int selected = 0;
            for (int i = 0; i < RewardWeights.Length; i++)
            {
                ticket -= RewardWeights[i];
                if (ticket < 0) { selected = i; break; }
            }

            string reward = RewardIds[selected];
            if (reward.StartsWith("coins_"))
            {
                int amount = int.Parse(reward.Substring(6));
                PlayerWallet.Instance.Add(CurrencyType.CelestialCoins, amount);
                return "YOU WON " + amount + " CELESTIAL COINS!";
            }

            if (shop.GrantDrawCosmetic(reward))
                return "RARE DROP: " + shop.GetItem(reward).displayName + "!";

            PlayerWallet.Instance.Add(CurrencyType.CelestialCoins, DuplicateCompensation);
            return "DUPLICATE REWARD! CONVERTED TO " + DuplicateCompensation + " CELESTIAL COINS.";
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
