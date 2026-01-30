JSON File
    ↓
CharacterManager (Single Source of Truth)
    ↓
    ├─→ PlayerHUD (listens to events)
    ├─→ PotionPopupUI (reads stats)
    ├─→ PotionManager (modifies stats, triggers events)
    ├─→ InventoryManager (reads stats)
    └─→ Any other system...

---

#  New Unity Scene

📁 00_Disclamer.unity
├── Main Camera
├── Canvas

📁 01_Bootstrap.unity
├── [GameBootstrap] (GameBootstrap.cs) ← SINGLE initialization object
│   ├── SaveManager (SaveManager.cs)
│   ├── CharacterManager
│   ├── InventoryManager
│   ├── EquipmentManager
│   ├── SkillLoadoutManager
│   └── SceneFlowManager
│
└── [PersistentUI] ← Canvas with all UI (DontDestroyOnLoad)
    ├── EventSystem
    ├── HUDLayer
    │   ├── PlayerHUD
    │   └── GlobalMenu
    ├── PopupLayer
    │   ├── PotionPopup
    │   ├── ItemPopup
    │   └── GearPopup
    ├── ToastLayer
    │   └── ToastManager
    └── OverlayLayer
        └── FadeScreen

📁 01_Bootstrap.unity
├── [GameBootstrap] ← Main GameObject with GameBootstrap.cs
│   ├── SaveManager (child GameObject)
│   ├── CharacterManager (child GameObject)
│   ├── InventoryManager (child GameObject)
│   ├── EquipmentManager (child GameObject)
│   ├── SkillLoadoutManager (child GameObject) ← Need to see script
│   ├── PotionManager (child GameObject) ← Need to see script
│   └── SceneFlowManager (child GameObject)
│
└── [PersistentUICanvas] ← Assigned to GameBootstrap's persistentUICanvas field
    ├── EventSystem
    ├── HUDLayer (GameObject)
    │   ├── PlayerHUD (GameObject) ← Need to confirm script
    │   └── GlobalMenu (GameObject) ← Need to confirm script
    └── OverlayLayer (GameObject)
        └── FadeScreen (GameObject)

📁 02_MainMenu.Unity
├── Main Camera
├── Controller <-  [ ]

├── Canvas

📁 03_CharacterCreation.Unity
│
├── Main Camera
├── Controller (CharacterCreationController.cs attached here)
└── Canvas
    └── CreationPanel
        ├── ...

📁 04_Cutscene.unity (Persistent Scene)
├── Main Camera
├── Controller <-  [ ]

├── Canvas

📁 05_BaseScreen.unity (Persistent Scene)
├── Main Camera
├── Controller <-  []
├── Canvas
    ├── TopBar (RectTransform - anchored to top)
    ├── PlayerStatusBar (Horizontal Layout Group)
    │   ├── LeftSection (Vertical Layout Group)
    │   │   ├── PlayerNameText (TextMeshProUGUI) → "PlayerName"
    │   │   ├── PlayerLevel (TextMeshProUGUI) → "Lv.999"
    │   │   └── HealthBar (Slider or custom)
    │   │       ├── Background
    │   │       ├── Fill
    │   │       └── HPText (TextMeshProUGUI) → "850/1000"
    │   │
    │   ├── Spacer (Layout Element - Flexible Space)
    │   │
    │   └── RightSection (Horizontal Layout Group)
    │       ├── GoldDisplay (Horizontal Layout Group)
    │       │   ├── GoldIcon (Image)
    │       │   └── GoldText (TextMeshProUGUI) → "12,345"
    │       │
    │       ├── Separator (Image) → "|"
    │       │
    │       └── GemDisplay (Horizontal Layout Group)
    │           ├── GemIcon (Image)
    │           └── GemText (TextMeshProUGUI) → "678"

    ├── AdditiveContentArea
    │   └── DefaultHomePanel (6 buttons - part of base scene)
    │       ├── RoomButton
    │       ├── RoomButton
    │       ├── WorldMapButton
    │       ├── RoomButton
    │       ├── RoomButton
    │       └── ...
    └── BottomMenuNav (persistent)

📁 UI_Storage.unity (Load when entering Storage Room)
└── Canvas
    ├── Background
    ├── PopupLayer (GameObject)
    │   ├── PopupManager (with PopupManager.cs)
    │   │
    │   ├── PotionPopup (GameObject) (PotionPopup.cs)
    │   ├── ItemPopup (GameObject) (ItemPopup.cs)
    │   └── GearPopup (GameObject) (GearPopup.cs)
    ├── ToastLayer (GameObject)
    │   └── ToastManager (GameObject) ← Need to confirm script
    │
    ├── StorageRoomPanel    (fills screen)
    │    ├── Roomheader
    │    │    ├── backButton
    │    │    └── Title
    │    │
    │    ├── BagInventoryUI (Players Bag 12 Max slots (can be increase by equipable bag))
    │    │    ├── Bagheader
    │    │    │    ├── Title
    │    │    │    └── StoreAllButton
    │    │    │         └── text (TMP)
    │    │    └── BagPanel
    │    │         └── BagViewport
    │    │              └── BagContent (GridLayoutGroup)
    │    │                   ├── EmptySlot (Prefab)
    │    │                   │    ├── Button (button)
    │    │                   │    ├── ItemIcon (Image)
    │    │                   │    ├── EquipedIndicator
    │    │                   │    └── Quantity (TMP - max x999 after that new slot)
    │    │                   ├── ...
    │    │ 
    │    ├── EquippedGearPreview   ← (EquippedGearPreviewUI)
    │    │     ├── PreviewHeader
    │    │     └── PreviewContent
    │    │         ├── GPS_Weapon
    │    │         │    ├── Background   ← Image
    │    │         │    ├── Icon         ← Image
    │    │         │    ├── EmptyOverlay ← Image or GO
    │    │         │    └── Label        ← TMP_Text (optional)
    │    │         ├── GPS_Helmet
    │    │         ├── GPS_Chest
    │    │         ├── GPS_Gloves
    │    │         ├── GPS_Boots
    │    │         ├── GPS_Acc1
    │    │         └── GPS_Acc2
    │    │
    │    └── StorageInventoryUI (All Items Player have including weapon, misc, potion, gear, materials, etc)
    │         ├── Storageheader
    │         │    ├── background
    │         │    └── Title
    │         ├── SortSection
    │              ├── SortButtons
    │         │         ├── AllItemButton
    │         │         ├── WeaponButton
    │         │         ├── GearButton
    │         │         ├── PotionButton
    │         │         ├── MaterialsButton
    │         │         ├── MiscButton
    │         └── StoragePanel
    │              └── StorageViewport
    │                   └── StorageContent (GridLayoutGroup)
    │                        ├── SitemSlot (Prefab)
    │                        │    ├── Button (button)
    │                        │    ├── ItemIcon (Image)
    │                        │    ├── EquipedIndicator
    │                        │    └── Quantity (TMP - max x999 after that new slot)
    │                        ├── ...

---------------------------------------------------------------------------

# UI Scene

📁 UI_Worldmap.unity (Load when entering WorldMap)
└── Canvas
    └── WorldMapPanel

📁 UI_Storage.unity (Load when entering Storage Room)
└── Canvas
    └── StorageRoomPanel ← MOVE HERE
        ├── RoomHeader
        ├── BagInventoryUI (12 slots)
        ├── EquippedGearPreview (7 slots)
        └── StorageInventoryUI (60 slots)

📁 UI_Inventory.unity (Load when pressing InventoryButton)
└── Canvas
    └── InventoryPanel ← MOVE HERE
        ├── EquippedGearPreview (7 slots)
        └── BagInventoryUI (12 slots)

📁 UI_Profile.unity (Load when pressing ProfileButton)
└── Canvas
    └── MenuPanelsLayer
        └── ProfilePanel ← MOVE HERE
            ├── ProfileHeader
            ├── PlayerInfoSection
            ├── PlayerPreview
            └── AttributeStatsSection

📁 UI_Quest.unity (Load when pressing QuestButton)
└── Canvas
    └── QuestPanel ← MOVE HERE

📁 UI_Codex.unity (Load when pressing CodexButton)
└── Canvas
    └── CodexPanel ← MOVE HERE

📁 UI_Cooking.unity (Future - Load when entering Cooking Room)
└── Canvas
    └── CookingPanel

📁 UI_Brewing.unity (Future - Load when entering Brewing Room)
└── Canvas
    └── BrewingPanel

📁 UI_Crafting.unity (Future - Load when entering Crafting Room)
└── Canvas
    └── CraftingPanel

