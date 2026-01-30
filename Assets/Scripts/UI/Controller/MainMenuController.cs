// ════════════════════════════════════════════════════════════════════════
// Assets/Scripts/UI/Controllers/MainMenuController.cs
// PHASE 3: Main Menu scene controller + Confirmation Dialog
// Attach to: 02_MainMenu → Canvas
// ════════════════════════════════════════════════════════════════════════

using UnityEngine;
using UnityEngine.UI;
using Ascension.Core;

namespace Ascension.UI.Controllers
{
    /// <summary>
    /// Controls the Main Menu scene UI and navigation
    /// Determines which buttons to show based on save file existence
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        #region Serialized Fields
        [Header("UI References")]
        [SerializeField] private Button startGameButton;
        [SerializeField] private Button newGameButton;
        
        [Header("Confirmation Dialog")]
        [SerializeField] private GameObject confirmationDialog;
        [SerializeField] private Button yesButton;
        [SerializeField] private Button noButton;
        
        [Header("Debug Settings")]
        [SerializeField] private bool enableDebugLogs = true;
        #endregion

        #region State
        private bool _isInitialized = false;
        #endregion

        #region Unity Lifecycle
        private void Awake()
        {
            if (_isInitialized) return;
            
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
            
            Initialize();
        }

        private void OnDestroy()
        {
            UnregisterListeners();
        }
        #endregion

        #region Initialization
        
        private void Initialize()
        {
            // Sanity check (should never fail if Bootstrap is working correctly)
            if (GameBootstrap.Instance == null || !GameBootstrap.Instance.IsInitialized)
            {
                LogError("GameBootstrap not initialized! This should never happen.");
                LogError("Check that Bootstrap scene loads before MainMenu.");
                return;
            }

            // Hide confirmation dialog by default
            HideConfirmationDialog();

            ConfigureButtons();
            RegisterListeners();
            
            Log("MainMenu initialized and ready");
        }

        private bool ValidateReferences()
        {
            bool isValid = true;

            if (startGameButton == null)
            {
                LogError("StartGame button not assigned!");
                isValid = false;
            }

            if (newGameButton == null)
            {
                LogError("NewGame button not assigned!");
                isValid = false;
            }

            if (confirmationDialog == null)
            {
                LogError("ConfirmationDialog not assigned!");
                isValid = false;
            }

            if (yesButton == null)
            {
                LogError("YesButton not assigned!");
                isValid = false;
            }

            if (noButton == null)
            {
                LogError("NoButton not assigned!");
                isValid = false;
            }

            return isValid;
        }
        #endregion

        #region Button Configuration
        private void ConfigureButtons()
        {
            bool hasSaveFile = GameBootstrap.Save.SaveExists();

            if (hasSaveFile)
            {
                // Save exists → Show both buttons
                startGameButton.gameObject.SetActive(true);
                newGameButton.gameObject.SetActive(true);
                
                Log("Save file detected → Showing both 'Start Game' and 'New Game' buttons");
            }
            else
            {
                // No save → Only show "Start Game"
                startGameButton.gameObject.SetActive(true);
                newGameButton.gameObject.SetActive(false);
                
                Log("No save file → Showing only 'Start Game' button");
            }
        }

        private void RegisterListeners()
        {
            startGameButton.onClick.AddListener(OnStartGameClicked);
            newGameButton.onClick.AddListener(OnNewGameClicked);
            yesButton.onClick.AddListener(OnConfirmYes);
            noButton.onClick.AddListener(OnConfirmNo);
        }

        private void UnregisterListeners()
        {
            if (startGameButton != null)
                startGameButton.onClick.RemoveListener(OnStartGameClicked);
            
            if (newGameButton != null)
                newGameButton.onClick.RemoveListener(OnNewGameClicked);
            
            if (yesButton != null)
                yesButton.onClick.RemoveListener(OnConfirmYes);
            
            if (noButton != null)
                noButton.onClick.RemoveListener(OnConfirmNo);
        }
        #endregion

        #region Button Callbacks
        
        private void OnStartGameClicked()
        {
            bool hasSaveFile = GameBootstrap.Save.SaveExists();

            if (hasSaveFile)
            {
                Log("Continuing existing game → Loading save file");
                
                var loadedPlayer = GameBootstrap.Save.LoadGame();
                
                if (loadedPlayer == null)
                {
                    LogError("Failed to load save file!");
                    return;
                }
                
                GameBootstrap.Character.LoadPlayer(loadedPlayer);
                
                Log($"Save loaded: {loadedPlayer.playerName} (Level {loadedPlayer.Level})");
                Log("→ Loading BaseScreen");
                
                GameBootstrap.SceneFlow.GoToBaseScreen();
            }
            else
            {
                Log("No save file → Starting Character Creation");
                GameBootstrap.SceneFlow.GoToCharacterCreation();
            }
        }

        private void OnNewGameClicked()
        {
            Log("New Game clicked → Showing confirmation dialog");
            ShowConfirmationDialog();
        }

        private void OnConfirmYes()
        {
            Log("Confirmed: Deleting save and starting new game");
            
            GameBootstrap.Character.UnloadPlayer();
            
            // Delete save file
            GameBootstrap.Save.DeleteSave();
            
            // Hide dialog
            HideConfirmationDialog();
            
            // Go to character creation
            GameBootstrap.SceneFlow.GoToCharacterCreation();
        }

        private void OnConfirmNo()
        {
            Log("Cancelled: Closing confirmation dialog");
            HideConfirmationDialog();
        }
        
        #endregion

        #region Confirmation Dialog
        
        private void ShowConfirmationDialog()
        {
            if (confirmationDialog != null)
            {
                confirmationDialog.SetActive(true);
                Log("Confirmation dialog shown");
            }
        }

        private void HideConfirmationDialog()
        {
            if (confirmationDialog != null)
            {
                confirmationDialog.SetActive(false);
                Log("Confirmation dialog hidden");
            }
        }
        
        #endregion

        #region Logging
        private void Log(string message)
        {
            if (enableDebugLogs)
                Debug.Log($"[MainMenu] {message}");
        }

        private void LogError(string message)
        {
            Debug.LogError($"[MainMenu] ❌ {message}");
        }
        #endregion

        #region Editor Tools
#if UNITY_EDITOR
        [ContextMenu("Simulate - Has Save")]
        private void SimulateHasSave()
        {
            if (!_isInitialized)
            {
                Debug.LogWarning("[MainMenu] Not initialized yet - run the scene first");
                return;
            }
            ConfigureButtons();
            Debug.Log("[MainMenu] Simulated: Save exists");
        }

        [ContextMenu("Simulate - No Save")]
        private void SimulateNoSave()
        {
            if (!_isInitialized)
            {
                Debug.LogWarning("[MainMenu] Not initialized yet - run the scene first");
                return;
            }
            startGameButton.gameObject.SetActive(true);
            newGameButton.gameObject.SetActive(false);
            Debug.Log("[MainMenu] Simulated: No save");
        }

        [ContextMenu("Test - Show Confirmation Dialog")]
        private void TestShowDialog()
        {
            ShowConfirmationDialog();
        }

        [ContextMenu("Test - Hide Confirmation Dialog")]
        private void TestHideDialog()
        {
            HideConfirmationDialog();
        }
#endif
        #endregion
    }
}