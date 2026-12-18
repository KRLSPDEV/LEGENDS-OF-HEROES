using System;
using System.Collections.Generic;
using UnityEngine;

namespace LegendsOfHeroes.Arena
{
    public enum MatchEquipmentStat { PhysicalAttack, MagicPower, Defense, MaxHealth, AttackSpeed, MoveSpeed }

    [Serializable]
    public sealed class MatchEquipmentItem
    {
        public string id;
        public string title;
        public string description;
        public int cost;
        public MatchEquipmentStat stat;
        public float value;
        public bool unique;
    }

    /// <summary>Local match-only gold and six equipment slots for the offline prototype.</summary>
    [RequireComponent(typeof(Combatant))]
    public sealed class MatchEquipmentSystem : MonoBehaviour
    {
        public const int SlotCount = 6;
        private const float StartingGold = 2000f;
        private const float PassiveGoldPerSecond = 1.5f;
        private readonly string[] slots = new string[SlotCount];
        private readonly Dictionary<string, MatchEquipmentItem> catalog = new Dictionary<string, MatchEquipmentItem>();
        private Combatant owner;
        private float gold = StartingGold;
        private float nextPassiveGold;
        private float bonusPhysical, bonusMagic, bonusDefense, bonusHealth, bonusAttackSpeed, bonusMoveSpeed;

        public float Gold => gold;
        public IReadOnlyList<string> Slots => slots;
        public event Action Changed;
        public float PhysicalAttackBonus => bonusPhysical;
        public float MagicPowerBonus => bonusMagic;
        public float DefenseBonus => bonusDefense;
        public float MaxHealthBonus => bonusHealth;
        public float AttackSpeedBonus => bonusAttackSpeed;
        public float MoveSpeedBonus => bonusMoveSpeed;

        private void Awake()
        {
            owner = GetComponent<Combatant>();
            BuildCatalog();
            nextPassiveGold = Time.time + 1f;
        }

        private void Update()
        {
            if (owner == null || !owner.IsAlive) return;
            if (Time.time >= nextPassiveGold)
            {
                gold += PassiveGoldPerSecond;
                nextPassiveGold = Time.time + 1f;
                Changed?.Invoke();
            }
        }

        public IReadOnlyList<MatchEquipmentItem> GetCatalog()
        {
            return new List<MatchEquipmentItem>(catalog.Values);
        }

        public bool TryBuy(string itemId)
        {
            if (!catalog.TryGetValue(itemId, out MatchEquipmentItem item)) return false;
            int empty = Array.IndexOf(slots, null);
            if (empty < 0 || gold < item.cost) return false;
            if (item.unique && Array.IndexOf(slots, itemId) >= 0) return false;
            gold -= item.cost;
            slots[empty] = itemId;
            Recalculate();
            Changed?.Invoke();
            return true;
        }

        public bool SellSlot(int slot)
        {
            if (slot < 0 || slot >= SlotCount || string.IsNullOrEmpty(slots[slot])) return false;
            MatchEquipmentItem item = catalog[slots[slot]];
            gold += Mathf.RoundToInt(item.cost * .6f);
            slots[slot] = null;
            Recalculate();
            Changed?.Invoke();
            return true;
        }

        public void AwardGold(int amount)
        {
            if (amount <= 0) return;
            gold = Mathf.Min(99999f, gold + amount);
            Changed?.Invoke();
        }

        public MatchEquipmentItem FindItem(string id)
        {
            return catalog.TryGetValue(id, out MatchEquipmentItem item) ? item : null;
        }

        private void Recalculate()
        {
            float previousHealthBonus=bonusHealth;
            bonusPhysical=bonusMagic=bonusDefense=bonusHealth=bonusAttackSpeed=bonusMoveSpeed=0f;
            foreach (string id in slots)
            {
                if (string.IsNullOrEmpty(id) || !catalog.TryGetValue(id, out MatchEquipmentItem item)) continue;
                switch (item.stat)
                {
                    case MatchEquipmentStat.PhysicalAttack: bonusPhysical += item.value; break;
                    case MatchEquipmentStat.MagicPower: bonusMagic += item.value; break;
                    case MatchEquipmentStat.Defense: bonusDefense += item.value; break;
                    case MatchEquipmentStat.MaxHealth: bonusHealth += item.value; break;
                    case MatchEquipmentStat.AttackSpeed: bonusAttackSpeed += item.value; break;
                    case MatchEquipmentStat.MoveSpeed: bonusMoveSpeed += item.value; break;
                }
            }
            if(owner!=null) owner.ApplyEquipmentHealthDelta(bonusHealth-previousHealthBonus);
        }

        private void BuildCatalog()
        {
            Add("blade", "Warrior Blade", "Physical attack +35", 900, MatchEquipmentStat.PhysicalAttack, 35);
            Add("arcane_tome", "Arcane Tome", "Magic power +45", 950, MatchEquipmentStat.MagicPower, 45);
            Add("guardian_mail", "Guardian Mail", "Defense +40", 850, MatchEquipmentStat.Defense, 40);
            Add("vitality_orb", "Vitality Orb", "Max health +500", 800, MatchEquipmentStat.MaxHealth, 500);
            Add("swift_boots", "Swift Boots", "Movement speed +12%", 700, MatchEquipmentStat.MoveSpeed, .12f);
            Add("rapid_gauntlet", "Rapid Gauntlet", "Attack speed +15%", 1000, MatchEquipmentStat.AttackSpeed, .15f);
            Add("greatsword", "Greatsword", "Physical attack +65", 1800, MatchEquipmentStat.PhysicalAttack, 65);
            Add("star_staff", "Star Staff", "Magic power +80", 1900, MatchEquipmentStat.MagicPower, 80);
            Add("aegis_plate", "Aegis Plate", "Defense +75", 1700, MatchEquipmentStat.Defense, 75);
            Add("phoenix_heart", "Phoenix Heart", "Max health +900", 1600, MatchEquipmentStat.MaxHealth, 900);
            Add("wind_runners", "Wind Runners", "Movement speed +20%", 1500, MatchEquipmentStat.MoveSpeed, .20f);
            Add("storm_blades", "Storm Blades", "Attack speed +28%", 1850, MatchEquipmentStat.AttackSpeed, .28f);
        }

        private void Add(string id,string title,string description,int cost,MatchEquipmentStat stat,float value)
        {
            catalog[id] = new MatchEquipmentItem { id=id,title=title,description=description,cost=cost,stat=stat,value=value,unique=true };
        }
    }
}
