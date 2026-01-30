// ════════════════════════════════════════════════════════════════════════
// Assets/Scripts/Character/Manager/CharacterManager.cs
// PHASE 3: Minimal character manager for character creation
// Manages player lifecycle, stat allocation, and integration with SaveManager
// ════════════════════════════════════════════════════════════════════════

using UnityEngine;
using Ascension.Core;
using Ascension.Data;
using Ascension.Character.Core;
using Ascension.Data.SO.Character;

namespace Ascension.Character.Manager
{
    public class CharacterManager : MonoBehaviour
    {
        #region Serialized Fields
        [Header("Configuration")]
        [SerializeField] private CharacterBaseStatsSO baseStats;
        
        [Header("Debug Settings")]
        [SerializeField] private bool enableDebugLogs = true;
        #endregion

        #region Private Fields
        private PlayerData _currentPlayer;
        private bool _isInitialized = false;
        #endregion

        #region Properties
        public PlayerData CurrentPlayer => _currentPlayer;
        public CharacterBaseStatsSO BaseStats => baseStats;
        public bool HasActivePlayer => _isInitialized && _currentPlayer != null;
        #endregion

        #region Initialization
        /// <summary>
        /// Called by GameBootstrap during initialization
        /// </summary>
        public void Init()
        {
            if (baseStats == null)
            {
                Debug.LogError("[CharacterManager] CharacterBaseStatsSO not assigned!");
                return;
            }

            _isInitialized = true;
            Log($"Initialized with base stats: {baseStats.name}");
        }
        #endregion

        #region Player Lifecycle
        
        /// <summary>
        /// Create new player (called from Character Creation scene)
        /// </summary>
        public void CreateNewPlayer(string playerName)
        {
            if (string.IsNullOrWhiteSpace(playerName))
            {
                Debug.LogError("[CharacterManager] Cannot create player with empty name!");
                return;
            }

            _currentPlayer = new PlayerData();
            _currentPlayer.Initialize(playerName, baseStats);
            
            Log($"Created new player: {playerName}");
            
            // Trigger events
            GameEvents.TriggerNewGameStarted();
            GameEvents.TriggerPlayerNameChanged(playerName);
        }

        /// <summary>
        /// Load existing player (called from SaveManager)
        /// </summary>
        public void LoadPlayer(PlayerData loadedData)
        {
            if (loadedData == null)
            {
                Debug.LogError("[CharacterManager] Cannot load null player data!");
                return;
            }

            _currentPlayer = loadedData;
            _currentPlayer.RecalculateStats(baseStats, fullHeal: false);
            
            Log($"Loaded player: {_currentPlayer.playerName}");
            
            // Trigger events
            GameEvents.TriggerGameLoaded();
        }

        /// <summary>
        /// Unload current player (return to main menu)
        /// </summary>
        public void UnloadPlayer()
        {
            _currentPlayer = null;
            Log("Player unloaded");
        }
        
        #endregion

        #region Attribute Allocation (Character Creation)
        
        /// <summary>
        /// Apply attribute point allocation
        /// Used during character creation
        /// </summary>
        /// <param name="newAttributes">The new attribute distribution</param>
        /// <param name="pointsSpent">Number of points being allocated</param>
        /// <returns>True if successful</returns>
        public bool ApplyAttributePoints(CharacterAttributes newAttributes, int pointsSpent)
        {
            if (!HasActivePlayer)
            {
                Debug.LogError("[CharacterManager] No active player!");
                return false;
            }

            // Validation
            if (_currentPlayer.AttributePoints < pointsSpent)
            {
                LogWarning($"Not enough points! Need {pointsSpent}, have {_currentPlayer.AttributePoints}");
                return false;
            }

            if (pointsSpent <= 0)
            {
                LogWarning("No points to allocate!");
                return false;
            }

            // Apply changes
            _currentPlayer.attributes.CopyFrom(newAttributes);
            _currentPlayer.levelSystem.unallocatedPoints -= pointsSpent;
            
            // Recalculate stats
            RecalculateStats();
            
            Log($"Applied {pointsSpent} attribute points");
            return true;
        }

        /// <summary>
        /// Get a preview of stats with temporary attribute allocation
        /// Used by Character Creation UI to show "what if" scenarios
        /// </summary>
        public CharacterDerivedStats GetStatsPreview(CharacterAttributes previewAttributes)
        {
            if (baseStats == null)
            {
                Debug.LogError("[CharacterManager] BaseStats not assigned!");
                return null;
            }

            var previewStats = new CharacterDerivedStats();
            previewStats.Recalculate(
                baseStats,
                1, // Preview at level 1
                previewAttributes
            );
            
            return previewStats;
        }

        /// <summary>
        /// Recalculate all derived stats
        /// </summary>
        public void RecalculateStats()
        {
            if (!HasActivePlayer) return;
            
            _currentPlayer.RecalculateStats(baseStats, fullHeal: false);
        }
        
        #endregion

        #region Experience & Leveling (Phase 4)
        
        /// <summary>
        /// Add experience points
        /// PHASE 4: Implement when combat/quests are added
        /// </summary>
        public void AddExperience(int amount)
        {
            if (!HasActivePlayer) return;

            bool leveledUp = _currentPlayer.AddExperience(amount, baseStats);

            if (leveledUp)
            {
                Log($"Level up! Now level {_currentPlayer.Level}");
                GameEvents.TriggerLevelUp(_currentPlayer.Level);
                GameEvents.TriggerHealthChanged(_currentPlayer.CurrentHP, _currentPlayer.MaxHP);
            }

            GameEvents.TriggerExperienceGained(amount, _currentPlayer.CurrentExp);
        }
        
        #endregion

        #region Save/Load Integration
        
        /// <summary>
        /// Get player data for saving
        /// Called by SaveManager
        /// </summary>
        public PlayerData GetPlayerDataForSave()
        {
            return _currentPlayer;
        }
        
        #endregion

        #region Logging
        private void Log(string message)
        {
            if (enableDebugLogs)
                Debug.Log($"[CharacterManager] {message}");
        }

        private void LogWarning(string message)
        {
            Debug.LogWarning($"[CharacterManager] ⚠️ {message}");
        }
        #endregion

        #region Debug Tools
#if UNITY_EDITOR
        [ContextMenu("Debug: Print Player Stats")]
        private void DebugPrintStats()
        {
            if (!HasActivePlayer)
            {
                Debug.Log("[CharacterManager] No active player");
                return;
            }

            Debug.Log("=== PLAYER STATS ===");
            Debug.Log($"Name: {_currentPlayer.playerName}");
            Debug.Log($"Level: {_currentPlayer.Level}");
            Debug.Log($"Unallocated Points: {_currentPlayer.AttributePoints}");
            Debug.Log($"HP: {_currentPlayer.CurrentHP:F0}/{_currentPlayer.MaxHP:F0}");
            Debug.Log($"\n--- Attributes ---");
            Debug.Log($"STR: {_currentPlayer.attributes.STR}");
            Debug.Log($"INT: {_currentPlayer.attributes.INT}");
            Debug.Log($"AGI: {_currentPlayer.attributes.AGI}");
            Debug.Log($"END: {_currentPlayer.attributes.END}");
            Debug.Log($"WIS: {_currentPlayer.attributes.WIS}");
            Debug.Log($"\n--- Derived Stats ---");
            Debug.Log($"AD: {_currentPlayer.AD:F1}");
            Debug.Log($"AP: {_currentPlayer.AP:F1}");
            Debug.Log($"Defense: {_currentPlayer.Defense:F1}");
            Debug.Log($"Attack Speed: {_currentPlayer.AttackSpeed:F1}");
            Debug.Log($"Crit Rate: {_currentPlayer.CritRate:F1}%");
            Debug.Log($"Crit Damage: {_currentPlayer.CritDamage:F1}%");
            Debug.Log($"Evasion: {_currentPlayer.Evasion:F1}%");
            Debug.Log($"Tenacity: {_currentPlayer.Tenacity:F1}%");
        }

        [ContextMenu("Debug: Create Test Player")]
        private void DebugCreatePlayer()
        {
            CreateNewPlayer("TestPlayer");
            Debug.Log("[CharacterManager] Test player created");
        }

        [ContextMenu("Debug: Grant 10 Attribute Points")]
        private void DebugGrantPoints()
        {
            if (HasActivePlayer)
            {
                _currentPlayer.levelSystem.unallocatedPoints += 10;
                Debug.Log($"[CharacterManager] Granted 10 points. Total: {_currentPlayer.AttributePoints}");
            }
        }
#endif
        #endregion
        
        // ══════════════════════════════════════════════════════════════
        // TODO PHASE 4: ADD THESE METHODS
        // ══════════════════════════════════════════════════════════════
        
        // public void EquipWeapon(WeaponSO weapon)
        // public void UnequipWeapon()
        // public void UpdateStatsFromEquipment()
        // public void Heal(float amount)
        // public void TakeDamage(float amount)
        // public void FullHeal()
    }
}