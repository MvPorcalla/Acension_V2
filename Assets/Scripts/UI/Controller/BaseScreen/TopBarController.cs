// ════════════════════════════════════════════════════════════════════════
// Assets/Scripts/UI/Controllers/TopBarController.cs
// Displays player name, level, and health bar in the top bar
// Attach to: TopBar GameObject
// ════════════════════════════════════════════════════════════════════════

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Ascension.Core;

namespace Ascension.UI.Controllers
{
    /// <summary>
    /// Controls the top bar UI display
    /// Updates player name, level, and health bar
    /// </summary>
    public class TopBarController : MonoBehaviour
    {
        #region Serialized Fields
        
        [Header("Player Info")]
        [SerializeField] private TextMeshProUGUI playerNameText;
        [SerializeField] private TextMeshProUGUI playerLevelText;
        
        [Header("Health Bar")]
        [SerializeField] private Image healthFillImage;
        [SerializeField] private TextMeshProUGUI hpText;
        
        [Header("Settings")]
        [SerializeField] private bool enableDebugLogs = true;
        
        #endregion

        #region State
        private bool _isInitialized = false;
        #endregion

        #region Unity Lifecycle
        
        private void Awake()
        {
            if (!ValidateReferences())
            {
                enabled = false;
                return;
            }
            
            _isInitialized = true;
        }

        private void Start()
        {
            if (!_isInitialized) return;
            
            // Ensure Bootstrap is ready
            if (GameBootstrap.Instance == null || !GameBootstrap.Instance.IsInitialized)
            {
                LogError("GameBootstrap not initialized!");
                return;
            }

            // Ensure CharacterManager has a player loaded
            if (!GameBootstrap.Character.HasActivePlayer)
            {
                LogError("No active player! Cannot display top bar.");
                return;
            }

            UpdateTopBar();
        }
        
        #endregion

        #region Initialization
        
        private bool ValidateReferences()
        {
            bool isValid = true;

            if (playerNameText == null)
            {
                LogError("PlayerNameText not assigned!");
                isValid = false;
            }

            if (playerLevelText == null)
            {
                LogError("PlayerLevelText not assigned!");
                isValid = false;
            }

            if (healthFillImage == null)
            {
                LogError("HealthFillImage not assigned!");
                isValid = false;
            }

            if (hpText == null)
            {
                LogError("HPText not assigned!");
                isValid = false;
            }

            return isValid;
        }
        
        #endregion

        #region Update UI
        
        /// <summary>
        /// Update all top bar elements with current player data
        /// </summary>
        public void UpdateTopBar()
        {
            if (!GameBootstrap.Character.HasActivePlayer)
            {
                LogWarning("No active player to display");
                return;
            }

            var player = GameBootstrap.Character.CurrentPlayer;

            if (player == null)
            {
                LogError("CurrentPlayer is null!");
                return;
            }

            // Update name
            UpdatePlayerName(player.playerName);
            
            // Update level
            UpdatePlayerLevel(player.Level);
            
            // Update health bar
            UpdateHealthBar(player.CurrentHP, player.MaxHP);
            
            Log("Top bar updated successfully");
        }

        /// <summary>
        /// Update player name display
        /// </summary>
        private void UpdatePlayerName(string name)
        {
            if (playerNameText != null)
            {
                playerNameText.text = name;
            }
        }

        /// <summary>
        /// Update player level display
        /// </summary>
        private void UpdatePlayerLevel(int level)
        {
            if (playerLevelText != null)
            {
                playerLevelText.text = $"Lv.{level}";
            }
        }

        /// <summary>
        /// Update health bar fill and text
        /// </summary>
        private void UpdateHealthBar(float currentHP, float maxHP)
        {
            if (maxHP <= 0)
            {
                LogWarning("MaxHP is 0 or negative!");
                maxHP = 1; // Prevent division by zero
            }

            // Update fill amount (0.0 to 1.0)
            float fillAmount = Mathf.Clamp01(currentHP / maxHP);
            
            if (healthFillImage != null)
            {
                healthFillImage.fillAmount = fillAmount;
            }

            // Update HP text
            if (hpText != null)
            {
                hpText.text = $"{currentHP:F0} / {maxHP:F0}";
            }
        }
        
        #endregion

        #region Public API (Optional - for real-time updates later)
        
        /// <summary>
        /// Manually refresh the top bar
        /// Useful if you need to force an update
        /// </summary>
        public void RefreshTopBar()
        {
            UpdateTopBar();
        }
        
        #endregion

        #region Logging
        
        private void Log(string message)
        {
            if (enableDebugLogs)
                Debug.Log($"[TopBar] {message}");
        }

        private void LogWarning(string message)
        {
            Debug.LogWarning($"[TopBar] ⚠️ {message}");
        }

        private void LogError(string message)
        {
            Debug.LogError($"[TopBar] ❌ {message}");
        }
        
        #endregion

        #region Editor Tools
        
#if UNITY_EDITOR
        [ContextMenu("Force Update Top Bar")]
        private void EditorForceUpdate()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning("[TopBar] Can only update during Play mode");
                return;
            }
            
            UpdateTopBar();
        }

        [ContextMenu("Test - Set HP to 50%")]
        private void EditorTestHalfHP()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning("[TopBar] Can only test during Play mode");
                return;
            }

            if (GameBootstrap.Character.HasActivePlayer)
            {
                var player = GameBootstrap.Character.CurrentPlayer;
                float halfHP = player.MaxHP * 0.5f;
                UpdateHealthBar(halfHP, player.MaxHP);
            }
        }

        [ContextMenu("Test - Set HP to 25%")]
        private void EditorTestLowHP()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning("[TopBar] Can only test during Play mode");
                return;
            }

            if (GameBootstrap.Character.HasActivePlayer)
            {
                var player = GameBootstrap.Character.CurrentPlayer;
                float lowHP = player.MaxHP * 0.25f;
                UpdateHealthBar(lowHP, player.MaxHP);
            }
        }
#endif
        
        #endregion
    }
}