# **Player Stats Attribute Documentation (CORRECTED - FLAT BONUSES)**

## **STR – Strength**

*Increases physical damage.*

**Affects:**

* **AD**: +0.5 AD per STR (flat bonus)

---

## **INT – Intelligence**

*Boosts magic damage.*

**Affects:**

* **AP**: +0.5 AP per INT (flat bonus)

---

## **AGI – Agility**

*Improves precision, dodge capability, and speed.*

**Affects:**

* **Attack Speed**: +1.0 per AGI (flat bonus)
* **Crit Rate**: +0.15% per AGI
* **Evasion**: +0.1% per AGI

**Caps:**

* Crit Rate ≤ **100%** (total cap)
* Base Crit Rate ≤ **60%** (before items)
* Evasion ≤ **80%** (total cap)
* Base Evasion ≤ **40%** (before items)

---

## **END – Endurance**

*Your tank stat.*

**Affects:**

* **Max HP**: +12 HP per END (flat bonus)
* **Defense**: +0.4 per END

---

## **WIS – Wisdom**

*Makes you resist CC and improves defense.*

**Affects:**

* **Defense**: +0.4 per WIS
* **Tenacity**: +0.15% per WIS

**Caps:**

* Tenacity ≤ **80%** (total cap)
* Base Tenacity ≤ **40%** (before items)

---

# **Derived Stats (Complete List)**

## **Offense**

* **AD** (Attack Damage) = Physical damage output
  * Base: 5
  * Scaling: STR × 0.5
  
* **AP** (Ability Power) = Magic damage output
  * Base: 5
  * Scaling: INT × 0.5

* **Attack Speed** = Turn order priority (higher = faster)
  * Base: 10
  * Scaling: AGI × 1.0

* **Crit Rate** = Chance to deal critical hit (%)
  * Base: 5%
  * Scaling: AGI × 0.15%
  * Base Cap: 60% | Total Cap: 100%

* **Crit Damage** = Critical hit multiplier (%)
  * Base: 150%
  * **ITEM-ONLY** (no attribute scaling)

## **Defense**

* **HP** (Health Points) = Total health pool
  * Base: 100
  * Per Level: +8 HP
  * Scaling: END × 12

* **Defense** = Damage reduction
  * Base: 10
  * Per Level: +0.3
  * Scaling: (END × 0.4) + (WIS × 0.4)

* **Evasion** = Chance to dodge attacks (%)
  * Base: 2%
  * Per Level: +0.01%
  * Scaling: AGI × 0.1%
  * Base Cap: 40% | Total Cap: 80%

* **Tenacity** = Crowd Control duration reduction (%)
  * Base: 0%
  * Per Level: +0.02%
  * Scaling: WIS × 0.15%
  * Base Cap: 40% | Total Cap: 80%

## **Item-Only Stats**

These **cannot** be increased with attributes:

* **Lethality** = Flat armor penetration
  * **ITEM-ONLY**

* **Penetration** = Percentage armor penetration (%)
  * **ITEM-ONLY**
  * Cap: 100%

* **Lifesteal** = Heals based on damage dealt (%)
  * **ITEM-ONLY**

---

# **Soft Cap System**

After **300 points** in any attribute, efficiency drops to **50%**:

* **First 300 points:** 100% efficiency
* **After 300 points:** 50% efficiency

**Example:**
* 100 STR = +50 AD
* 300 STR = +150 AD
* 400 STR = +150 + (100 × 0.5) = +200 AD (not +200 AD)

---

# **Progression Summary**

## **Level System**
* Max Level: **1000**
* Points per Level: **5**
* Starting Bonus Points: **50** (character creation)
* Total Points at Lv.1000: **~4,995**

## **Recommended Build**
* Soft cap at 300 encourages **2-3 main stats**
* Example: 300 STR + 300 AGI + 300 END = 900 points
* Remaining 4,095 points for specialization

---

# **Quick Reference Table**

| Attribute | Primary Effect | Scaling | Secondary Effect | Scaling |
|-----------|----------------|---------|------------------|---------|
| **STR** | AD | +0.5 | — | — |
| **INT** | AP | +0.5 | — | — |
| **AGI** | Attack Speed | +1.0 | Crit Rate | +0.15% |
| **AGI** | Evasion | +0.1% | — | — |
| **END** | Max HP | +12 | Defense | +0.4 |
| **WIS** | Defense | +0.4 | Tenacity | +0.15% |

---

# **Ultra-Short Summary**

* **STR → AD** (damage)
* **INT → AP** (magic)
* **AGI → Attack Speed + Crit + Evasion** (speed & precision)
* **END → HP + Defense** (tankiness)
* **WIS → Defense + Tenacity** (resistance)

Everything else (Crit Damage, Lethality, Penetration, Lifesteal) comes from **items only**.

---