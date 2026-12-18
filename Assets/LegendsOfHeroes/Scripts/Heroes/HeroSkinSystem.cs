using UnityEngine;
using LegendsOfHeroes.Shop;

namespace LegendsOfHeroes.Heroes
{
    /// <summary>Local cosmetic skin ownership, selection, palette swaps and lightweight ambient VFX.</summary>
    public static class HeroSkinSystem
    {
        private const string SelectedPrefix = "LOH_SKIN_SELECTED_";
        public const int AlternateSkinPrice = 1500;

        public static string GetAlternateSkinId(string heroId) => "skin_" + Normalize(heroId) + "_celestial";
        public static string GetDefaultSkinId(string heroId) => "default_" + Normalize(heroId);
        public static string GetSelectedSkinId(string heroId)
        {
            string selected = PlayerPrefs.GetString(SelectedPrefix + Normalize(heroId), GetDefaultSkinId(heroId));
            if (selected != GetDefaultSkinId(heroId) && selected != GetAlternateSkinId(heroId)) return GetDefaultSkinId(heroId);
            return selected;
        }
        public static string GetSkinName(string heroId, string skinId)
        {
            return skinId == GetAlternateSkinId(heroId) ? "CELESTIAL" : "DEFAULT";
        }
        public static bool IsAlternateOwned(string heroId, ShopSystem shop)
        {
            return shop != null && shop.IsOwned(GetAlternateSkinId(heroId));
        }
        public static void Equip(string heroId, string skinId)
        {
            heroId = Normalize(heroId);
            if (skinId != GetDefaultSkinId(heroId) && skinId != GetAlternateSkinId(heroId)) return;
            PlayerPrefs.SetString(SelectedPrefix + heroId, skinId);
            PlayerPrefs.Save();
        }
        public static bool TryUnlockAndEquip(string heroId, ShopSystem shop)
        {
            if (shop == null) return false;
            string id = GetAlternateSkinId(heroId);
            if (!shop.IsOwned(id) && !shop.TryPurchase(id)) return false;
            Equip(heroId, id);
            return true;
        }
        public static void Apply(GameObject model, string heroId, string skinId)
        {
            if (model == null) return;
            heroId = Normalize(heroId);
            bool celestial = skinId == GetAlternateSkinId(heroId);
            Color accent = celestial ? new Color(.20f,.86f,.92f) : BaseAccent(heroId);
            Color cloth = celestial ? new Color(.12f,.19f,.34f) : new Color(.10f,.12f,.19f);
            Color metal = celestial ? new Color(.72f,.91f,1f) : new Color(.62f,.69f,.78f);
            foreach (Renderer renderer in model.GetComponentsInChildren<Renderer>(true))
            {
                string part = renderer.gameObject.name;
                Color? tint = null;
                if (part.Contains("Chest Armor") || part.Contains("Shoulder") || part.Contains("Crest") ||
                    part.Contains("Gem") || part.Contains("Hood Rim") || part.Contains("Staff Crystal") ||
                    part.Contains("Arcane Orb") || part.Contains("Bow Upper") || part.Contains("Bow Lower") ||
                    part.Contains("Weapon Guard") || part.Contains("Blade Tip") || part.Contains("Quiver"))
                    tint = accent;
                else if (part.Contains("Tunic") || part.Contains("Upper limb")) tint = cloth;
                else if (part.Contains("Boot") || part.Contains("Joint") || part.Contains("Lower limb") ||
                    part.Contains("Weapon Blade") || part.Contains("Mage Staff") || part.Contains("Bow Grip"))
                    tint = metal;
                else if (part.Contains("Cape") || part.Contains("Cloak")) tint = celestial ? new Color(.07f,.30f,.40f) : new Color(.055f,.07f,.12f);
                if (tint.HasValue)
                {
                    foreach (Material material in renderer.materials) material.color = tint.Value;
                }
            }
            ApplyAmbientEffect(model, celestial ? accent : BaseAccent(heroId), celestial);
        }
        private static void ApplyAmbientEffect(GameObject model, Color color, bool enabled)
        {
            ParticleSystem fx = model.GetComponent<ParticleSystem>();
            if (!enabled)
            {
                if (fx != null) Object.Destroy(fx);
                return;
            }
            if (fx == null) fx = model.AddComponent<ParticleSystem>();
            var main = fx.main;
            main.loop = true; main.playOnAwake = true; main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.startLifetime = .75f; main.startSpeed = .18f; main.startSize = .075f; main.startColor = color;
            main.maxParticles = 24;
            var emission = fx.emission; emission.rateOverTime = 5f;
            var shape = fx.shape; shape.shapeType = ParticleSystemShapeType.Circle; shape.radius = .48f;
            var renderer = fx.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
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
