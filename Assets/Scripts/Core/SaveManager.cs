// ════════════════════════════════════════════════════════════════════════
// Assets/Scripts/Core/SaveManager.cs
// PHASE 3: Complete save/load implementation
// ════════════════════════════════════════════════════════════════════════

using System;
using System.IO;
using UnityEngine;
using Ascension.Data;

namespace Ascension.Core
{
    public class SaveManager : MonoBehaviour
    {
        #region Settings
        [Header("Debug Settings")]
        [SerializeField] private bool enableDebugLogs = true;
        
        [Header("Save Settings")]
        [SerializeField] private bool prettyPrintJson = true;
        #endregion

        #region File Paths
        private const string ROOT_SAVE_FOLDER = "Saves";
        private const string PLAYER_DATA_FOLDER = "CharacterData";
        private const string SAVE_FILE = "player_data.json";

        private string RootSavePath => Path.Combine(Application.persistentDataPath, ROOT_SAVE_FOLDER);
        private string CharacterDataPath => Path.Combine(RootSavePath, PLAYER_DATA_FOLDER);
        private string SaveFilePath => Path.Combine(CharacterDataPath, SAVE_FILE);
        #endregion

        #region State
        private bool _isInitialized = false;
        public bool IsInitialized => _isInitialized;
        #endregion

        #region Initialization
        /// <summary>
        /// Called by GameBootstrap during initialization
        /// </summary>
        public void Init()
        {
            Log("Initializing SaveManager...");

            try
            {
                CreateFolderStructure();
                ValidateFileSystem();
                
                _isInitialized = true;
                Log("✓ SaveManager initialized successfully");
                LogSavePath();
            }
            catch (Exception e)
            {
                LogError($"SaveManager initialization failed: {e.Message}");
                throw;
            }
        }
        #endregion

        #region File System Setup
        private void CreateFolderStructure()
        {
            Log("Creating save folder structure...");

            if (!Directory.Exists(RootSavePath))
            {
                Directory.CreateDirectory(RootSavePath);
                Log($"  ✓ Created root folder: {RootSavePath}");
            }

            if (!Directory.Exists(CharacterDataPath))
            {
                Directory.CreateDirectory(CharacterDataPath);
                Log($"  ✓ Created character folder: {CharacterDataPath}");
            }
            
            Log("✓ Folder structure ready");
        }

        private void ValidateFileSystem()
        {
            Log("Validating file system access...");

            string testFile = Path.Combine(RootSavePath, ".test");
            
            try
            {
                File.WriteAllText(testFile, "test");
                File.Delete(testFile);
                Log("✓ File system access confirmed");
            }
            catch (Exception e)
            {
                throw new InvalidOperationException($"Cannot write to save directory: {e.Message}");
            }
        }

        private void LogSavePath()
        {
            Log($"Save location: {RootSavePath}");
            
            #if UNITY_EDITOR
            Log("Press F12 to open save folder in explorer");
            #endif
        }
        #endregion

        #region Public API - Save/Load
        
        /// <summary>
        /// Check if a save file exists
        /// </summary>
        public bool SaveExists()
        {
            bool exists = File.Exists(SaveFilePath);
            Log($"Save exists check: {exists}");
            return exists;
        }

        /// <summary>
        /// Save player data to disk
        /// </summary>
        /// <param name="playerData">Player data to save</param>
        /// <param name="playtime">Current playtime in seconds (optional)</param>
        /// <returns>True if save successful</returns>
        public bool SaveGame(PlayerData playerData, float playtime = 0f)
        {
            if (playerData == null)
            {
                LogError("Cannot save null player data!");
                return false;
            }

            try
            {
                // Create save data wrapper (includes metadata)
                SaveDataWrapper saveWrapper = new SaveDataWrapper
                {
                    playerData = playerData,
                    saveVersion = 1,
                    saveTimestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    playtimeSeconds = playtime
                };

                // Serialize to JSON
                string json = JsonUtility.ToJson(saveWrapper, prettyPrintJson);

                // Write to file
                File.WriteAllText(SaveFilePath, json);

                Log($"✓ Game saved: {playerData.playerName} (Level {playerData.Level})");
                
                // Trigger event
                GameEvents.TriggerGameSaved();
                
                return true;
            }
            catch (Exception e)
            {
                LogError($"Failed to save game: {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// Load player data from disk
        /// </summary>
        /// <returns>PlayerData if successful, null if failed</returns>
        public PlayerData LoadGame()
        {
            if (!SaveExists())
            {
                LogWarning("No save file to load");
                return null;
            }

            try
            {
                // Read file
                string json = File.ReadAllText(SaveFilePath);

                // Deserialize
                SaveDataWrapper saveWrapper = JsonUtility.FromJson<SaveDataWrapper>(json);

                if (saveWrapper?.playerData == null)
                {
                    LogError("Save file is corrupted or invalid!");
                    return null;
                }

                Log($"✓ Game loaded: {saveWrapper.playerData.playerName} (Level {saveWrapper.playerData.Level})");
                Log($"  Save version: {saveWrapper.saveVersion}");
                Log($"  Saved on: {saveWrapper.saveTimestamp}");
                
                // Trigger event
                GameEvents.TriggerGameLoaded();
                
                return saveWrapper.playerData;
            }
            catch (Exception e)
            {
                LogError($"Failed to load game: {e.Message}");
                return null;
            }
        }

        /// <summary>
        /// Delete save file
        /// </summary>
        public bool DeleteSave()
        {
            if (!SaveExists())
            {
                LogWarning("No save file to delete");
                return false;
            }

            try
            {
                File.Delete(SaveFilePath);
                Log("✓ Save file deleted");
                
                // Trigger event
                GameEvents.TriggerSaveDeleted();
                
                return true;
            }
            catch (Exception e)
            {
                LogError($"Failed to delete save: {e.Message}");
                return false;
            }
        }
        #endregion

        #region Save Data Wrapper
        
        /// <summary>
        /// Wrapper for save data with metadata
        /// </summary>
        [Serializable]
        private class SaveDataWrapper
        {
            public PlayerData playerData;
            public int saveVersion;
            public string saveTimestamp;
            public float playtimeSeconds;
        }
        
        #endregion

        #region Editor Debug Tools
        #if UNITY_EDITOR
        
        private void Update()
        {
            // F12: Open save folder
            if (Input.GetKeyDown(KeyCode.F12))
            {
                OpenSaveFolder();
            }
            
            // F11: Delete save (for testing)
            if (Input.GetKeyDown(KeyCode.F11))
            {
                if (UnityEditor.EditorUtility.DisplayDialog(
                    "Delete Save?",
                    "This will delete the save file. Continue?",
                    "Delete",
                    "Cancel"))
                {
                    DeleteSave();
                }
            }
        }

        [ContextMenu("Open Save Folder")]
        public void OpenSaveFolder()
        {
            if (!Directory.Exists(RootSavePath))
            {
                CreateFolderStructure();
            }

            Application.OpenURL("file://" + RootSavePath);
            Log("Opened save folder in explorer");
        }

        [ContextMenu("Delete Save File")]
        private void EditorDeleteSave()
        {
            DeleteSave();
        }

        [ContextMenu("Print Save Info")]
        private void PrintSaveInfo()
        {
            Debug.Log("=== SAVE MANAGER INFO ===");
            Debug.Log($"Initialized: {_isInitialized}");
            Debug.Log($"Root Path: {RootSavePath}");
            Debug.Log($"Character Path: {CharacterDataPath}");
            Debug.Log($"Save File: {SaveFilePath}");
            Debug.Log($"Save Exists: {SaveExists()}");
            
            if (SaveExists())
            {
                try
                {
                    string json = File.ReadAllText(SaveFilePath);
                    SaveDataWrapper wrapper = JsonUtility.FromJson<SaveDataWrapper>(json);
                    Debug.Log($"Player: {wrapper.playerData.playerName}");
                    Debug.Log($"Level: {wrapper.playerData.Level}");
                    Debug.Log($"Saved: {wrapper.saveTimestamp}");
                }
                catch (Exception e)
                {
                    Debug.LogError($"Failed to read save: {e.Message}");
                }
            }
            
            Debug.Log("========================");
        }

        #endif
        #endregion

        #region Logging
        private void Log(string message)
        {
            if (enableDebugLogs)
                Debug.Log($"[SaveManager] {message}");
        }

        private void LogWarning(string message)
        {
            Debug.LogWarning($"[SaveManager] ⚠️ {message}");
        }

        private void LogError(string message)
        {
            Debug.LogError($"[SaveManager] ❌ {message}");
        }
        #endregion
    }
}