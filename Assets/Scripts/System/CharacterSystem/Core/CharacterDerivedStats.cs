// ════════════════════════════════════════════════════════════════════════
// Assets/Scripts/Character/Core/CharacterDerivedStats.cs
// PHASE 3: Simplified derived stats (no weapon/equipment)
// Calculates combat stats from base stats + level + attributes
// ════════════════════════════════════════════════════════════════════════

using System;
using UnityEngine;
using Ascension.Data.SO.Character;

namespace Ascension.Character.Core
{
    [Serializable]
    public class CharacterDerivedStats
    {
        // ══════════════════════════════════════════════════════════════
        // PUBLIC FIELDS (Calculated Stats)
        // ══════════════════════════════════════════════════════════════

        public float AD;
        public float AP;
        public float MaxHP;
        public float Defense;
        public float AttackSpeed;
        public float CritRate;
        public float CritDamage;
        public float Evasion;
        public float Tenacity;
        
        // ══════════════════════════════════════════════════════════════
        // ITEM-ONLY STATS (PHASE 4 - Placeholders for now)
        // ══════════════════════════════════════════════════════════════
        
        public float Lethality;      // Flat armor penetration (ITEM-ONLY)
        public float Penetration;    // % armor penetration (ITEM-ONLY)
        public float Lifesteal;      // % damage converted to healing (ITEM-ONLY)

        // ══════════════════════════════════════════════════════════════
        // PRIVATE FIELDS
        // ══════════════════════════════════════════════════════════════

        [NonSerialized] private bool isDirty = true;

        // ══════════════════════════════════════════════════════════════
        // PUBLIC API
        // ══════════════════════════════════════════════════════════════

        public void MarkDirty() => isDirty = true;
        public bool IsDirty() => isDirty;

        /// <summary>
        /// Calculate all derived stats (PHASE 3: No weapon/items)
        /// </summary>
        public void Calculate(
            CharacterBaseStatsSO baseStats,
            int level,
            CharacterAttributes attributes)
        {
            if (!isDirty) return;

            int levelBonus = level - 1;

            // Apply soft caps to attributes
            float effectiveSTR = ApplySoftCap(attributes.STR, baseStats.attributeSoftCap, baseStats.postSoftCapEfficiency);
            float effectiveINT = ApplySoftCap(attributes.INT, baseStats.attributeSoftCap, baseStats.postSoftCapEfficiency);
            float effectiveAGI = ApplySoftCap(attributes.AGI, baseStats.attributeSoftCap, baseStats.postSoftCapEfficiency);
            float effectiveEND = ApplySoftCap(attributes.END, baseStats.attributeSoftCap, baseStats.postSoftCapEfficiency);
            float effectiveWIS = ApplySoftCap(attributes.WIS, baseStats.attributeSoftCap, baseStats.postSoftCapEfficiency);

            // ═══ ATTACK DAMAGE ═══
            // PHASE 3: Base + attribute scaling only (no weapon)
            // PHASE 4: Add weapon bonuses
            float baseAD = baseStats.BaseAD;
            float attributeAD = effectiveSTR * baseStats.STRtoAD;
            AD = baseAD + attributeAD;

            // ═══ ABILITY POWER ═══
            float baseAP = baseStats.BaseAP;
            float attributeAP = effectiveINT * baseStats.INTtoAP;
            AP = baseAP + attributeAP;

            // ═══ HEALTH ═══
            float levelHP = baseStats.HPPerLevel * levelBonus;
            float attributeHP = effectiveEND * baseStats.ENDtoHP;
            MaxHP = baseStats.BaseHP + levelHP + attributeHP;

            // ═══ DEFENSE ═══
            float levelDefense = baseStats.DefensePerLevel * levelBonus;
            Defense = baseStats.BaseDefense + levelDefense +
                      (effectiveEND * baseStats.ENDtoDefense) +
                      (effectiveWIS * baseStats.WIStoDefense);

            // ═══ ATTACK SPEED ═══
            AttackSpeed = baseStats.BaseAttackSpeed +
                          (effectiveAGI * baseStats.AGItoAttackSpeed);

            // ═══ CRITICAL RATE ═══
            float baseCritRate = baseStats.BaseCritRate + (effectiveAGI * baseStats.AGItoCritRate);
            baseCritRate = Mathf.Min(baseCritRate, baseStats.baseCritRateCap);
            CritRate = Mathf.Min(baseCritRate, baseStats.totalCritRateCap);

            // ═══ CRITICAL DAMAGE ═══
            CritDamage = baseStats.BaseCritDamage;

            // ═══ EVASION ═══
            float levelEvasion = baseStats.EvasionPerLevel * levelBonus;
            float baseEvasion = baseStats.BaseEvasion + levelEvasion + (effectiveAGI * baseStats.AGItoEvasion);
            baseEvasion = Mathf.Min(baseEvasion, baseStats.baseEvasionCap);
            Evasion = Mathf.Min(baseEvasion, baseStats.totalEvasionCap);

            // ═══ TENACITY ═══
            float levelTenacity = baseStats.TenacityPerLevel * levelBonus;
            float baseTenacity = baseStats.BaseTenacity + levelTenacity + (effectiveWIS * baseStats.WIStoTenacity);
            baseTenacity = Mathf.Min(baseTenacity, baseStats.baseTenacityCap);
            Tenacity = Mathf.Min(baseTenacity, baseStats.totalTenacityCap);

            // ═══ ITEM-ONLY STATS (PHASE 3: Set to 0) ═══
            Lethality = 0f;
            Penetration = 0f;
            Lifesteal = 0f;

            isDirty = false;
        }

        /// <summary>
        /// Force recalculation and return self (for chaining)
        /// </summary>
        public CharacterDerivedStats Recalculate(
            CharacterBaseStatsSO baseStats,
            int level,
            CharacterAttributes attributes)
        {
            isDirty = true;
            Calculate(baseStats, level, attributes);
            return this;
        }

        // ══════════════════════════════════════════════════════════════
        // CONSTRUCTORS
        // ══════════════════════════════════════════════════════════════
        
        public CharacterDerivedStats()
        {
            AD = AP = MaxHP = Defense = AttackSpeed = CritRate = CritDamage = Evasion = Tenacity = 0f;
            Lethality = Penetration = Lifesteal = 0f;
            isDirty = true;
        }

        /// <summary>
        /// Snapshot constructor (for immutable copies)
        /// </summary>
        public CharacterDerivedStats(CharacterDerivedStats source)
        {
            AD = source.AD;
            AP = source.AP;
            MaxHP = source.MaxHP;
            Defense = source.Defense;
            AttackSpeed = source.AttackSpeed;
            CritRate = source.CritRate;
            CritDamage = source.CritDamage;
            Evasion = source.Evasion;
            Tenacity = source.Tenacity;
            Lethality = source.Lethality;
            Penetration = source.Penetration;
            Lifesteal = source.Lifesteal;
            isDirty = false;
        }

        // ══════════════════════════════════════════════════════════════
        // PRIVATE METHODS
        // ══════════════════════════════════════════════════════════════

        private float ApplySoftCap(int stat, int softCap, float postCapEfficiency)
        {
            if (stat <= softCap) return stat;
            
            float basePortion = softCap;
            float excessPortion = (stat - softCap) * postCapEfficiency;
            return basePortion + excessPortion;
        }
        
        // ══════════════════════════════════════════════════════════════
        // TODO PHASE 4: ADD EQUIPMENT SUPPORT
        // ══════════════════════════════════════════════════════════════
        
        // When adding equipment, modify Calculate() signature to:
        // public void Calculate(
        //     CharacterBaseStatsSO baseStats,
        //     int level,
        //     CharacterAttributes attributes,
        //     CharacterItemStats itemStats,      // ← Add this
        //     WeaponSO equippedWeapon = null)    // ← Add this
        
        // Then update item-only stats calculation:
        // Lethality = itemStats.bonusLethality;
        // Penetration = Mathf.Min(itemStats.bonusPenetration, baseStats.maxPenetration);
        // Lifesteal = itemStats.bonusLifesteal;
        // CritDamage = baseStats.BaseCritDamage + itemStats.bonusCritDamage;
    }
}