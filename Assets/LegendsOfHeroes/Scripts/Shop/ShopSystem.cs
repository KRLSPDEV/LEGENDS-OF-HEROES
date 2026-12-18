using System;
using System.Collections.Generic;
using UnityEngine;
using LegendsOfHeroes.Economy;

namespace LegendsOfHeroes.Shop
{
    public enum ShopItemKind { Hero, Skin, RecallEffect, Emote }

    [Serializable]
    public class ShopItem
    {
        public string id;
        public string displayName;
        [TextArea] public string description;
        public ShopItemKind kind;
        public CurrencyType currency = CurrencyType.Gold;
        [Min(0)] public int price = 1000;
        public bool featured;
    }

    /// <summary>Local demo shop. No real-money or premium-currency transactions.</summary>
    public sealed class ShopSystem : MonoBehaviour
    {
        [SerializeField] private List<ShopItem> catalog = new List<ShopItem>();
        private const string OwnedPrefix = "LOH_OWNED_";

        public IReadOnlyList<ShopItem> Catalog => catalog;
        public event Action<ShopItem> ItemPurchased;
        public event Action<string> PurchaseFailed;

        private void Awake()
        {
            if (catalog.Count == 0) SeedCatalog();
        }

        public bool IsOwned(string id)
        {
            return !string.IsNullOrEmpty(id) && PlayerPrefs.GetInt(OwnedPrefix + id, 0) == 1;
        }

        public bool TryPurchase(string id)
        {
            ShopItem item = catalog.Find(x => x != null && x.id == id);
            if (item == null) { PurchaseFailed?.Invoke("Item not found."); return false; }
            if (IsOwned(id)) { PurchaseFailed?.Invoke("Already owned."); return false; }
            if (PlayerWallet.Instance == null) { PurchaseFailed?.Invoke("Wallet is not ready."); return false; }
            if (!PlayerWallet.Instance.TrySpend(item.currency, item.price))
            { PurchaseFailed?.Invoke("Not enough currency."); return false; }

            PlayerPrefs.SetInt(OwnedPrefix + id, 1);
            PlayerPrefs.Save();
            ItemPurchased?.Invoke(item);
            return true;
        }

        private void SeedCatalog()
        {
            catalog.Add(new ShopItem { id = "hero_auren", displayName = "Auren", description = "Vanguard hero", kind = ShopItemKind.Hero, price = 0 });
            catalog.Add(new ShopItem { id = "hero_nyx", displayName = "Nyx", description = "Assassin hero", kind = ShopItemKind.Hero, price = 3200, featured = true });
            catalog.Add(new ShopItem { id = "hero_bram", displayName = "Bram", description = "Guardian hero", kind = ShopItemKind.Hero, price = 2800 });
            catalog.Add(new ShopItem { id = "hero_lyra", displayName = "Lyra", description = "Mage hero", kind = ShopItemKind.Hero, price = 3000 });
            catalog.Add(new ShopItem { id = "hero_kael", displayName = "Kael", description = "Marksman hero", kind = ShopItemKind.Hero, price = 3000 });
            if (PlayerPrefs.GetInt(OwnedPrefix + "hero_auren", 0) == 0) { PlayerPrefs.SetInt(OwnedPrefix + "hero_auren", 1); PlayerPrefs.Save(); }
            catalog.Add(new ShopItem { id = "skin_auren_dawn", displayName = "Dawn Sentinel", description = "Auren cosmetic skin", kind = ShopItemKind.Skin, price = 1800 });
            catalog.Add(new ShopItem { id = "emote_victory", displayName = "Victory Salute", description = "A hero emote", kind = ShopItemKind.Emote, price = 350 });
        }
    }
}
