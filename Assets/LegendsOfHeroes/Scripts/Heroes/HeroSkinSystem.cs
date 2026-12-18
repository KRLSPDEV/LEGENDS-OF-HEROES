using UnityEngine;
using LegendsOfHeroes.Shop;

namespace LegendsOfHeroes.Heroes
{
    public static class HeroSkinSystem
    {
        private const string SelectedPrefix = "LOH_SKIN_SELECTED_";
        public static string GetDefaultSkinId(string heroId) => "default_" + Normalize(heroId);
        public static string GetSkinId(string heroId, string tier) => "skin_" + Normalize(heroId) + "_" + (tier ?? "epic").ToLowerInvariant();
        public static string GetAlternateSkinId(string heroId) => GetSkinId(heroId, "celestial");

        public static string GetSelectedSkinId(string heroId)
        {
            string selected = PlayerPrefs.GetString(SelectedPrefix + Normalize(heroId), GetDefaultSkinId(heroId));
            return IsValidSkinId(heroId, selected) ? selected : GetDefaultSkinId(heroId);
        }

        public static string GetSkinName(string heroId, string skinId)
        {
            if (skinId == GetDefaultSkinId(heroId)) return "DEFAULT";
            string[] tiers = { "celestial", "epic", "elite", "collector", "event" };
            foreach (string tier in tiers) if (skinId == GetSkinId(heroId, tier)) return tier.ToUpperInvariant();
            return "DEFAULT";
        }

        public static bool IsValidSkinId(string heroId, string skinId)
        {
            return skinId == GetDefaultSkinId(heroId) || skinId == GetSkinId(heroId, "celestial") ||
                skinId == GetSkinId(heroId, "epic") || skinId == GetSkinId(heroId, "elite") || skinId == GetSkinId(heroId, "collector") ||
                skinId == GetSkinId(heroId, "event");
        }

        public static void Equip(string heroId, string skinId)
        {
            heroId = Normalize(heroId);
            if (!IsValidSkinId(heroId, skinId)) return;
            PlayerPrefs.SetString(SelectedPrefix + heroId, skinId);
            PlayerPrefs.Save();
        }

        public static bool TryUnlockAndEquip(string heroId, string skinId, ShopSystem shop)
        {
            if (shop == null || !IsValidSkinId(heroId, skinId)) return false;
            if (!shop.IsOwned(skinId) && !shop.TryPurchase(skinId)) return false;
            Equip(heroId, skinId);
            return true;
        }

        public static bool TryUnlockAndEquip(string heroId, ShopSystem shop) =>
            TryUnlockAndEquip(heroId, GetAlternateSkinId(heroId), shop);

        public static void Apply(GameObject model, string heroId, string skinId)
        {
            if (model == null) return;
            heroId = Normalize(heroId);
            string tier = GetSkinName(heroId, skinId).ToLowerInvariant();
            bool alternate = tier != "default";
            Color accent = BaseAccent(heroId);
            Color cloth = new Color(.10f,.12f,.19f);
            Color metal = new Color(.62f,.69f,.78f);
            Color cape = new Color(.055f,.07f,.12f);
            switch (tier)
            {
                case "celestial":
                    accent = new Color(.20f,.86f,.92f); cloth = new Color(.12f,.19f,.34f); metal = new Color(.72f,.91f,1f); cape = new Color(.07f,.30f,.40f); break;
                case "elite":
                    accent = new Color(.88f,.22f,.25f); cloth = new Color(.22f,.055f,.075f); metal = new Color(.78f,.72f,.68f); cape = new Color(.12f,.025f,.045f); break;
                case "epic":
                    accent = new Color(.78f,.18f,.95f); cloth = new Color(.19f,.08f,.29f); metal = new Color(.83f,.58f,.96f); cape = new Color(.10f,.035f,.18f); break;
                case "collector":
                    accent = new Color(1f,.68f,.16f); cloth = new Color(.18f,.10f,.055f); metal = new Color(1f,.84f,.48f); cape = new Color(.22f,.075f,.035f); break;
                case "event":
                    accent = new Color(.22f,.92f,.52f); cloth = new Color(.055f,.20f,.14f); metal = new Color(.64f,1f,.78f); cape = new Color(.035f,.12f,.085f); break;
            }
            foreach (Renderer renderer in model.GetComponentsInChildren<Renderer>(true))
            {
                string part = renderer.gameObject.name;
                Color? tint = null;
                if (part.Contains("Chest Armor") || part.Contains("Shoulder") || part.Contains("Crest") ||
                    part.Contains("Gem") || part.Contains("Hood Rim") || part.Contains("Staff Crystal") ||
                    part.Contains("Arcane Orb") || part.Contains("Bow Upper") || part.Contains("Bow Lower") ||
                    part.Contains("Weapon Guard") || part.Contains("Blade Tip") || part.Contains("Quiver")) tint = accent;
                else if (part.Contains("Tunic") || part.Contains("Upper limb")) tint = cloth;
                else if (part.Contains("Boot") || part.Contains("Joint") || part.Contains("Lower limb") ||
                    part.Contains("Weapon Blade") || part.Contains("Mage Staff") || part.Contains("Bow Grip")) tint = metal;
                else if (part.Contains("Cape") || part.Contains("Cloak")) tint = cape;
                if (tint.HasValue) foreach (Material material in renderer.materials) material.color = tint.Value;
            }
            ApplyAmbientEffect(model, accent, alternate);
        }

        private static void ApplyAmbientEffect(GameObject model, Color color, bool enabled)
        {
            ParticleSystem fx = model.GetComponent<ParticleSystem>();
            if (!enabled) { if (fx != null) Object.Destroy(fx); return; }
            if (fx == null) fx = model.AddComponent<ParticleSystem>();
            var main = fx.main; main.loop = true; main.playOnAwake = true;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.startLifetime = .75f; main.startSpeed = .18f; main.startSize = .075f; main.startColor = color; main.maxParticles = 24;
            var emission = fx.emission; emission.rateOverTime = 5f;
            var shape = fx.shape; shape.shapeType = ParticleSystemShapeType.Circle; shape.radius = .48f;
            fx.GetComponent<ParticleSystemRenderer>().renderMode = ParticleSystemRenderMode.Billboard;
            fx.Play();
        }

        private static Color BaseAccent(string id)
        {
            switch (id)
            {
                case "nyx": return new Color(.35f,.16f,.62f);
                case "bram": return new Color(.12f,.43f,.34f);
                case "lyra": return new Color(.18f,.48f,.78f);
                case "kael": return new Color(.72f,.22f,.18f);
                default: return new Color(.72f,.38f,.12f);
            }
        }
        private static string Normalize(string id) => string.IsNullOrEmpty(id) ? "auren" : id.ToLowerInvariant();
    }
}
