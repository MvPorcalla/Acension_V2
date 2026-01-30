// ════════════════════════════════════════════════════════════════════════
// Assets/Scripts/Core/GameEvents.cs
// PHASE 3: Event hub with Phase 4 events added early for compatibility
// ════════════════════════════════════════════════════════════════════════

using System;
using UnityEngine;

namespace Ascension.Core
{
    /// <summary>
    /// Central event hub - all game state changes flow through here
    /// </summary>
    public static class GameEvents
    {
        // ════════════════════════════════════════════════════════════════
        // SCENE EVENTS
        // ════════════════════════════════════════════════════════════════
        
        public static event Action<string> OnSceneLoaded;
        public static event Action<string> OnSceneChanging;
        
        // ════════════════════════════════════════════════════════════════
        // SAVE/LOAD EVENTS
        // ════════════════════════════════════════════════════════════════
        
        public static event Action OnNewGameStarted;
        public static event Action OnGameSaved;
        public static event Action OnGameLoaded;
        public static event Action OnSaveDeleted;
        
        // ════════════════════════════════════════════════════════════════
        // CHARACTER EVENTS
        // ════════════════════════════════════════════════════════════════
        
        public static event Action<string> OnPlayerNameChanged;
        public static event Action<int> OnLevelUp; // ✅ ADDED
        public static event Action<float, float> OnHealthChanged; // ✅ ADDED (current, max)
        public static event Action<int, int> OnExperienceGained; // ✅ ADDED (gained, newTotal)
        
        // ════════════════════════════════════════════════════════════════
        // EVENT LIFECYCLE MANAGEMENT
        // ════════════════════════════════════════════════════════════════
        
        public static void ClearAllEvents()
        {
            OnSceneLoaded = null;
            OnSceneChanging = null;
            OnNewGameStarted = null;
            OnGameSaved = null;
            OnGameLoaded = null;
            OnSaveDeleted = null;
            OnPlayerNameChanged = null;
            OnLevelUp = null; // ✅ ADDED
            OnHealthChanged = null; // ✅ ADDED
            OnExperienceGained = null; // ✅ ADDED
            
            Debug.Log("[GameEvents] All events cleared");
        }
        
        public static void LogSubscriberCounts()
        {
            Debug.Log("=== GameEvents Subscriber Counts ===");
            LogEventCount("OnSceneLoaded", OnSceneLoaded);
            LogEventCount("OnSceneChanging", OnSceneChanging);
            LogEventCount("OnNewGameStarted", OnNewGameStarted);
            LogEventCount("OnGameSaved", OnGameSaved);
            LogEventCount("OnGameLoaded", OnGameLoaded);
            LogEventCount("OnSaveDeleted", OnSaveDeleted);
            LogEventCount("OnPlayerNameChanged", OnPlayerNameChanged);
            LogEventCount("OnLevelUp", OnLevelUp); // ✅ ADDED
            LogEventCount("OnHealthChanged", OnHealthChanged); // ✅ ADDED
            LogEventCount("OnExperienceGained", OnExperienceGained); // ✅ ADDED
            Debug.Log("====================================");
        }
        
        private static void LogEventCount(string eventName, Delegate eventDelegate)
        {
            int count = eventDelegate?.GetInvocationList()?.Length ?? 0;
            if (count > 0)
            {
                Debug.Log($"  {eventName}: {count} subscriber(s)");
            }
        }
        
        // ════════════════════════════════════════════════════════════════
        // EVENT TRIGGERS
        // ════════════════════════════════════════════════════════════════
        
        public static void TriggerSceneLoaded(string sceneName)
        {
            OnSceneLoaded?.Invoke(sceneName);
            Debug.Log($"[GameEvents] Scene loaded: {sceneName}");
        }
        
        public static void TriggerSceneChanging(string sceneName)
        {
            OnSceneChanging?.Invoke(sceneName);
            Debug.Log($"[GameEvents] Scene changing to: {sceneName}");
        }
        
        public static void TriggerNewGameStarted()
        {
            OnNewGameStarted?.Invoke();
            Debug.Log("[GameEvents] New game started");
        }
        
        public static void TriggerGameSaved()
        {
            OnGameSaved?.Invoke();
            Debug.Log("[GameEvents] Game saved");
        }
        
        public static void TriggerGameLoaded()
        {
            OnGameLoaded?.Invoke();
            Debug.Log("[GameEvents] Game loaded");
        }
        
        public static void TriggerSaveDeleted()
        {
            OnSaveDeleted?.Invoke();
            Debug.Log("[GameEvents] Save deleted");
        }
        
        public static void TriggerPlayerNameChanged(string newName)
        {
            OnPlayerNameChanged?.Invoke(newName);
            Debug.Log($"[GameEvents] Player name changed to: {newName}");
        }
        
        // ✅ ADDED - Phase 4 events (added early for compatibility)
        
        public static void TriggerLevelUp(int newLevel)
        {
            OnLevelUp?.Invoke(newLevel);
            Debug.Log($"[GameEvents] Level up! Now level {newLevel}");
        }
        
        public static void TriggerHealthChanged(float current, float max)
        {
            OnHealthChanged?.Invoke(current, max);
        }
        
        public static void TriggerExperienceGained(int gained, int newTotal)
        {
            OnExperienceGained?.Invoke(gained, newTotal);
        }
    }
}