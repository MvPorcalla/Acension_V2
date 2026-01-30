// ════════════════════════════════════════════════════════════════════════
// Assets/Scripts/Data/Config/SceneManifest.cs
// PHASE 3: Central scene registry
// ════════════════════════════════════════════════════════════════════════

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Ascension.Data.Config
{
    [CreateAssetMenu(fileName = "SceneManifest", menuName = "Ascension/Configuration/Scene Manifest")]
    public class SceneManifest : ScriptableObject
    {
        [SerializeField] private List<SceneMetadata> scenes = new List<SceneMetadata>();
        
        // ════════════════════════════════════════════════════════════════
        // PUBLIC API - Query Methods
        // ════════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Get metadata for a scene (returns null if not found)
        /// </summary>
        public SceneMetadata GetSceneData(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName)) return null;
            return scenes.Find(s => s.sceneName == sceneName);
        }
        
        /// <summary>
        /// Check if scene exists in manifest
        /// </summary>
        public bool HasScene(string sceneName)
        {
            return GetSceneData(sceneName) != null;
        }
        
        /// <summary>
        /// Check if scene is a UI scene (loads additively)
        /// </summary>
        public bool IsUIScene(string sceneName)
        {
            var data = GetSceneData(sceneName);
            return data != null && data.category == SceneCategory.UI;
        }
        
        /// <summary>
        /// Check if scene is persistent (Bootstrap)
        /// </summary>
        public bool IsPersistentScene(string sceneName)
        {
            var data = GetSceneData(sceneName);
            return data != null && data.category == SceneCategory.Persistent;
        }
        
        /// <summary>
        /// Get all scenes of a specific category
        /// </summary>
        public List<SceneMetadata> GetScenesByCategory(SceneCategory category)
        {
            return scenes.FindAll(s => s.category == category);
        }
        
        // ════════════════════════════════════════════════════════════════
        // EDITOR VALIDATION
        // ════════════════════════════════════════════════════════════════
        
#if UNITY_EDITOR
        private void OnValidate()
        {
            RemoveInvalidEntries();
            ValidateSceneNamesExist();
        }
        
        private void RemoveInvalidEntries()
        {
            scenes.RemoveAll(s => !s.IsValid);
        }
        
        private void ValidateSceneNamesExist()
        {
            var buildScenes = EditorBuildSettings.scenes
                .Select(s => System.IO.Path.GetFileNameWithoutExtension(s.path))
                .ToHashSet();
            
            foreach (var sceneData in scenes)
            {
                if (!buildScenes.Contains(sceneData.sceneName))
                {
                    Debug.LogWarning(
                        $"[SceneManifest] Scene '{sceneData.sceneName}' not found in Build Settings!",
                        this
                    );
                }
            }
        }
        
        [ContextMenu("Auto-Populate from Build Settings")]
        private void AutoPopulateFromBuildSettings()
        {
            if (!EditorUtility.DisplayDialog(
                "Auto-Populate Scene Manifest",
                "This will CLEAR all existing entries and rebuild from Build Settings.\n\nContinue?",
                "Yes, Rebuild",
                "Cancel"))
            {
                return;
            }
            
            scenes.Clear();
            
            foreach (var buildScene in EditorBuildSettings.scenes)
            {
                if (!buildScene.enabled) continue;
                
                string sceneName = System.IO.Path.GetFileNameWithoutExtension(buildScene.path);
                
                scenes.Add(new SceneMetadata
                {
                    sceneName = sceneName,
                    category = InferCategory(sceneName),
                    displayName = sceneName
                });
            }
            
            EditorUtility.SetDirty(this);
            Debug.Log($"[SceneManifest] ✓ Auto-populated {scenes.Count} scenes", this);
        }
        
        private SceneCategory InferCategory(string sceneName)
        {
            if (sceneName.StartsWith("UI_")) return SceneCategory.UI;
            if (sceneName.Contains("Bootstrap")) return SceneCategory.Persistent;
            return SceneCategory.Content;
        }
        
        [ContextMenu("Print Scene List")]
        private void PrintSceneList()
        {
            Debug.Log("=== SCENE MANIFEST ===");
            foreach (SceneCategory category in Enum.GetValues(typeof(SceneCategory)))
            {
                var categoryScenes = GetScenesByCategory(category);
                Debug.Log($"\n{category} ({categoryScenes.Count}):");
                foreach (var scene in categoryScenes)
                {
                    Debug.Log($"  - {scene.sceneName}");
                }
            }
            Debug.Log("=====================");
        }
#endif
    }
}