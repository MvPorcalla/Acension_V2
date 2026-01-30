// ════════════════════════════════════════════════════════════════════════
// Assets/Scripts/Data/Config/SceneMetadata.cs
// PHASE 3: Scene metadata structure
// ════════════════════════════════════════════════════════════════════════

using System;
using UnityEngine;

namespace Ascension.Data.Config
{
    /// <summary>
    /// Metadata for a single scene
    /// </summary>
    [Serializable]
    public class SceneMetadata
    {
        [Header("Identity")]
        [Tooltip("Scene name (must match Unity scene file name exactly)")]
        public string sceneName;
        
        [Tooltip("Scene category")]
        public SceneCategory category;
        
        [Header("Display Info")]
        [Tooltip("Display name for UI (optional)")]
        public string displayName;
        
        // ════════════════════════════════════════════════════════════════
        // HELPER PROPERTIES
        // ════════════════════════════════════════════════════════════════
        
        public string DisplayName => string.IsNullOrEmpty(displayName) ? sceneName : displayName;
        public bool IsValid => !string.IsNullOrWhiteSpace(sceneName);
    }
    
    /// <summary>
    /// Scene categories for organizational clarity
    /// </summary>
    public enum SceneCategory
    {
        Persistent,  // Bootstrap (never unload, DontDestroyOnLoad)
        Content,     // MainMenu, CharacterCreation, BaseScreen, Cutscene
        UI           // UI_Profile, UI_Inventory, etc. (additive overlays)
    }
}