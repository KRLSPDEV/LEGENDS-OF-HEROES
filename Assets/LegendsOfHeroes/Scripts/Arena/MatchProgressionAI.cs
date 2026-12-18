using UnityEngine;
using System.Collections.Generic;

namespace LegendsOfHeroes.Arena
{
    /// <summary>Offline match rewards, simple team bots, and Lord lane pressure.</summary>
    public sealed class MOBATeamBuff : MonoBehaviour
    {
        public float DamageMultiplier { get; private set; } = 1f;
        public float MoveMultiplier { get; private set; } = 1f;
        private float expiresAt;
        public void Apply(float damage, float move, float duration)
        {
            DamageMultiplier = Mathf.Max(DamageMultiplier, damage);
            MoveMultiplier = Mathf.Max(MoveMultiplier, move);
            expiresAt = Mathf.Max(expiresAt, Time.time + duration);
        }
        private void Update()
        {
            if (expiresAt > 0 && Time.time >= expiresAt)
            {
                DamageMultiplier = 1f; MoveMultiplier = 1f; expiresAt = 0;
            }
        }
    }

    public static class MOBAMatchRewards
    {
        public static void AwardNearbyTeam(Vector3 position, CombatTeam team, string objective)
        {
            if (team == CombatTeam.Neutral) return;
            float damage = objective.Contains("Sentinel") ? 1.18f : objective == "Turtle" ? 1.10f : 1.05f;
            float move = objective.Contains("Sentinel") ? 1.08f : 1.04f;
            float duration = objective.Contains("Sentinel") ? 75f : objective == "Turtle" ? 90f : 45f;
            foreach (HeroCombat hero in Object.FindObjectsOfType<HeroCombat>())
            {
                Combatant stats = hero.GetComponent<Combatant>();
                if (stats != null && stats.Team == team && stats.IsAlive)
                {
                    MOBATeamBuff buff = hero.GetComponent<MOBATeamBuff>();
                    if (buff == null) buff = hero.gameObject.AddComponent<MOBATeamBuff>();
                    buff.Apply(damage, move, duration);
                }
            }
            Debug.Log(team + " team earned " + objective + " reward.");
        }
    }

    public sealed class MOBABotAI : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 3.4f;
        [SerializeField] private float preferredRange = 2.8f;
        private Combatant stats;
        private HeroCombat combat;
        private float thinkAt;
        private Vector3 laneGoal;
        private bool initialized;
        public void Initialize(CombatTeam team, Vector3 goal)
        {
            stats = GetComponent<Combatant>();
            combat = GetComponent<HeroCombat>();
            laneGoal = goal; initialized = true;
        }
        private void Awake() { stats = GetComponent<Combatant>(); combat = GetComponent<HeroCombat>(); }
        private void Update()
        {
            if (!initialized || stats == null || !stats.IsAlive) return;
            if (Time.time < thinkAt) return;
            thinkAt = Time.time + .25f;
            Combatant target = FindEnemy(7.5f);
            if (target != null)
            {
                Vector3 delta = target.transform.position - transform.position; delta.y = 0;
                if (delta.sqrMagnitude > preferredRange * preferredRange)
                    transform.position += delta.normalized * moveSpeed * .25f;
                if (delta.sqrMagnitude > .01f) transform.rotation = Quaternion.LookRotation(delta);
                if (combat != null)
                {
                    if (Random.value < .18f) combat.UseSkill(Random.Range(0, 3));
                    else combat.BasicAttack();
                }
            }
            else
            {
                Vector3 delta = laneGoal - transform.position; delta.y = 0;
                if (delta.magnitude > 1.5f)
                {
                    transform.position += delta.normalized * moveSpeed * .25f;
                    if (delta.sqrMagnitude > .01f) transform.rotation = Quaternion.LookRotation(delta);
                }
            }
        }
        private Combatant FindEnemy(float range)
        {
            Combatant best = null; float nearest = range;
            foreach (Combatant c in FindObjectsOfType<Combatant>())
            {
                if (c == stats || c.Team == stats.Team || c.Team == CombatTeam.Neutral || !c.IsAlive) continue;
                if (c.GetComponent<MOBAStructure>() != null && !c.GetComponent<MOBAStructure>().CanBeTargeted) continue;
                float d = Vector3.Distance(transform.position, c.transform.position);
                if (d < nearest) { nearest = d; best = c; }
            }
            return best;
        }
    }

    public sealed class MOBALordLanePusher : MonoBehaviour
    {
        private Combatant stats;
        private Vector3[] path;
        private int index;
        private float speed = 2.1f;
        private CombatTeam team;
        public void Initialize(CombatTeam ownerTeam, Vector3[] lanePath) { team=ownerTeam; path=(Vector3[])lanePath.Clone(); index=0; }
        private void Awake() { stats = GetComponent<Combatant>(); }
        private void Update()
        {
            if (stats == null || !stats.IsAlive || path == null || index >= path.Length) return;
            Vector3 target = path[index]; target.y = transform.position.y;
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
            Vector3 dir = target - transform.position;
            if (dir.sqrMagnitude > .01f) transform.rotation = Quaternion.LookRotation(dir);
            if (Vector3.Distance(transform.position, target) < 1.1f) index++;
            // The empowered Lord pressures nearby enemy structures and units.
            foreach (Combatant enemy in FindObjectsOfType<Combatant>())
            {
                if (enemy.Team == team || enemy.Team == CombatTeam.Neutral || !enemy.IsAlive) continue;
                if (Vector3.Distance(transform.position, enemy.transform.position) < 3.8f)
                    enemy.TakeDamage(115f * Time.deltaTime);
            }
        }
    }
}
