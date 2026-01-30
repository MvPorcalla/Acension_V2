---

## 🏗️ **Unity Scene Hierarchy Setup**

### **Scene: 03_CharacterCreation.unity**
```
03_CharacterCreation
│
├── Main Camera
│
└── Canvas (CharacterCreationController.cs attached here)
    │
    ├── Background
    │   └── Image (background art)
    │
    └── CreationPanel
        ├── Header
        │   └── Title
        │       └── TextMeshProUGUI ("Create Your Character")
        │
        ├── NameInputPanel
        │   └── NameInputField
        │       ├── Placeholder
        │       │   └── TextMeshProUGUI ("Enter your name...")
        │       └── Text
        │           └── TextMeshProUGUI
        │
        ├── AttributeAllocationPanel
        │   ├── HeaderSection
        │   │   └── TextMeshProUGUI
        │   │
        │   ├── AttributeRow_STR
        │   │   ├── Atribute_Text
        │   │   │   └── TextMeshProUGUI ("STR")
        │   │   ├── Attribute_STR_Value
        │   │   │   └── TextMeshProUGUI ("[0]")
        │   │   └── Attribute_Button
        │   │       ├── Str_Button_minus
        │   │       └── Str_Button_plus
        │   │
        │   ├── AttributeRow_INT
        │   │   ├── Atribute_Text
        │   │   │   └── TextMeshProUGUI ("INT")
        │   │   ├── Attribute_INT_Value
        │   │   │   └── TextMeshProUGUI ("[0]")
        │   │   └── Attribute_Button
        │   │       ├── Int_Button_minus
        │   │       └── Int_Button_plus
        │   │
        │   ├── AttributeRow_AGI
        │   │   ├── Atribute_Text
        │   │   │   └── TextMeshProUGUI ("AGI")
        │   │   ├── Attribute_AGI_Value
        │   │   │   └── TextMeshProUGUI ("[0]")
        │   │   └── Attribute_Button
        │   │       ├── Agi_Button_minus
        │   │       └── Agi_Button_plus
        │   │
        │   ├── AttributeRow_END
        │   │   ├── Atribute_Text
        │   │   │   └── TextMeshProUGUI ("END")
        │   │   ├── Attribute_END_Value
        │   │   │   └── TextMeshProUGUI ("[0]")
        │   │   └── Attribute_Button
        │   │       ├── End_Button_minus
        │   │       └── End_Button_plus
        │   │
        │   ├── AttributeRow_WIS
        │   │   ├── Atribute_Text
        │   │   │   └── TextMeshProUGUI ("WIS")
        │   │   ├── Attribute_WIS_Value
        │   │   │   └── TextMeshProUGUI ("[0]")
        │   │   └── Attribute_Button
        │   │       ├──Wis_Button_minus
        │   │       └── Wis_Button_plus
        │   │
        │   └── Points
        │       ├── Points_Text
        │       └── Points_Value
        │    
        ├── StatPreviewPanel
        │   ├── Header
        │   │   └── TextMeshProUGUI ("Stat Preview")
        │   │
        │   ├── Base_AD
        │   │   ├── Atribute_Text ("AD:")
        │   │   └── AD_Value
        │   │
        │   ├── Base_AP
        │   │   ├── Atribute_Text ("AP:")
        │   │   └── AP_Value
        │   │
        │   ├── Base_CritRate
        │   │   ├── Atribute_Text ("Crit Rate:")
        │   │   └── CritRate_Value
        │   │
        │   ├── Base_CritDamage
        │   │   ├── Atribute_Text ("Crit Damage:")
        │   │   └── CritDamage_Value
        │   │
        │   ├── Base_Lithality
        │   │   ├── Atribute_Text ("Lithality:")
        │   │   └── Lithality_Value
        │   │
        │   ├── Penetration
        │   │   ├── Atribute_Text ("Penetration:")
        │   │   └── Penetration_Value
        │   │
        │   ├── Base_Lifesteal
        │   │   ├── Atribute_Text ("Lifesteal:")
        │   │   └── Lifesteal_Value
        │   │
        │   ├── Base_AttackSpeed
        │   │   ├── Atribute_Text ("Attack Speed:")
        │   │   └── AttackSpeed_Value
        │   │
        │   ├── Base_HP
        │   │   ├── Atribute_Text ("HP:")
        │   │   └── HP_Value
        │   │
        │   ├── Base_Defense
        │   │   ├── Atribute_Text ("Defense:")
        │   │   └── Defense_Value
        │   │
        │   ├── Base_Evasion
        │   │   ├── Atribute_Text ("Evasion:")
        │   │   └── Evasion_Value
        │   │
        │   └── Base_Tenacity
        │       ├── Atribute_Text ("Tenacity:")
        │       └── Tenacity_Value
        │
        └── ActionButton
            ├── ConfirmButton
            │   └── Text 
            └── ResetButton
                └── Text
```    