// ════════════════════════════════════════════════════════════════════════
// Assets/Scripts/Core/SceneFlowManager.cs
// PHASE 3: Scene transition orchestration
// ════════════════════════════════════════════════════════════════════════

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Ascension.Data.Config;

namespace Ascension.Core
{
    /// <summary>
    /// Manages scene transitions and validation
    /// Access via: GameBootstrap.SceneFlow
    /// </summary>
    public class SceneFlowManager : MonoBehaviour
    {
        #region Scene Name Constants (Your Flow)
        public const string SCENE_DISCLAIMER = "00_Disclaimer";
        public const string SCENE_BOOTSTRAP = "01_Bootstrap";
        public const string SCENE_MAIN_MENU = "02_MainMenu";
        public const string SCENE_CHARACTER_CREATION = "03_CharacterCreation";
        public const string SCENE_CUTSCENE = "04_Cutscene";
        public const string SCENE_BASE_SCREEN = "05_BaseScreen";
        
        // UI Scenes (examples - add your actual UI scenes)
        public const string SCENE_UI_PROFILE = "UI_Profile";
        public const string SCENE_UI_INVENTORY = "UI_Inventory";
        public const string SCENE_UI_WORLD_MAP = "UI_WorldMap";
        #endregion

        #region Serialized Fields
        [Header("Configuration")]
        [SerializeField] private SceneManifest sceneManifest;
        
        [Header("Debug Settings")]
        [SerializeField] private bool enableDebugLogs = true;
        #endregion

        #region State Management
        private string _currentMainScene = null;
        private string _currentUIScene = null;
        private bool _isTransitioning = false;
        private Coroutine _transitionCoroutine = null;
        #endregion

        #region Properties
        public string CurrentMainScene => _currentMainScene;
        public string CurrentUIScene => _currentUIScene;
        public bool IsTransitioning => _isTransitioning;
        public bool HasUISceneOpen => !string.IsNullOrEmpty(_currentUIScene);
        #endregion

        #region Initialization
        /// <summary>
        /// Called by GameBootstrap during initialization
        /// </summary>
        public void Init()
        {
            if (!ValidateConfiguration())
            {
                throw new System.InvalidOperationException("SceneFlowManager: Invalid configuration!");
            }

            Log("SceneFlowManager initialized");
        }

        private bool ValidateConfiguration()
        {
            if (sceneManifest == null)
            {
                Debug.LogError("[SceneFlow] SceneManifest not assigned!", this);
                return false;
            }

            Log($"Scene manifest loaded: {sceneManifest.name}");
            return true;
        }
        #endregion

        #region Public API - State Tracking
        /// <summary>
        /// Set current main scene (called by GameBootstrap after loading)
        /// </summary>
        public void SetCurrentMainScene(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                LogWarning("Attempted to set null/empty main scene name");
                return;
            }

            _currentMainScene = sceneName;
            Log($"Current main scene set: {sceneName}");
        }

        /// <summary>
        /// Set current UI scene
        /// </summary>
        public void SetCurrentUIScene(string sceneName)
        {
            _currentUIScene = string.IsNullOrEmpty(sceneName) ? null : sceneName;
            Log(_currentUIScene != null
                ? $"Current UI scene set: {sceneName}"
                : "UI scene cleared");
        }
        #endregion

        #region Public API - Main Scene Transitions
        
        /// <summary>
        /// Load a main content scene (validates scene type)
        /// </summary>
        public void LoadMainScene(string sceneName)
        {
            // Validation 1: Not already transitioning
            if (_isTransitioning)
            {
                LogWarning($"Cannot load {sceneName} - already transitioning");
                return;
            }

            // Validation 2: Scene exists in manifest
            if (!sceneManifest.HasScene(sceneName))
            {
                Debug.LogError($"[SceneFlow] Scene '{sceneName}' not found in SceneManifest!");
                return;
            }

            // Validation 3: Not a persistent scene
            if (sceneManifest.IsPersistentScene(sceneName))
            {
                Debug.LogError($"[SceneFlow] Cannot load persistent scene '{sceneName}' as main scene!");
                return;
            }

            // Validation 4: Not a UI scene
            if (sceneManifest.IsUIScene(sceneName))
            {
                Debug.LogError($"[SceneFlow] '{sceneName}' is a UI scene - use OpenUIScene() instead!");
                return;
            }

            // ✅ All validations passed
            if (_transitionCoroutine != null) StopCoroutine(_transitionCoroutine);
            _transitionCoroutine = StartCoroutine(LoadMainSceneCoroutine(sceneName));
        }

        // ════════════════════════════════════════════════════════════════
        // Convenience Methods for Your Flow
        // ════════════════════════════════════════════════════════════════
        
        public void GoToMainMenu() => LoadMainScene(SCENE_MAIN_MENU);
        public void GoToCharacterCreation() => LoadMainScene(SCENE_CHARACTER_CREATION);
        public void GoToCutscene() => LoadMainScene(SCENE_CUTSCENE);
        public void GoToBaseScreen() => LoadMainScene(SCENE_BASE_SCREEN);
        
        #endregion

        #region Public API - UI Scene Loading
        
        /// <summary>
        /// Open a UI overlay scene (validates scene type)
        /// </summary>
        public void OpenUIScene(string sceneName)
        {
            if (_isTransitioning)
            {
                LogWarning($"Cannot open {sceneName} - already transitioning");
                return;
            }

            if (!sceneManifest.HasScene(sceneName))
            {
                Debug.LogError($"[SceneFlow] Scene '{sceneName}' not found in SceneManifest!");
                return;
            }

            if (!sceneManifest.IsUIScene(sceneName))
            {
                Debug.LogError($"[SceneFlow] '{sceneName}' is not a UI scene!");
                return;
            }

            if (_transitionCoroutine != null) StopCoroutine(_transitionCoroutine);
            _transitionCoroutine = StartCoroutine(OpenUISceneCoroutine(sceneName));
        }

        /// <summary>
        /// Close the currently open UI scene
        /// </summary>
        public void CloseCurrentUIScene()
        {
            if (string.IsNullOrEmpty(_currentUIScene))
            {
                LogWarning("No UI scene to close");
                return;
            }

            if (_isTransitioning)
            {
                LogWarning("Cannot close UI scene - already transitioning");
                return;
            }

            if (_transitionCoroutine != null) StopCoroutine(_transitionCoroutine);
            _transitionCoroutine = StartCoroutine(CloseCurrentUISceneCoroutine());
        }

        /// <summary>
        /// Toggle UI scene (open if closed, close if open)
        /// </summary>
        public void ToggleUIScene(string sceneName)
        {
            if (_currentUIScene == sceneName)
                CloseCurrentUIScene();
            else
                OpenUIScene(sceneName);
        }
        
        // ════════════════════════════════════════════════════════════════
        // Convenience Methods for UI Scenes
        // ════════════════════════════════════════════════════════════════
        
        public void OpenProfile() => OpenUIScene(SCENE_UI_PROFILE);
        public void OpenInventory() => OpenUIScene(SCENE_UI_INVENTORY);
        public void OpenWorldMap() => OpenUIScene(SCENE_UI_WORLD_MAP);
        
        #endregion

        #region Coroutines - Main Scene Loading
        
        private IEnumerator LoadMainSceneCoroutine(string sceneName)
        {
            _isTransitioning = true;
            Log($"Loading main scene: {sceneName} (Single mode - replaces current)");

            // Load scene in Single mode (replaces current content scene)
            AsyncOperation loadOp = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);

            if (loadOp == null)
            {
                Debug.LogError($"[SceneFlow] Failed to start loading {sceneName}");
                _isTransitioning = false;
                yield break;
            }

            yield return loadOp;

            Scene newScene = SceneManager.GetSceneByName(sceneName);
            if (newScene.IsValid() && newScene.isLoaded)
            {
                SceneManager.SetActiveScene(newScene);
                _currentMainScene = sceneName;
                Log($"✓ Main scene loaded: {sceneName}");
            }
            else
            {
                Debug.LogError($"[SceneFlow] Scene {sceneName} invalid after load");
            }

            _isTransitioning = false;
        }
        
        #endregion

        #region Coroutines - UI Scene Loading
        
        private IEnumerator OpenUISceneCoroutine(string sceneName)
        {
            _isTransitioning = true;
            
            // Close existing UI scene first
            if (!string.IsNullOrEmpty(_currentUIScene))
            {
                Log($"Closing existing UI scene: {_currentUIScene}");
                yield return CloseCurrentUISceneCoroutine();
            }

            Log($"Opening UI scene: {sceneName} (Additive)");
            
            AsyncOperation loadOp = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            
            if (loadOp == null)
            {
                Debug.LogError($"[SceneFlow] Failed to load UI scene {sceneName}");
                _isTransitioning = false;
                yield break;
            }

            yield return loadOp;

            Scene uiScene = SceneManager.GetSceneByName(sceneName);
            if (uiScene.IsValid() && uiScene.isLoaded)
            {
                _currentUIScene = sceneName;
                Log($"✓ UI scene opened: {sceneName}");
            }
            else
            {
                Debug.LogError($"[SceneFlow] UI scene {sceneName} invalid after load");
            }

            _isTransitioning = false;
        }

        private IEnumerator CloseCurrentUISceneCoroutine()
        {
            if (string.IsNullOrEmpty(_currentUIScene))
            {
                _isTransitioning = false;
                yield break;
            }

            string sceneToClose = _currentUIScene;
            Log($"Closing UI scene: {sceneToClose}");
            
            AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(sceneToClose);
            
            if (unloadOp == null)
            {
                Debug.LogError($"[SceneFlow] Failed to unload UI scene {sceneToClose}");
                _isTransitioning = false;
                yield break;
            }

            yield return unloadOp;

            _currentUIScene = null;
            _isTransitioning = false;
            
            Log($"✓ UI scene closed: {sceneToClose}");
        }
        
        #endregion

        #region Logging
        private void Log(string message)
        {
            if (enableDebugLogs)
                Debug.Log($"[SceneFlow] {message}");
        }

        private void LogWarning(string message)
        {
            Debug.LogWarning($"[SceneFlow] ⚠️ {message}");
        }
        #endregion

        #region Editor Tools
#if UNITY_EDITOR
        [ContextMenu("Print Current State")]
        private void PrintCurrentState()
        {
            Debug.Log("=== SCENE FLOW STATE ===");
            Debug.Log($"Current Main Scene: {_currentMainScene ?? "None"}");
            Debug.Log($"Current UI Scene: {_currentUIScene ?? "None"}");
            Debug.Log($"Is Transitioning: {_isTransitioning}");
            Debug.Log("=======================");
        }
#endif
        #endregion
    }
}