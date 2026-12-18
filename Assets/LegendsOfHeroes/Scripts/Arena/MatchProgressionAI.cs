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
        [SerializeField, Range(.1f,.6f)] private float retreatHealthRatio = .3f;
        [SerializeField, Range(.5f,.95f)] private float returnHealthRatio = .78f;
        private Combatant stats;
        private HeroCombat combat;
        private float thinkAt;
        private Vector3 laneGoal;
        private Vector3 homePosition;
        private bool initialized;
        private bool retreating;

        public void Initialize(CombatTeam team, Vector3 goal)
        {
            stats = GetComponent<Combatant>();
            combat = GetComponent<HeroCombat>();
            laneGoal = goal;
            homePosition = transform.position;
            initialized = true;
        }

        private void Awake()
        {
            stats = GetComponent<Combatant>();
            combat = GetComponent<HeroCombat>();
        }

        private void Update()
        {
            if (!initialized || stats == null || !stats.IsAlive) return;
            if (Time.time < thinkAt) return;
            thinkAt = Time.time + .22f;

            float healthRatio = stats.MaxHealth > 0f ? stats.Health / stats.MaxHealth : 1f;
            if (!retreating && healthRatio <= retreatHealthRatio) retreating = true;
            if (retreating)
            {
                MoveToward(homePosition, moveSpeed * .9f);
                if (Vector3.Distance(transform.position, homePosition) < 3.2f)
                {
                    stats.Heal(24f);
                    if (healthRatio >= returnHealthRatio) retreating = false;
                }
                return;
            }

            Combatant target = FindEnemy(9f);
            Combatant threatToAlly = FindThreatNearAllyStructure(10f);
            if (threatToAlly != null && (target == null || ScoreTarget(threatToAlly) > ScoreTarget(target)))
                target = threatToAlly;

            if (target != null)
            {
                Vector3 delta = target.transform.position - transform.position;
                delta.y = 0f;
                float range = target.GetComponent<MOBAStructure>() != null ? 4.2f : preferredRange;
                if (delta.sqrMagnitude > range * range)
                    MoveToward(target.transform.position, moveSpeed);
                else
                    Face(target.transform.position);

                if (combat != null)
                {
                    if (Random.value < .32f) combat.UseSkill(Random.Range(0, 3));
                    else combat.BasicAttack();
                }
                return;
            }

            MoveToward(laneGoal, moveSpeed);
        }

        private void MoveToward(Vector3 destination, float speed)
        {
            Vector3 delta = destination - transform.position;
            delta.y = 0f;
            if (delta.magnitude <= 1.25f) return;
            Vector3 step = delta.normalized * speed * .22f;
            transform.position += step;
            Face(transform.position + delta);
        }

        private void Face(Vector3 point)
        {
            Vector3 direction = point - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > .01f)
                transform.rotation = Quaternion.LookRotation(direction);
        }

        private Combatant FindEnemy(float range)
        {
            Combatant best = null;
            float bestScore = float.NegativeInfinity;
            foreach (Combatant candidate in FindObjectsOfType<Combatant>())
            {
                if (candidate == stats || candidate.Team == stats.Team ||
                    candidate.Team == CombatTeam.Neutral || !candidate.IsAlive) continue;
                MOBAStructure structure = candidate.GetComponent<MOBAStructure>();
                if (structure != null && !structure.CanBeTargeted) continue;
                float distance = Vector3.Distance(transform.position, candidate.transform.position);
                if (distance > range) continue;
                float score = ScoreTarget(candidate) - distance * .12f;
                if (score > bestScore) { bestScore = score; best = candidate; }
            }
            return best;
        }

        private Combatant FindThreatNearAllyStructure(float range)
        {
            Combatant best = null;
            float bestDistance = range;
            foreach (MOBAStructure structure in FindObjectsOfType<MOBAStructure>())
            {
                Combatant structureStats = structure.GetComponent<Combatant>();
                if (structureStats == null || structureStats.Team != stats.Team || !structureStats.IsAlive)
                    continue;
                foreach (Combatant candidate in FindObjectsOfType<Combatant>())
                {
                    if (candidate == stats || candidate.Team == stats.Team ||
                        candidate.Team == CombatTeam.Neutral || !candidate.IsAlive ||
                        candidate.GetComponent<MOBAStructure>() != null) continue;
                    float threatDistance = Vector3.Distance(structure.transform.position, candidate.transform.position);
                    float botDistance = Vector3.Distance(transform.position, candidate.transform.position);
                    if (threatDistance <= 10f && botDistance < bestDistance)
                    {
                        bestDistance = botDistance;
                        best = candidate;
                    }
                }
            }
            return best;
        }

        private float ScoreTarget(Combatant candidate)
        {
            if (candidate.GetComponent<MOBAMinion>() != null) return 3f;
            if (candidate.GetComponent<HeroCombat>() != null) return 4f;
            if (candidate.GetComponent<MOBAStructure>() != null) return 2f;
            return 1f;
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
