// ════════════════════════════════════════════════════════════════════════
// Assets/Scripts/Data/PlayerData.cs
// PHASE 3: Main player data container for save/load
// Simplified for character creation - will expand in Phase 4
// ════════════════════════════════════════════════════════════════════════

using System;
using UnityEngine;
using Ascension.Character.Core;
using Ascension.Data.SO.Character;

namespace Ascension.Data
{
    /// <summary>
    /// Main player data container - serialized to JSON for save/load
    /// PHASE 3: Basic character data only
    /// PHASE 4: Add inventory, equipment, quests, etc.
    /// </summary>
    [Serializable]
    public class PlayerData
    {
        // ══════════════════════════════════════════════════════════════
        // IDENTITY
        // ══════════════════════════════════════════════════════════════
        
        public string playerName;
        
        // ══════════════════════════════════════════════════════════════
        // PROGRESSION SYSTEMS
        // ══════════════════════════════════════════════════════════════
        
        public CharacterLevelSystem levelSystem = new CharacterLevelSystem();
        public CharacterAttributes attributes = new CharacterAttributes();
        public CharacterDerivedStats derivedStats = new CharacterDerivedStats();
        
        // ══════════════════════════════════════════════════════════════
        // RUNTIME STATE (saved but not shown in character creation)
        // ══════════════════════════════════════════════════════════════
        
        public float currentHP;
        
        // ══════════════════════════════════════════════════════════════
        // GAME FLOW FLAGS
        // ══════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Has the player seen the intro cutscene?
        /// Used to skip it on Continue Game
        /// </summary>
        public bool introCutscenePlayed = false;
        
        // ══════════════════════════════════════════════════════════════
        // QUICK ACCESS PROPERTIES
        // ══════════════════════════════════════════════════════════════
        
        // Level System
        public int Level => levelSystem.level;
        public int CurrentExp => levelSystem.currentEXP;
        public int AttributePoints => levelSystem.unallocatedPoints;
        
        // Combat Stats
        public float CurrentHP => currentHP;
        public float MaxHP => derivedStats.MaxHP;
        
        // Derived Stats
        public float AD => derivedStats.AD;
        public float AP => derivedStats.AP;
        public float Defense => derivedStats.Defense;
        public float AttackSpeed => derivedStats.AttackSpeed;
        public float CritRate => derivedStats.CritRate;
        public float CritDamage => derivedStats.CritDamage;
        public float Evasion => derivedStats.Evasion;
        public float Tenacity => derivedStats.Tenacity;
        
        // ══════════════════════════════════════════════════════════════
        // INITIALIZATION
        // ══════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Initialize new character (called during character creation)
        /// </summary>
        public void Initialize(string name, CharacterBaseStatsSO baseStats)
        {
            playerName = name;
            
            // Initialize level system
            levelSystem.Initialize(baseStats);
            
            // Set starting attributes
            attributes = new CharacterAttributes(
                baseStats.startingSTR,
                baseStats.startingINT,
                baseStats.startingAGI,
                baseStats.startingEND,
                baseStats.startingWIS
            );
            
            // Calculate initial stats
            RecalculateStats(baseStats, fullHeal: true);
            
            // Game flow
            introCutscenePlayed = false;
        }
        
        // ══════════════════════════════════════════════════════════════
        // STAT RECALCULATION
        // ══════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Recalculate all derived stats
        /// Call after: attribute allocation, level up, equipment change (Phase 4)
        /// </summary>
        public void RecalculateStats(CharacterBaseStatsSO baseStats, bool fullHeal = false)
        {
            float oldMaxHP = derivedStats.MaxHP;

            derivedStats.Recalculate(
                baseStats,
                levelSystem.level,
                attributes
            );

            // Update current HP when max HP changes
            if (fullHeal || oldMaxHP <= 0)
            {
                currentHP = derivedStats.MaxHP;
            }
            else
            {
                // Maintain HP percentage
                float hpPercent = currentHP / oldMaxHP;
                currentHP = derivedStats.MaxHP * hpPercent;
                currentHP = Mathf.Clamp(currentHP, 0, derivedStats.MaxHP);
            }
        }
        
        // ══════════════════════════════════════════════════════════════
        // EXPERIENCE & LEVELING
        // ══════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Add EXP and handle level ups
        /// Returns true if leveled up
        /// </summary>
        public bool AddExperience(int amount, CharacterBaseStatsSO baseStats)
        {
            int levelsGained = levelSystem.AddExperience(amount, baseStats);

            if (levelsGained > 0)
            {
                RecalculateStats(baseStats, fullHeal: false);
                currentHP = derivedStats.MaxHP; // Full heal on level up
                return true;
            }

            return false;
        }
        
        // ══════════════════════════════════════════════════════════════
        // COMBAT (PHASE 4)
        // ══════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Heal player
        /// </summary>
        public void Heal(float amount)
        {
            currentHP = Mathf.Min(derivedStats.MaxHP, currentHP + amount);
        }
        
        /// <summary>
        /// Take damage
        /// </summary>
        public void TakeDamage(float amount)
        {
            currentHP = Mathf.Max(0, currentHP - amount);
        }
        
        /// <summary>
        /// Check if dead
        /// </summary>
        public bool IsDead() => currentHP <= 0;
        
        // ══════════════════════════════════════════════════════════════
        // TODO PHASE 4: ADD THESE SYSTEMS
        // ══════════════════════════════════════════════════════════════
        
        // public InventoryData inventory;
        // public EquipmentData equipment;
        // public QuestProgressData questProgress;
        // public string currentLocation;
        // public string guildRank = "Unranked";
    }
}