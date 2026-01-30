// ════════════════════════════════════════════════════════════════════════
// Assets/Scripts/UI/Controllers/CharacterCreationController.cs
// PHASE 3: Character creation scene controller
// Handles name input, attribute allocation, and stat preview
// Attach to: 03_CharacterCreation → Canvas
// ════════════════════════════════════════════════════════════════════════

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Ascension.Core;
using Ascension.Character.Core;
using Ascension.Data;

namespace Ascension.UI.Controllers
{
    /// <summary>
    /// Controls character creation flow:
    /// 1. Name input
    /// 2. Attribute allocation (STR, INT, AGI, END, WIS)
    /// 3. Real-time stat preview
    /// 4. Confirm → Save → Go to Cutscene
    /// </summary>
    public class CharacterCreationController : MonoBehaviour
    {
        #region Serialized Fields
        
        [Header("Name Input")]
        [SerializeField] private TMP_InputField nameInputField;
        [SerializeField] private int minNameLength = 3;
        [SerializeField] private int maxNameLength = 16;
        
        [Header("Attribute Allocation UI")]
        [SerializeField] private TextMeshProUGUI availablePointsText;
        [SerializeField] private Button resetButton;
        [SerializeField] private Button confirmButton;
        
        [Header("Attribute Controls - STR")]
        [SerializeField] private Button strMinusButton;
        [SerializeField] private Button strPlusButton;
        [SerializeField] private TextMeshProUGUI strValueText;
        
        [Header("Attribute Controls - INT")]
        [SerializeField] private Button intMinusButton;
        [SerializeField] private Button intPlusButton;
        [SerializeField] private TextMeshProUGUI intValueText;
        
        [Header("Attribute Controls - AGI")]
        [SerializeField] private Button agiMinusButton;
        [SerializeField] private Button agiPlusButton;
        [SerializeField] private TextMeshProUGUI agiValueText;
        
        [Header("Attribute Controls - END")]
        [SerializeField] private Button endMinusButton;
        [SerializeField] private Button endPlusButton;
        [SerializeField] private TextMeshProUGUI endValueText;
        
        [Header("Attribute Controls - WIS")]
        [SerializeField] private Button wisMinusButton;
        [SerializeField] private Button wisPlusButton;
        [SerializeField] private TextMeshProUGUI wisValueText;
        
        [Header("Stat Preview Display")]
        [SerializeField] private TextMeshProUGUI adText;
        [SerializeField] private TextMeshProUGUI apText;
        [SerializeField] private TextMeshProUGUI critRateText;
        [SerializeField] private TextMeshProUGUI critDamageText;
        [SerializeField] private TextMeshProUGUI attackSpeedText;
        [SerializeField] private TextMeshProUGUI defenseText;
        [SerializeField] private TextMeshProUGUI hpText;
        [SerializeField] private TextMeshProUGUI evasionText;
        [SerializeField] private TextMeshProUGUI tenacityText;
        
        [Header("Stat Preview Display - Item-Only Stats (Phase 4)")]
        [SerializeField] private TextMeshProUGUI lethalityText;
        [SerializeField] private TextMeshProUGUI penetrationText;
        [SerializeField] private TextMeshProUGUI lifestealText;
        
        [Header("Debug Settings")]
        [SerializeField] private bool enableDebugLogs = true;
        
        #endregion

        #region Private Fields
        
        private CharacterAttributes _workingAttributes;
        private CharacterAttributes _baseAttributes;
        private int _availablePoints;
        private int _totalPoints;
        
        #endregion

        #region Unity Lifecycle
        
        private void Awake()
        {
            if (!ValidateReferences())
            {
                enabled = false;
                return;
            }
        }

        private void Start()
        {
            // Ensure Bootstrap is ready
            if (GameBootstrap.Instance == null || !GameBootstrap.Instance.IsInitialized)
            {
                Debug.LogError("[CharCreation] GameBootstrap not initialized!");
                return;
            }

            InitializeCharacterCreation();
            RegisterListeners();
            
            Log("Character Creation initialized");
        }

        #endregion

        #region Initialization
        
        private bool ValidateReferences()
        {
            bool isValid = true;

            // Name input
            if (nameInputField == null)
            {
                Debug.LogError("[CharCreation] Name input field not assigned!");
                isValid = false;
            }

            // Buttons
            if (resetButton == null || confirmButton == null)
            {
                Debug.LogError("[CharCreation] Reset or Confirm button not assigned!");
                isValid = false;
            }

            // Attribute buttons (just check one set as example)
            if (strMinusButton == null || strPlusButton == null || strValueText == null)
            {
                Debug.LogError("[CharCreation] STR controls not fully assigned!");
                isValid = false;
            }

            // Available points text
            if (availablePointsText == null)
            {
                Debug.LogError("[CharCreation] Available points text not assigned!");
                isValid = false;
            }

            return isValid;
        }

        private void InitializeCharacterCreation()
        {
            var baseStats = GameBootstrap.Character.BaseStats;

            // Get starting attributes from ScriptableObject
            _baseAttributes = new CharacterAttributes(
                baseStats.startingSTR,
                baseStats.startingINT,
                baseStats.startingAGI,
                baseStats.startingEND,
                baseStats.startingWIS
            );

            // Create working copy
            _workingAttributes = _baseAttributes.Clone();

            // Set available points
            _totalPoints = baseStats.bonusPointsToAllocate;
            _availablePoints = _totalPoints;

            // Initialize UI
            nameInputField.text = "";
            nameInputField.characterLimit = maxNameLength;
            
            UpdateUI();
        }

        private void RegisterListeners()
        {
            // Name input
            nameInputField.onValueChanged.AddListener(OnNameChanged);

            // Attribute buttons
            strMinusButton.onClick.AddListener(() => ModifyAttribute(AttributeType.STR, -1));
            strPlusButton.onClick.AddListener(() => ModifyAttribute(AttributeType.STR, 1));
            
            intMinusButton.onClick.AddListener(() => ModifyAttribute(AttributeType.INT, -1));
            intPlusButton.onClick.AddListener(() => ModifyAttribute(AttributeType.INT, 1));
            
            agiMinusButton.onClick.AddListener(() => ModifyAttribute(AttributeType.AGI, -1));
            agiPlusButton.onClick.AddListener(() => ModifyAttribute(AttributeType.AGI, 1));
            
            endMinusButton.onClick.AddListener(() => ModifyAttribute(AttributeType.END, -1));
            endPlusButton.onClick.AddListener(() => ModifyAttribute(AttributeType.END, 1));
            
            wisMinusButton.onClick.AddListener(() => ModifyAttribute(AttributeType.WIS, -1));
            wisPlusButton.onClick.AddListener(() => ModifyAttribute(AttributeType.WIS, 1));

            // Action buttons
            resetButton.onClick.AddListener(OnResetClicked);
            confirmButton.onClick.AddListener(OnConfirmClicked);
        }

        #endregion

        #region Attribute Modification
        
        private void ModifyAttribute(AttributeType attributeType, int delta)
        {
            int currentValue = _workingAttributes.GetAttribute(attributeType);
            int baseValue = _baseAttributes.GetAttribute(attributeType);
            int newValue = currentValue + delta;

            // Validation: Can't go below base value
            if (newValue < baseValue)
            {
                Log($"Cannot reduce {attributeType} below base value ({baseValue})");
                return;
            }

            // Validation: Need points to increase
            if (delta > 0 && _availablePoints <= 0)
            {
                Log("No points available to allocate");
                return;
            }

            // Apply change
            _workingAttributes.SetAttribute(attributeType, newValue);
            _availablePoints -= delta;

            UpdateUI();
            
            Log($"{attributeType} changed: {currentValue} → {newValue}");
        }

        #endregion

        #region UI Updates
        
        private void UpdateUI()
        {
            // Update available points
            availablePointsText.text = $"Available Points: {_availablePoints}";

            // Update attribute displays
            strValueText.text = _workingAttributes.STR.ToString();
            intValueText.text = _workingAttributes.INT.ToString();
            agiValueText.text = _workingAttributes.AGI.ToString();
            endValueText.text = _workingAttributes.END.ToString();
            wisValueText.text = _workingAttributes.WIS.ToString();

            // Update button interactivity
            UpdateAttributeButtons(AttributeType.STR, strMinusButton, strPlusButton);
            UpdateAttributeButtons(AttributeType.INT, intMinusButton, intPlusButton);
            UpdateAttributeButtons(AttributeType.AGI, agiMinusButton, agiPlusButton);
            UpdateAttributeButtons(AttributeType.END, endMinusButton, endPlusButton);
            UpdateAttributeButtons(AttributeType.WIS, wisMinusButton, wisPlusButton);

            // Update stat preview
            UpdateStatPreview();

            // Update confirm button
            UpdateConfirmButton();
        }

        private void UpdateAttributeButtons(AttributeType attributeType, Button minusButton, Button plusButton)
        {
            int currentValue = _workingAttributes.GetAttribute(attributeType);
            int baseValue = _baseAttributes.GetAttribute(attributeType);

            // Minus button: Can only reduce if above base value
            minusButton.interactable = currentValue > baseValue;

            // Plus button: Can only increase if points available
            plusButton.interactable = _availablePoints > 0;
        }

        private void UpdateStatPreview()
        {
            // Get preview stats from CharacterManager
            CharacterDerivedStats previewStats = GameBootstrap.Character.GetStatsPreview(_workingAttributes);

            if (previewStats == null) return;

            // Update stat display
            hpText.text = $"{previewStats.MaxHP:F0}";
            adText.text = $"{previewStats.AD:F1}";
            apText.text = $"{previewStats.AP:F1}";
            defenseText.text = $"{previewStats.Defense:F1}";
            attackSpeedText.text = $"{previewStats.AttackSpeed:F1}";
            critRateText.text = $"{previewStats.CritRate:F1}%";
            critDamageText.text = $"{previewStats.CritDamage:F1}%";
            evasionText.text = $"{previewStats.Evasion:F1}%";
            tenacityText.text = $"{previewStats.Tenacity:F1}%";
            
            // Item-only stats (Phase 4 - currently always 0)
            if (lethalityText != null)
                lethalityText.text = $"{previewStats.Lethality:F1}";
            
            if (penetrationText != null)
                penetrationText.text = $"{previewStats.Penetration:F1}%";
            
            if (lifestealText != null)
                lifestealText.text = $"{previewStats.Lifesteal:F1}%";
        }

        private void UpdateConfirmButton()
        {
            // Confirm button enabled when:
            // 1. Name is valid
            // 2. All points are spent (optional - remove this check if you want to allow unspent points)
            
            bool nameValid = IsNameValid(nameInputField.text);
            bool allPointsSpent = _availablePoints == 0;

            confirmButton.interactable = nameValid && allPointsSpent;
        }

        #endregion

        #region Name Validation
        
        private void OnNameChanged(string newName)
        {
            UpdateConfirmButton();
        }

        private bool IsNameValid(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            if (name.Length < minNameLength)
                return false;

            if (name.Length > maxNameLength)
                return false;

            return true;
        }

        #endregion

        #region Button Callbacks
        
        private void OnResetClicked()
        {
            Log("Resetting attributes to base values");

            // Reset to base attributes
            _workingAttributes = _baseAttributes.Clone();
            _availablePoints = _totalPoints;

            UpdateUI();
        }

        private void OnConfirmClicked()
        {
            string playerName = nameInputField.text.Trim();

            // Final validation
            if (!IsNameValid(playerName))
            {
                Debug.LogWarning("[CharCreation] Invalid name!");
                return;
            }

            if (_availablePoints > 0)
            {
                Debug.LogWarning($"[CharCreation] {_availablePoints} points unspent!");
                // Uncomment below to allow confirmation with unspent points:
                // (Currently blocked by UpdateConfirmButton)
            }

            Log($"Creating character: {playerName}");
            CreateCharacter(playerName);
        }

        #endregion

        #region Character Creation
        
        private void CreateCharacter(string playerName)
        {
            // Create new player through CharacterManager
            GameBootstrap.Character.CreateNewPlayer(playerName);

            // Apply allocated attributes
            int pointsSpent = _totalPoints - _availablePoints;
            bool success = GameBootstrap.Character.ApplyAttributePoints(_workingAttributes, pointsSpent);

            if (!success)
            {
                Debug.LogError("[CharCreation] Failed to apply attribute points!");
                return;
            }

            // Get player data for saving
            PlayerData playerData = GameBootstrap.Character.GetPlayerDataForSave();

            // Save to disk
            bool saved = GameBootstrap.Save.SaveGame(playerData, 0f);

            if (!saved)
            {
                Debug.LogError("[CharCreation] Failed to save character!");
                return;
            }

            Log($"✓ Character created and saved: {playerName}");

            // Proceed to cutscene
            GoToCutscene();
        }

        private void GoToCutscene()
        {
            Log("Loading cutscene...");
            GameBootstrap.SceneFlow.GoToCutscene();
        }

        #endregion

        #region Logging
        
        private void Log(string message)
        {
            if (enableDebugLogs)
                Debug.Log($"[CharCreation] {message}");
        }

        #endregion

        #region Editor Tools
        
#if UNITY_EDITOR
        [ContextMenu("Debug: Print Current Attributes")]
        private void DebugPrintAttributes()
        {
            if (_workingAttributes == null)
            {
                Debug.Log("[CharCreation] Not initialized yet");
                return;
            }

            Debug.Log("=== CHARACTER CREATION STATE ===");
            Debug.Log($"Available Points: {_availablePoints}/{_totalPoints}");
            Debug.Log($"STR: {_workingAttributes.STR} (base: {_baseAttributes.STR})");
            Debug.Log($"INT: {_workingAttributes.INT} (base: {_baseAttributes.INT})");
            Debug.Log($"AGI: {_workingAttributes.AGI} (base: {_baseAttributes.AGI})");
            Debug.Log($"END: {_workingAttributes.END} (base: {_baseAttributes.END})");
            Debug.Log($"WIS: {_workingAttributes.WIS} (base: {_baseAttributes.WIS})");
            Debug.Log("===============================");
        }

        [ContextMenu("Debug: Auto-Fill Valid Name")]
        private void DebugAutoFillName()
        {
            if (nameInputField != null)
            {
                nameInputField.text = "TestHero";
                UpdateConfirmButton();
            }
        }
        
        [ContextMenu("Debug: Spend All Points on STR")]
        private void DebugSpendAllOnSTR()
        {
            while (_availablePoints > 0)
            {
                ModifyAttribute(AttributeType.STR, 1);
            }
        }

[ContextMenu("DEBUG: Test Stat Preview")]
private void DebugTestStatPreview()
{
    Debug.Log("=== STAT PREVIEW DEBUG ===");
    
    // Check if working attributes exist
    if (_workingAttributes == null)
    {
        Debug.LogError("❌ _workingAttributes is NULL!");
        return;
    }
    
    Debug.Log($"Working Attributes: STR={_workingAttributes.STR}, INT={_workingAttributes.INT}, AGI={_workingAttributes.AGI}, END={_workingAttributes.END}, WIS={_workingAttributes.WIS}");
    
    // Check if CharacterManager exists
    if (GameBootstrap.Character == null)
    {
        Debug.LogError("❌ GameBootstrap.Character is NULL!");
        return;
    }
    
    Debug.Log("✓ CharacterManager exists");
    
    // Check if BaseStats exists
    if (GameBootstrap.Character.BaseStats == null)
    {
        Debug.LogError("❌ BaseStats is NULL!");
        return;
    }
    
    Debug.Log($"✓ BaseStats loaded: {GameBootstrap.Character.BaseStats.name}");
    Debug.Log($"  BaseHP: {GameBootstrap.Character.BaseStats.BaseHP}");
    Debug.Log($"  BaseAD: {GameBootstrap.Character.BaseStats.BaseAD}");
    Debug.Log($"  STRtoAD: {GameBootstrap.Character.BaseStats.STRtoAD}");
    Debug.Log($"  ENDtoHP: {GameBootstrap.Character.BaseStats.ENDtoHP}");
    
    // Try to get preview
    CharacterDerivedStats preview = GameBootstrap.Character.GetStatsPreview(_workingAttributes);
    
    if (preview == null)
    {
        Debug.LogError("❌ GetStatsPreview returned NULL!");
        return;
    }
    
    Debug.Log("=== PREVIEW STATS ===");
    Debug.Log($"HP: {preview.MaxHP}");
    Debug.Log($"AD: {preview.AD}");
    Debug.Log($"AP: {preview.AP}");
    Debug.Log($"Defense: {preview.Defense}");
    Debug.Log($"Attack Speed: {preview.AttackSpeed}");
    Debug.Log("======================");
}
#endif

        #endregion
    }
}