// ════════════════════════════════════════════════════════════════════════
// Assets/Scripts/Core/GameBootstrap.cs
// PHASE 3: Added CharacterManager
// ════════════════════════════════════════════════════════════════════════

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ascension.Core
{
    public class GameBootstrap : MonoBehaviour
    {
        #region Singleton
        public static GameBootstrap Instance { get; private set; }
        #endregion

        #region Settings
        [Header("Debug Settings")]
        [SerializeField] private bool showDebugLogs = true;
        
        [Header("Loading Settings")]
        [SerializeField] private float minimumLoadTime = 1f;
        
        [Header("Scene Names")]
        [SerializeField] private string mainMenuScene = "02_MainMenu";
        #endregion

        #region Manager References
        public static SaveManager Save { get; private set; }
        public static SceneFlowManager SceneFlow { get; private set; }
        public static Character.Manager.CharacterManager Character { get; private set; } // ✅ PHASE 3: NEW
        
        // TODO PHASE 4: Add other managers
        // public static InventoryManager Inventory { get; private set; }
        // public static EquipmentManager Equipment { get; private set; }
        #endregion

        #region State
        private bool _isInitialized = false;
        public bool IsInitialized => _isInitialized;
        #endregion

        #region Unity Lifecycle
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            // Clear any stale events from previous sessions
            GameEvents.ClearAllEvents();
            
            Log("GameBootstrap created - will persist across scenes");
        }

        private IEnumerator Start()
        {
            float startTime = Time.time;
            Log("=== BOOTSTRAP INITIALIZATION START ===");

            try
            {
                DiscoverManagers();
                InitializeManagers();
                
                _isInitialized = true;
                Log("✓ All systems initialized");
            }
            catch (Exception e)
            {
                LogError($"FATAL: Bootstrap initialization failed!\n{e}");
                QuitApplication();
                yield break;
            }

            yield return EnsureMinimumLoadTime(startTime);

            string nextScene = DetermineNextScene();
            Log($"Loading next scene: {nextScene}");
            
            yield return LoadSceneAdditively(nextScene);

            Log("=== BOOTSTRAP INITIALIZATION COMPLETE ===");
        }
        #endregion

        #region Manager Discovery & Initialization
        
        private void DiscoverManagers()
        {
            Log("Discovering managers...");

            Save = GetComponentInChildren<SaveManager>();
            SceneFlow = GetComponentInChildren<SceneFlowManager>();
            Character = GetComponentInChildren<Character.Manager.CharacterManager>(); // ✅ PHASE 3: NEW
            
            if (Save == null)
                throw new InvalidOperationException("SaveManager not found!");
            
            if (SceneFlow == null)
                throw new InvalidOperationException("SceneFlowManager not found!");
            
            if (Character == null) // ✅ PHASE 3: NEW
                throw new InvalidOperationException("CharacterManager not found!");

            Log("✓ Managers discovered");
        }

        private void InitializeManagers()
        {
            Log("Initializing managers...");

            Save.Init();
            Log("  ✓ SaveManager");

            SceneFlow.Init();
            Log("  ✓ SceneFlowManager");

            Character.Init(); // ✅ PHASE 3: NEW
            Log("  ✓ CharacterManager");

            Log("✓ All managers initialized");
        }
        
        #endregion

        #region Scene Flow Logic
        
        private string DetermineNextScene()
        {
            Log("Loading MainMenu");
            return mainMenuScene;
        }
        
        #endregion

        #region Scene Loading
        private IEnumerator LoadSceneAdditively(string sceneName)
        {
            Log($"Loading scene: {sceneName} (Additive)");
            
            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            
            if (operation == null)
            {
                LogError($"Failed to load scene: {sceneName}");
                yield break;
            }

            yield return operation;

            Scene loadedScene = SceneManager.GetSceneByName(sceneName);
            if (loadedScene.IsValid() && loadedScene.isLoaded)
            {
                SceneManager.SetActiveScene(loadedScene);
                SceneFlow.SetCurrentMainScene(sceneName);
                
                // Trigger scene loaded event
                GameEvents.TriggerSceneLoaded(sceneName);
                
                Log($"✓ Scene loaded and set as active: {sceneName}");
            }
            else
            {
                LogError($"Scene loaded but invalid: {sceneName}");
            }
        }

        private IEnumerator EnsureMinimumLoadTime(float startTime)
        {
            float elapsed = Time.time - startTime;
            
            if (elapsed < minimumLoadTime)
            {
                float remaining = minimumLoadTime - elapsed;
                Log($"Enforcing minimum load time: {remaining:F2}s remaining");
                yield return new WaitForSeconds(remaining);
            }
        }
        #endregion

        #region Utilities
        private void QuitApplication()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }

        private void Log(string message)
        {
            if (showDebugLogs)
                Debug.Log($"[Bootstrap] {message}");
        }

        private void LogError(string message)
        {
            Debug.LogError($"[Bootstrap] ❌ {message}");
        }
        #endregion

        #region Editor Tools
        #if UNITY_EDITOR
        [ContextMenu("Validate Bootstrap")]
        private void ValidateBootstrap()
        {
            Debug.Log("=== BOOTSTRAP VALIDATION ===");
            
            Save = GetComponentInChildren<SaveManager>();
            SceneFlow = GetComponentInChildren<SceneFlowManager>();
            Character = GetComponentInChildren<Character.Manager.CharacterManager>();
            
            if (Save == null)
                Debug.LogError("❌ SaveManager not found!", this);
            else
                Debug.Log("✓ SaveManager found");
            
            if (SceneFlow == null)
                Debug.LogError("❌ SceneFlowManager not found!", this);
            else
                Debug.Log("✓ SceneFlowManager found");
            
            if (Character == null)
                Debug.LogError("❌ CharacterManager not found!", this);
            else
                Debug.Log("✓ CharacterManager found");
            
            Debug.Log($"Initialized: {_isInitialized}");
            Debug.Log("===========================");
        }
        
        [ContextMenu("Log GameEvents Subscribers")]
        private void LogEventSubscribers()
        {
            GameEvents.LogSubscriberCounts();
        }
        #endif
        #endregion
    }
}