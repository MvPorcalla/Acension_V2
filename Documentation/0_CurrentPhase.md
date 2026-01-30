My current Plan
---

## 🟢 **Game Flow (Final, Clean Version)**

```
Disclaimer (first launch only)
    ↓ REPLACE
Bootstrap (initialize core managers)
    ↓ REPLACE
Main Menu
    ├─→ Continue Game (if save exists)
    │       ↓ REPLACE
    │   BaseScreen (additive loading starts)
    │       ├─→ ADDITIVE: UI_Persistent
    │       └─→ ADDITIVE: SavedWorldScene
    │
    └─→ New Game
            ↓ REPLACE
        Character Creation
            ↓ REPLACE
        Intro Cutscene (first-time only)
            ↓ REPLACE
        BaseScreen (additive loading starts)
            ├─→ ADDITIVE: UI_Persistent
            └─→ ADDITIVE: World_StartingTown
```

**Notes (important):**

* `Bootstrap` **never stays loaded** — it only initializes and hands off
* `BaseScreen` becomes the **permanent gameplay shell**
* All actual gameplay worlds load **additively into BaseScreen**
* `UI_Persistent` loads **once** and never unloads

---

## 🧠 **Scene Responsibility (Very Clear)**

### 🔹 Disclaimer

* Shown **only on first launch**
* Sets a flag in PlayerPrefs / Save
* Immediately transitions forward

### 🔹 Bootstrap

* Initializes:

  * SaveManager
  * SceneFlowManager
  * Any global singletons
* No UI
* No gameplay
* No persistence
* Immediately routes to Main Menu

### 🔹 Main Menu

* Reads SaveManager
* Buttons:

  * Continue (only if save exists)
  * New Game
  * Quit
* No gameplay logic

### 🔹 Character Creation

* Creates initial player data
* Writes save
* No world loading yet

### 🔹 Intro Cutscene

* Story-only
* Played **once per save**
* Sets `introPlayed = true`

### 🔹 BaseScreen

* **Stays loaded**
* Handles:

  * Additive scene loading
  * UI layering
  * World swapping (town, combat, dungeon)

---

## 🛠 **Build Settings (Correct & Locked)**

```
Scenes In Build (Order Matters):
☑ 00_Disclaimer          ← Entry point
☑ 01_Bootstrap
☑ 02_MainMenu
☑ 03_CharacterCreation
☑ 04_Cutscene
☑ 05_BaseScreen
```

---

| Scene                | Lifetime                       | Notes                                                 |
| -------------------- | ------------------------------ | ----------------------------------------------------- |
| 00_Disclaimer        | Single → destroyed             | First-time disclaimer, full scene                     |
| 01_Bootstrap         | Persistent (DontDestroyOnLoad) | Holds managers only, never UI                         |
| 02_MainMenu          | Single → destroyed             | Main menu, full scene, never additive                 |
| 03_CharacterCreation | Single → destroyed             | Character creation, full scene                        |
| 04_Cutscene          | Single → destroyed             | Narrative cutscenes                                   |
| 05_BaseScreen        | Single + additive children     | Base gameplay scene; UI overlays load additively here |
| UI_Profile           | Additive                       | Overlay UI for profile, only in BaseScreen            |
| UI_Storage           | Additive                       | Overlay UI for storage/inventory, only in BaseScreen  |

---

## **📋 Build Settings (Correct Order):**
```
Scenes In Build:
☑ 00_Disclaimer          (index 0) ← Entry point
☑ 01_Bootstrap           (index 1)
☑ 02_MainMenu            (index 2)
☑ 03_CharacterCreation   (index 3)
☑ 04_Cutscene            (index 4)
☑ 05_BaseScreen          (index 5)

Currently this is what i have done

📁 00_Disclamer.unity
├── Main Camera
├── Canvas

📁 01_Bootstrap.unity
└── [GameBootstrap] (GameBootstrap.cs) ← SINGLE initialization object
    ├── SaveManager (SaveManager.cs)
    ├── SceneFlowManager (SceneFlowManager.cs)
    └── CharacterManager (CharacterManager.cs) <- CharacterBaseStat.Asset

📁 02_MainMenu.unity <- (To be implemented)
└── Canvas
    └── MenuPanel
        └── Content
            ├── Title
            │   ├── text
            ├── ActionButtons
            │   ├── StartGame
            │   │   ├── text
            │   ├── NewtGame   <- NewGame button will only show if there is already a save (functionality implement later)
            │   │   ├── text

📁 03_CharacterCreation.unity <- (To be implemented)

📁 04_Cutscene.unity <- (To be implemented)

📁 05_BaseScreen.unity <- ongoing currently doing

---

ConfirmationDialog
└── ConfirmationPanel
    └── Header
    └── Content
    └── ActionButton
        └── YesButton
        └── MoButton