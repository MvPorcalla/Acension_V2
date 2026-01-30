// ════════════════════════════════════════════════════════════════════════
// Assets/Scripts/Character/Core/CharacterLevelSystem.cs
// PHASE 3: Simplified leveling system (no transcendence)
// Manages player level, EXP, and attribute points
// ════════════════════════════════════════════════════════════════════════

using System;
using UnityEngine;
using Ascension.Data.SO.Character;

namespace Ascension.Character.Core
{
    [Serializable]
    public class CharacterLevelSystem
    {
        // ══════════════════════════════════════════════════════════════
        // SERIALIZED FIELDS (Saved to JSON)
        // ══════════════════════════════════════════════════════════════
        
        public int level = 1;
        public int currentEXP = 0;
        public int expToNextLevel = 100;
        public int unallocatedPoints = 0;

        // ══════════════════════════════════════════════════════════════
        // INITIALIZATION
        // ══════════════════════════════════════════════════════════════
        
        public void Initialize(CharacterBaseStatsSO baseStats)
        {
            level = 1;
            currentEXP = 0;
            expToNextLevel = CalculateEXPForLevel(2, baseStats);
            unallocatedPoints = baseStats.bonusPointsToAllocate; // Starting points for character creation
        }

        // ══════════════════════════════════════════════════════════════
        // PUBLIC API
        // ══════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Get EXP required to reach next level
        /// </summary>
        public int GetExpToNextLevel()
        {
            return expToNextLevel;
        }

        /// <summary>
        /// Add EXP with level cap protection
        /// Returns number of levels gained
        /// </summary>
        public int AddExperience(int amount, CharacterBaseStatsSO baseStats)
        {
            // Check if at max level
            if (level >= baseStats.maxLevel)
            {
                currentEXP = 0;
                Debug.Log($"[LevelSystem] Max level reached ({baseStats.maxLevel}). No more EXP gain.");
                return 0;
            }

            currentEXP += amount;
            int levelsGained = 0;

            // Safety: Max 100 levels per EXP gain to prevent infinite loops
            const int MAX_LEVELS_PER_GAIN = 100;

            while (currentEXP >= expToNextLevel && level < baseStats.maxLevel && levelsGained < MAX_LEVELS_PER_GAIN)
            {
                currentEXP -= expToNextLevel;
                LevelUp(baseStats);
                levelsGained++;
            }

            // Clamp EXP if max level reached
            if (level >= baseStats.maxLevel)
            {
                currentEXP = 0;
                Debug.Log($"[LevelSystem] Reached max level {baseStats.maxLevel}!");
            }

            if (levelsGained >= MAX_LEVELS_PER_GAIN)
            {
                currentEXP = Mathf.Min(currentEXP, expToNextLevel - 1);
                Debug.LogWarning($"[LevelSystem] EXP overflow detected! Gained {levelsGained} levels. Clamping EXP.");
            }

            return levelsGained;
        }

        /// <summary>
        /// Check if player is at max level
        /// </summary>
        public bool IsAtMaxLevel(CharacterBaseStatsSO baseStats)
        {
            return level >= baseStats.maxLevel;
        }

        // ══════════════════════════════════════════════════════════════
        // PRIVATE METHODS
        // ══════════════════════════════════════════════════════════════
        
        private void LevelUp(CharacterBaseStatsSO baseStats)
        {
            level++;
            unallocatedPoints += baseStats.pointsPerLevel;
            expToNextLevel = CalculateEXPForLevel(level + 1, baseStats);
            
            Debug.Log($"[LevelSystem] Level up! Now level {level} (+{baseStats.pointsPerLevel} points)");
        }

        private int CalculateEXPForLevel(int targetLevel, CharacterBaseStatsSO baseStats)
        {
            if (targetLevel <= 1) return 0;

            if (targetLevel > baseStats.maxLevel)
            {
                return int.MaxValue;
            }

            // Formula: baseEXP + (level * linearGrowth) + (level ^ exponent)
            return (int)(baseStats.baseEXPRequirement +
                         (targetLevel * baseStats.expLinearGrowth) +
                         Mathf.Pow(targetLevel, baseStats.expExponentGrowth));
        }
        
        // ══════════════════════════════════════════════════════════════
        // TODO PHASE 5+: TRANSCENDENCE SYSTEM
        // ══════════════════════════════════════════════════════════════
        
        // When you add transcendence later, add these fields:
        // public int transcendenceLevel = 0;
        // public bool isTranscended = false;
        
        // And modify LevelUp() to check for transcendence after maxLevel
    }
}