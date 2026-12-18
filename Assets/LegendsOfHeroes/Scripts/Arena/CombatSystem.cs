using UnityEngine;
using LegendsOfHeroes.Heroes;

namespace LegendsOfHeroes.Arena
{
    public enum CombatTeam { Blue, Red, Neutral }

    public sealed class Combatant : MonoBehaviour
    {
        [SerializeField] private CombatTeam team;
        [SerializeField] private float maxHealth = 1200f;
        private float health;
        private bool respawnOnDeath = true;
        private bool destroyOnDeath;
        public CombatTeam Team => team;
        public float Health => health;
        public float MaxHealth => maxHealth + EquipmentHealthBonus;
        private float EquipmentHealthBonus { get { MatchEquipmentSystem e=GetComponent<MatchEquipmentSystem>(); return e!=null?e.MaxHealthBonus:0f; } }
        private float EquipmentDefense { get { MatchEquipmentSystem e=GetComponent<MatchEquipmentSystem>(); return e!=null?e.DefenseBonus:0f; } }
        public bool IsAlive => health > 0f;
        public System.Action<float,float> HealthChanged;
        private void Awake() { health = maxHealth; }
        public void Configure(CombatTeam value, float hp) { Configure(value, hp, true, false); }
        public void Configure(CombatTeam value, float hp, bool canRespawn, bool removeOnDeath)
        {
            CancelInvoke(nameof(Respawn)); team=value; maxHealth=hp; health=hp;
            respawnOnDeath=canRespawn; destroyOnDeath=removeOnDeath;
            HealthChanged?.Invoke(health,MaxHealth);
        }
        public void TakeDamage(float amount) { TakeDamage(amount, null); }
        public void TakeDamage(float amount, Combatant source)
        {
            if (!IsAlive || amount <= 0f) return;
            float reduced = amount * (100f / (100f + Mathf.Max(0f, EquipmentDefense)));
            health = Mathf.Max(0f, health-reduced);
            CombatFeedbackHUD.ShowDamage(transform.position + Vector3.up * 2.1f, Mathf.RoundToInt(reduced), source != null && source.Team == team);
            HeroAnimationDriver hitAnimation=GetComponent<HeroAnimationDriver>();
            if(hitAnimation!=null) hitAnimation.PlayHit();
            HealthChanged?.Invoke(health,MaxHealth);
            if (health <= 0f)
            {
                if (source != null && source.Team != team)
                {
                    SkinCombatFX skinFX = source.GetComponent<SkinCombatFX>();
                    if (skinFX != null) skinFX.PlayEliminationAccent(transform.position);
                    MatchEquipmentSystem wallet = source.GetComponent<MatchEquipmentSystem>();
                    int reward = GetComponent<MOBAMinion>() != null ? 35 :
                        GetComponent<HeroCombat>() != null ? 120 :
                        GetComponent<MOBAStructure>() != null ? 100 : 0;
                    if (wallet != null) wallet.AwardGold(reward);
                    HeroProgression progression = source.GetComponent<HeroProgression>();
                    if (progression != null)
                    {
                        int xp = GetComponent<MOBAMinion>() != null ? 30 :
                            GetComponent<HeroCombat>() != null ? 100 :
                            GetComponent<MOBAStructure>() != null ? 60 : 0;
                        progression.AwardExperience(xp);
                    }
                }
                if (destroyOnDeath) Destroy(gameObject, .15f);
                else if (respawnOnDeath) Invoke(nameof(Respawn), 5f);
            }
        }
        public void ApplyEquipmentHealthDelta(float delta)
        {
            health = Mathf.Clamp(health + delta, 0f, MaxHealth);
            HealthChanged?.Invoke(health,MaxHealth);
        }
        public void Heal(float amount)
        {
            if (!IsAlive || amount <= 0f) return;
            health = Mathf.Min(MaxHealth,health+amount);
            HealthChanged?.Invoke(health,MaxHealth);
        }
        private void Respawn() { health=maxHealth; HealthChanged?.Invoke(health,maxHealth); }
    }

    [RequireComponent(typeof(Combatant))]
    public sealed class HeroCombat : MonoBehaviour
    {
        [SerializeField] private float attackRange = 3.2f;
        [SerializeField] private float attackDamage = 95f;
        [SerializeField] private float attackCooldown = 0.85f;
        private Combatant owner;
        private float nextAttack;
        private readonly float[] skillCooldowns = { 7f, 11f, 30f };
        private readonly float[] nextSkills = new float[3];
        private string heroId = "auren";
        private Combatant lockedTarget;
        private Vector3 aimDirection;
        public string LockedTargetName => lockedTarget != null && lockedTarget.IsAlive ? lockedTarget.name : "AUTO TARGET";
        public Combatant LockedTarget => lockedTarget != null && lockedTarget.IsAlive ? lockedTarget : null;
        public string HeroId => heroId;
        public void SetAimDirection(Vector3 direction)
        {
            direction.y=0f;
            if(direction.sqrMagnitude>.01f) aimDirection=direction.normalized;
        }
        public float GetSkillCooldownRemaining(int slot)
        {
            if (slot < 0 || slot >= nextSkills.Length) return 0f;
            return Mathf.Max(0f, nextSkills[slot] - Time.time);
        }
        public float GetSkillCooldownDuration(int slot)
        {
            if (slot < 0 || slot >= skillCooldowns.Length) return 0f;
            return skillCooldowns[slot];
        }
        private void Awake() { owner=GetComponent<Combatant>(); }
        public void Configure(string id) { heroId=string.IsNullOrEmpty(id)?"auren":id.ToLowerInvariant(); }
        public void CycleTarget()
        {
            var candidates = new System.Collections.Generic.List<Combatant>();
            foreach (Combatant candidate in FindObjectsOfType<Combatant>())
            {
                if (candidate == owner || candidate.Team == owner.Team || candidate.Team == CombatTeam.Neutral || !candidate.IsAlive) continue;
                MOBAStructure structure = candidate.GetComponent<MOBAStructure>();
                if (structure != null && !structure.CanBeTargeted) continue;
                if (Vector3.Distance(transform.position, candidate.transform.position) <= 18f) candidates.Add(candidate);
            }
            candidates.Sort((a,b) =>
                Vector3.Distance(transform.position,a.transform.position).CompareTo(
                Vector3.Distance(transform.position,b.transform.position)));
            if (candidates.Count == 0) { lockedTarget = null; return; }
            int current = candidates.IndexOf(lockedTarget);
            lockedTarget = candidates[(current + 1) % candidates.Count];
        }
        private Combatant FindAimedTarget(float range)
        {
            if(aimDirection.sqrMagnitude>.01f)
            {
                Combatant best=null; float bestScore=float.MaxValue;
                foreach(Combatant candidate in FindObjectsOfType<Combatant>())
                {
                    if(candidate==owner || candidate.Team==owner.Team || !candidate.IsAlive) continue;
                    MOBAStructure structure=candidate.GetComponent<MOBAStructure>();
                    if(structure!=null && !structure.CanBeTargeted) continue;
                    Vector3 offset=candidate.transform.position-transform.position; offset.y=0f;
                    float distance=offset.magnitude;
                    if(distance>range || distance<.01f) continue;
                    float alignment=Vector3.Dot(aimDirection,offset/distance);
                    if(alignment<.35f) continue;
                    float score=distance+(1f-alignment)*range*1.8f;
                    if(score<bestScore){bestScore=score;best=candidate;}
                }
                if(best!=null) return best;
            }
            return FindPreferredTarget(range);
        }
        private Combatant FindPreferredTarget(float range)
        {
            if (lockedTarget != null && lockedTarget.IsAlive &&
                lockedTarget.Team != owner.Team && lockedTarget.Team != CombatTeam.Neutral &&
                Vector3.Distance(transform.position,lockedTarget.transform.position) <= range)
                return lockedTarget;
            lockedTarget = null;
            return FindTarget(range);
        }
        public void BasicAttack()
        {
            if (!owner.IsAlive || Time.time < nextAttack) return;
            Combatant target=FindPreferredTarget(attackRange+0.6f);
            if (target==null) return;
            MatchEquipmentSystem equipment=GetComponent<MatchEquipmentSystem>();
            float speedBonus=equipment!=null?equipment.AttackSpeedBonus:0f;
            nextAttack=Time.time+attackCooldown/(1f+speedBonus);
            Face(target.transform.position);
            HeroAnimationDriver animation=GetComponent<HeroAnimationDriver>(); if(animation!=null) animation.PlayAttack();
            HeroAbilityVFX.PlayBasicAttack(heroId,transform.position,target.transform.position);
            target.TakeDamage((attackDamage + EquipmentPhysicalBonus) * DamageMultiplier, owner);
            SkinCombatFX skinFX = GetComponent<SkinCombatFX>();
            if (skinFX != null) skinFX.PlayBasicAttackAccent(target.transform.position);
            Debug.Log(heroId+" basic attack hit "+target.name);
        }
        public void UseSkill(int slot)
        {
            if (slot<0 || slot>2 || !owner.IsAlive || Time.time<nextSkills[slot]) return;
            Combatant target=FindAimedTarget(slot==0?5.5f:8f);
            if (target==null) return;
            nextSkills[slot]=Time.time+skillCooldowns[slot];
            Face(target.transform.position);
            HeroAnimationDriver animation=GetComponent<HeroAnimationDriver>(); if(animation!=null) animation.PlaySkill();
            if (slot==0) SkillOne(target);
            else if (slot==1) SkillTwo(target);
            else SkillUltimate(target);
            SkinCombatFX skinFX = GetComponent<SkinCombatFX>();
            if (skinFX != null) skinFX.PlaySkillAccent(slot, target.transform.position, slot==0?1.4f:slot==1?3.5f:5f);
        }
        private float EquipmentPhysicalBonus
        {
            get { MatchEquipmentSystem e=GetComponent<MatchEquipmentSystem>(); return e!=null?e.PhysicalAttackBonus:0f; }
        }
        private float EquipmentDamageBonus
        {
            get
            {
                MatchEquipmentSystem e=GetComponent<MatchEquipmentSystem>();
                return e==null?0f:(heroId=="lyra"?e.MagicPowerBonus:e.PhysicalAttackBonus);
            }
        }
        private float DamageMultiplier
        {
            get
            {
                MOBATeamBuff buff=GetComponent<MOBATeamBuff>();
                HeroProgression progression=GetComponent<HeroProgression>();
                float teamMultiplier=buff!=null?buff.DamageMultiplier:1f;
                return teamMultiplier*(progression!=null?progression.DamageMultiplier:1f);
            }
        }
        private void SkillOne(Combatant target)
        {
            if (heroId=="nyx") { transform.position=Vector3.MoveTowards(transform.position,target.transform.position,2.4f); target.TakeDamage((210f+EquipmentDamageBonus)*DamageMultiplier,owner); }
            else if (heroId=="lyra") { HeroAbilityVFX.PlayBasicAttack(heroId,transform.position,target.transform.position); target.TakeDamage((190f+EquipmentDamageBonus)*DamageMultiplier,owner); }
            else if (heroId=="bram") { owner.Heal(180f); target.TakeDamage((100f+EquipmentDamageBonus)*DamageMultiplier,owner); }
            else if (heroId=="kael") { HeroAbilityVFX.PlayBasicAttack(heroId,transform.position,target.transform.position); target.TakeDamage((230f+EquipmentDamageBonus)*DamageMultiplier,owner); }
            else { transform.position=Vector3.MoveTowards(transform.position,target.transform.position,2f); target.TakeDamage((180f+EquipmentDamageBonus)*DamageMultiplier,owner); }
            HeroAbilityVFX.Play(heroId,0,transform.position,1.4f);
        }
        private void SkillTwo(Combatant target)
        {
            float damage=heroId=="kael"?260f:heroId=="lyra"?240f:heroId=="nyx"?220f:heroId=="bram"?120f:200f;
            foreach (Combatant enemy in EnemiesInRadius(target.transform.position,3.5f)) enemy.TakeDamage((damage+EquipmentDamageBonus)*DamageMultiplier,owner);
            if (heroId=="bram") owner.Heal(260f);
            HeroAbilityVFX.Play(heroId,1,target.transform.position,3.5f);
        }
        private void SkillUltimate(Combatant target)
        {
            float damage=heroId=="lyra"?520f:heroId=="nyx"?460f:heroId=="kael"?430f:heroId=="bram"?280f:390f;
            foreach (Combatant enemy in EnemiesInRadius(target.transform.position,5f)) enemy.TakeDamage((damage+EquipmentDamageBonus)*DamageMultiplier,owner);
            if (heroId=="bram") owner.Heal(420f);
            HeroAbilityVFX.Play(heroId,2,target.transform.position,5f);
        }
        private Combatant FindTarget(float range)
        {
            Combatant best=null; float bestDistance=range;
            foreach (Combatant c in FindObjectsOfType<Combatant>())
            {
                if (c==owner || c.Team==owner.Team || !c.IsAlive) continue;
                MOBAStructure structure=c.GetComponent<MOBAStructure>();
                if(structure!=null && !structure.CanBeTargeted) continue;
                float d=Vector3.Distance(transform.position,c.transform.position);
                if (d<bestDistance) { best=c; bestDistance=d; }
            }
            return best;
        }
        private Combatant[] EnemiesInRadius(Vector3 center,float radius)
        {
            var all=FindObjectsOfType<Combatant>();
            var list=new System.Collections.Generic.List<Combatant>();
            foreach (Combatant c in all)
                if (c!=owner && c.Team!=owner.Team && c.IsAlive && (c.GetComponent<MOBAStructure>()==null || c.GetComponent<MOBAStructure>().CanBeTargeted) && Vector3.Distance(center,c.transform.position)<=radius) list.Add(c);
            return list.ToArray();
        }
        private void Face(Vector3 point)
        {
            Vector3 flat=point-transform.position; flat.y=0;
            if(flat.sqrMagnitude>.01f) transform.rotation=Quaternion.LookRotation(flat);
        }
        private static void SpawnPulse(Vector3 pos,Color color,float radius)
        {
            GameObject fx=new GameObject("Ability Pulse");
            fx.transform.position=pos+Vector3.up*.15f;
            var line=fx.AddComponent<LineRenderer>();
            line.useWorldSpace=false; line.loop=true; line.positionCount=48; line.startWidth=.07f; line.endWidth=.015f;
            line.material=new Material(Shader.Find("Sprites/Default")); line.startColor=color; line.endColor=new Color(color.r,color.g,color.b,0);
            for(int i=0;i<48;i++){float a=i*Mathf.PI*2/48;line.SetPosition(i,new Vector3(Mathf.Cos(a)*radius,0,Mathf.Sin(a)*radius));}
            Object.Destroy(fx,.35f);
        }
    }
}