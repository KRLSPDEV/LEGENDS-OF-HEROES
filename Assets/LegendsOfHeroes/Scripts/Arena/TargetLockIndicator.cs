using UnityEngine;

namespace LegendsOfHeroes.Arena
{
    /// <summary>Small low-cost ring that marks the currently locked enemy.</summary>
    public sealed class TargetLockIndicator : MonoBehaviour
    {
        private HeroCombat combat;
        private LineRenderer ring;
        private void Awake()
        {
            combat = GetComponent<HeroCombat>();
            GameObject marker = new GameObject("Target Lock Ring");
            ring = marker.AddComponent<LineRenderer>();
            ring.useWorldSpace = true;
            ring.loop = true;
            ring.positionCount = 40;
            ring.startWidth = .055f;
            ring.endWidth = .055f;
            ring.material = new Material(Shader.Find("Sprites/Default"));
            ring.startColor = new Color(1f,.25f,.22f,.95f);
            ring.endColor = ring.startColor;
        }
        private void LateUpdate()
        {
            if (combat == null) return;
            Combatant target = combat.LockedTarget;
            if (target == null || !target.IsAlive) { ring.enabled = false; return; }
            ring.enabled = true;
            Vector3 center = target.transform.position + Vector3.up * .08f;
            float radius = 1.05f;
            for (int i=0;i<ring.positionCount;i++)
            {
                float angle = i * Mathf.PI * 2f / ring.positionCount;
                ring.SetPosition(i,center + new Vector3(Mathf.Cos(angle)*radius,0,Mathf.Sin(angle)*radius));
            }
        }
        private void OnDestroy()
        {
            if (ring != null)
            {
                if (ring.material != null) Destroy(ring.material);
                Destroy(ring.gameObject);
            }
        }
    }
}
