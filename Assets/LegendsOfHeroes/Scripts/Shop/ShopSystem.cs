using System;
using System.Collections.Generic;
using UnityEngine;
using LegendsOfHeroes.Economy;

namespace LegendsOfHeroes.Shop
{
    public enum ShopItemKind { Hero, Skin, RecallEffect, Emote }
    public enum SkinRarity { None, Elite, Celestial, Epic, Collector, Event }

    [Serializable]
    public class ShopItem
    {
        public string id;
        public string displayName;
        [TextArea] public string description;
        public ShopItemKind kind;
        public CurrencyType currency = CurrencyType.Diamonds;
        [Min(0)] public int price = 1000;
        public bool featured;
        public SkinRarity skinRarity;
        public bool eventLimited;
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

        public ShopItem GetItem(string id) => catalog.Find(x => x != null && x.id == id);

        public bool GrantEventSkin(string id)
        {
            ShopItem item = GetItem(id);
            if (item == null || item.kind != ShopItemKind.Skin || (item.skinRarity != SkinRarity.Collector && item.skinRarity != SkinRarity.Event)) return false;
            if (IsOwned(id)) return true;
            PlayerPrefs.SetInt(OwnedPrefix + id, 1); PlayerPrefs.Save(); ItemPurchased?.Invoke(item); return true;
        }

        public bool GrantDrawCosmetic(string id)
        {
            ShopItem item = GetItem(id);
            if (item == null || (item.kind != ShopItemKind.Emote && item.kind != ShopItemKind.RecallEffect && !(item.kind == ShopItemKind.Skin && item.skinRarity == SkinRarity.Epic))) return false;
            if (IsOwned(id)) return false;
            PlayerPrefs.SetInt(OwnedPrefix + id, 1);
            PlayerPrefs.Save();
            ItemPurchased?.Invoke(item);
            return true;
        }

        public bool GrantCelestialSkin(string id)
        {
            ShopItem item = GetItem(id);
            if (item == null || item.skinRarity != SkinRarity.Celestial) return false;
            if (IsOwned(id)) return true;
            PlayerPrefs.SetInt(OwnedPrefix + id, 1); PlayerPrefs.Save(); ItemPurchased?.Invoke(item); return true;
        }

        public bool IsOwned(string id)
        {
            return !string.IsNullOrEmpty(id) && PlayerPrefs.GetInt(OwnedPrefix + id, 0) == 1;
        }

        public bool TryPurchase(string id)
        {
            ShopItem item = catalog.Find(x => x != null && x.id == id);
            if (item == null) { PurchaseFailed?.Invoke("Item not found."); return false; }
            if (item.kind == ShopItemKind.Skin && (item.skinRarity == SkinRarity.Collector || item.skinRarity == SkinRarity.Event || item.skinRarity == SkinRarity.Celestial))
            { PurchaseFailed?.Invoke("This skin is only obtainable through its special unlock path."); return false; }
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
            catalog.Add(new ShopItem { id = "skin_auren_celestial", displayName = "Auren • Celestial Vanguard", description = "CELESTIAL • Extremely rare mastery reward. Not sold.", kind = ShopItemKind.Skin, price = 0, featured = true, skinRarity = SkinRarity.Celestial });
            catalog.Add(new ShopItem { id = "skin_nyx_celestial", displayName = "Nyx • Celestial Shade", description = "CELESTIAL • Extremely rare mastery reward. Not sold.", kind = ShopItemKind.Skin, price = 0, skinRarity = SkinRarity.Celestial });
            catalog.Add(new ShopItem { id = "skin_bram_celestial", displayName = "Bram • Celestial Guardian", description = "CELESTIAL • Extremely rare mastery reward. Not sold.", kind = ShopItemKind.Skin, price = 0, skinRarity = SkinRarity.Celestial });
            catalog.Add(new ShopItem { id = "skin_lyra_celestial", displayName = "Lyra • Celestial Arcanist", description = "CELESTIAL • Extremely rare mastery reward. Not sold.", kind = ShopItemKind.Skin, price = 0, skinRarity = SkinRarity.Celestial });
            catalog.Add(new ShopItem { id = "skin_kael_celestial", displayName = "Kael • Celestial Ranger", description = "CELESTIAL • Extremely rare mastery reward. Not sold.", kind = ShopItemKind.Skin, price = 0, skinRarity = SkinRarity.Celestial });
            catalog.Add(new ShopItem { id = "skin_auren_elite", displayName = "Auren • Crimson Sentinel", description = "ELITE • A refined crimson-and-steel armor look.", kind = ShopItemKind.Skin, currency = CurrencyType.Diamonds, price = 299, skinRarity = SkinRarity.Elite });
            catalog.Add(new ShopItem { id = "skin_auren_epic", displayName = "Auren • Solar Paladin", description = "EPIC • Radiant sun-forged armor palette and warm particle aura.", kind = ShopItemKind.Skin, currency = CurrencyType.Diamonds, price = 599, skinRarity = SkinRarity.Epic });
            catalog.Add(new ShopItem { id = "skin_auren_collector", displayName = "Auren • Crown of Dawn", description = "COLLECTOR • Exclusive limited-time event reward. Not sold.", kind = ShopItemKind.Skin, currency = CurrencyType.EventTokens, price = 10, skinRarity = SkinRarity.Collector, featured = true });
            catalog.Add(new ShopItem { id = "skin_auren_event", displayName = "Auren • Verdant Oath", description = "EVENT • Earn through limited-time event rewards. Not sold.", kind = ShopItemKind.Skin, currency = CurrencyType.EventTokens, price = 4, skinRarity = SkinRarity.Event, eventLimited = true });
            catalog.Add(new ShopItem { id = "skin_nyx_elite", displayName = "Nyx • Scarlet Phantom", description = "ELITE • A sleek scarlet shadow outfit.", kind = ShopItemKind.Skin, currency = CurrencyType.Diamonds, price = 299, skinRarity = SkinRarity.Elite });
            catalog.Add(new ShopItem { id = "skin_nyx_epic", displayName = "Nyx • Void Dancer", description = "EPIC • Violet void armor palette and arcane aura.", kind = ShopItemKind.Skin, currency = CurrencyType.Diamonds, price = 599, skinRarity = SkinRarity.Epic });
            catalog.Add(new ShopItem { id = "skin_nyx_collector", displayName = "Nyx • Empress of Silence", description = "COLLECTOR • Exclusive limited-time event reward. Not sold.", kind = ShopItemKind.Skin, currency = CurrencyType.EventTokens, price = 10, skinRarity = SkinRarity.Collector, featured = true });
            catalog.Add(new ShopItem { id = "skin_nyx_event", displayName = "Nyx • Moonlit Bloom", description = "EVENT • Earn through limited-time event rewards. Not sold.", kind = ShopItemKind.Skin, currency = CurrencyType.EventTokens, price = 4, skinRarity = SkinRarity.Event, eventLimited = true });
            catalog.Add(new ShopItem { id = "skin_bram_elite", displayName = "Bram • Stonewarden", description = "ELITE • A rugged bronze-and-stone guardian look.", kind = ShopItemKind.Skin, currency = CurrencyType.Diamonds, price = 299, skinRarity = SkinRarity.Elite });
            catalog.Add(new ShopItem { id = "skin_bram_epic", displayName = "Bram • Ironwood Colossus", description = "EPIC • Deep emerald guardian armor palette.", kind = ShopItemKind.Skin, currency = CurrencyType.Diamonds, price = 599, skinRarity = SkinRarity.Epic });
            catalog.Add(new ShopItem { id = "skin_bram_collector", displayName = "Bram • Verdant Monarch", description = "COLLECTOR • Exclusive limited-time event reward. Not sold.", kind = ShopItemKind.Skin, currency = CurrencyType.EventTokens, price = 10, skinRarity = SkinRarity.Collector, featured = true });
            catalog.Add(new ShopItem { id = "skin_bram_event", displayName = "Bram • Frostguard", description = "EVENT • Earn through limited-time event rewards. Not sold.", kind = ShopItemKind.Skin, currency = CurrencyType.EventTokens, price = 4, skinRarity = SkinRarity.Event, eventLimited = true });
            catalog.Add(new ShopItem { id = "skin_lyra_elite", displayName = "Lyra • Moonlit Scholar", description = "ELITE • A cool moon-silver mage outfit.", kind = ShopItemKind.Skin, currency = CurrencyType.Diamonds, price = 299, skinRarity = SkinRarity.Elite });
            catalog.Add(new ShopItem { id = "skin_lyra_epic", displayName = "Lyra • Starweaver", description = "EPIC • Astral violet and silver mage palette.", kind = ShopItemKind.Skin, currency = CurrencyType.Diamonds, price = 599, skinRarity = SkinRarity.Epic });
            catalog.Add(new ShopItem { id = "skin_lyra_collector", displayName = "Lyra • Celestial Archivist", description = "COLLECTOR • Exclusive limited-time event reward. Not sold.", kind = ShopItemKind.Skin, currency = CurrencyType.EventTokens, price = 10, skinRarity = SkinRarity.Collector, featured = true });
            catalog.Add(new ShopItem { id = "skin_lyra_event", displayName = "Lyra • Aurora Festival", description = "EVENT • Earn through limited-time event rewards. Not sold.", kind = ShopItemKind.Skin, currency = CurrencyType.EventTokens, price = 4, skinRarity = SkinRarity.Event, eventLimited = true });
            catalog.Add(new ShopItem { id = "skin_kael_elite", displayName = "Kael • Wildfire Scout", description = "ELITE • A warm ember-and-leather ranger look.", kind = ShopItemKind.Skin, currency = CurrencyType.Diamonds, price = 299, skinRarity = SkinRarity.Elite });
            catalog.Add(new ShopItem { id = "skin_kael_epic", displayName = "Kael • Ember Ranger", description = "EPIC • Ember-red and dark steel ranger palette.", kind = ShopItemKind.Skin, currency = CurrencyType.Diamonds, price = 599, skinRarity = SkinRarity.Epic });
            catalog.Add(new ShopItem { id = "skin_kael_collector", displayName = "Kael • Golden Tempest", description = "COLLECTOR • Exclusive limited-time event reward. Not sold.", kind = ShopItemKind.Skin, currency = CurrencyType.EventTokens, price = 10, skinRarity = SkinRarity.Collector, featured = true });
            catalog.Add(new ShopItem { id = "skin_kael_event", displayName = "Kael • Festival Firework", description = "EVENT • Earn through limited-time event rewards. Not sold.", kind = ShopItemKind.Skin, currency = CurrencyType.EventTokens, price = 4, skinRarity = SkinRarity.Event, eventLimited = true });
            catalog.Add(new ShopItem { id = "emote_victory", displayName = "Victory Salute", description = "A victory celebration emote.", kind = ShopItemKind.Emote, price = 350 });
            catalog.Add(new ShopItem { id = "emote_laugh", displayName = "Mystic Laugh", description = "A playful hero emote.", kind = ShopItemKind.Emote, price = 0 });
            catalog.Add(new ShopItem { id = "emote_mvp", displayName = "MVP Spotlight", description = "A champion celebration emote.", kind = ShopItemKind.Emote, price = 0 });
            catalog.Add(new ShopItem { id = "recall_celestial", displayName = "Celestial Return", description = "A starry recall visual effect.", kind = ShopItemKind.RecallEffect, price = 0 });
            catalog.Add(new ShopItem { id = "recall_starlight", displayName = "Starlight Gate", description = "A radiant recall visual effect.", kind = ShopItemKind.RecallEffect, price = 0 });
            catalog.Add(new ShopItem { id = "recall_royal", displayName = "Royal Portal", description = "A regal recall visual effect.", kind = ShopItemKind.RecallEffect, price = 0 });
        }
    }
}
