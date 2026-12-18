using UnityEngine;
using LegendsOfHeroes.Heroes;

namespace LegendsOfHeroes.Arena
{
    /// <summary>Cosmetic-only skin flourishes for the locally controlled hero.</summary>
    public sealed class SkinCombatFX : MonoBehaviour
    {
        private string heroId = "auren";
        private string skinId = "default_auren";
        private float nextAccent;
        private static Material fxMaterial;

        public void Configure(string id, string equippedSkin)
        {
            heroId = string.IsNullOrEmpty(id) ? "auren" : id.ToLowerInvariant();
            skinId = string.IsNullOrEmpty(equippedSkin) ? HeroSkinSystem.GetDefaultSkinId(heroId) : equippedSkin;
        }

        public void PlaySkillAccent(int slot, Vector3 position, float radius)
        {
            if (Time.time < nextAccent) return;
            nextAccent = Time.time + .22f;
            Color color = GetColor();
            SpawnBurst(position + Vector3.up * .12f, color, slot == 2 ? 1.35f : .85f, slot == 2 ? 34 : 18);
            SpawnRing(position, color, Mathf.Max(.8f, radius * (slot == 2 ? 1.15f : .72f)), slot == 2 ? .72f : .48f);
        }

        public void PlayBasicAttackAccent(Vector3 position)
        {
            if (Time.time < nextAccent) return;
            nextAccent = Time.time + .12f;
            SpawnBurst(position + Vector3.up * .7f, GetColor(), .55f, 7);
        }

        public void PlayEliminationAccent(Vector3 position)
        {
            Color color = GetColor();
            SpawnBurst(position + Vector3.up * .65f, color, 1.15f, 28);
            SpawnRing(position, color, 1.7f, .62f);
        }

        private Color GetColor()
        {
            string tier = HeroSkinSystem.GetSkinName(heroId, skinId).ToLowerInvariant();
            switch (tier)
            {
                case "collector": return new Color(1f,.72f,.22f,1f);
                case "epic": return new Color(.82f,.28f,1f,1f);
                case "event": return new Color(.28f,1f,.58f,1f);
                case "celestial": return new Color(.22f,.88f,1f,1f);
                default:
                    switch (heroId)
                    {
                        case "nyx": return new Color(.55f,.25f,.95f,1f);
                        case "bram": return new Color(.22f,.72f,.43f,1f);
                        case "lyra": return new Color(.28f,.62f,1f,1f);
                        case "kael": return new Color(1f,.38f,.2f,1f);
                        default: return new Color(1f,.62f,.2f,1f);
                    }
            }
        }

        private static Material MaterialForFX()
        {
            if (fxMaterial == null) fxMaterial = new Material(Shader.Find("Sprites/Default"));
            return fxMaterial;
        }

        private static void SpawnRing(Vector3 position, Color color, float radius, float duration)
        {
            GameObject ring = new GameObject("Skin Signature Ring");
            ring.transform.position = position + Vector3.up * .08f;
            LineRenderer line = ring.AddComponent<LineRenderer>();
            line.useWorldSpace = false; line.loop = true; line.positionCount = 56;
            line.startWidth = .095f; line.endWidth = .018f; line.material = MaterialForFX();
            line.startColor = color; Color fade = color; fade.a = 0f; line.endColor = fade;
            for (int i=0;i<56;i++) { float a=i*Mathf.PI*2f/56f; line.SetPosition(i,new Vector3(Mathf.Cos(a)*radius,0,Mathf.Sin(a)*radius)); }
            ring.AddComponent<SkinFXLifetime>().Initialize(duration, true);
        }

        private static void SpawnBurst(Vector3 position, Color color, float size, int count)
        {
            GameObject burst = new GameObject("Skin Signature Burst");
            burst.transform.position = position;
            ParticleSystem particles = burst.AddComponent<ParticleSystem>();
            var main = particles.main; main.loop=false; main.playOnAwake=false; main.duration=.32f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(.28f,.68f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.2f,3.4f);
            main.startSize = new ParticleSystem.MinMaxCurve(.045f,.12f);
            main.startColor = color; main.maxParticles = 48;
            var emission = particles.emission; emission.rateOverTime=0; emission.SetBursts(new[]{new ParticleSystem.Burst(0,(short)count)});
            var shape = particles.shape; shape.shapeType=ParticleSystemShapeType.Sphere; shape.radius=.16f;
            particles.GetComponent<ParticleSystemRenderer>().material = MaterialForFX();
            particles.Play();
            burst.AddComponent<SkinFXLifetime>().Initialize(.85f, false);
        }
    }

    public sealed class SkinFXLifetime : MonoBehaviour
    {
        private float remaining;
        private bool expand;
        private Vector3 initialScale;
        public void Initialize(float duration, bool expandRing)
        {
            remaining=duration; expand=expandRing; initialScale=transform.localScale;
        }
        private void Update()
        {
            remaining -= Time.deltaTime;
            if (expand) transform.localScale = Vector3.Lerp(initialScale, initialScale * 1.22f, 1f - Mathf.Clamp01(remaining / .72f));
            if (remaining <= 0f) Destroy(gameObject);
        }
    }
}
