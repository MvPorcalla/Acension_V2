I’m making a simple, UI-driven game with turn-based combat, crafting minigames, an inventory system and bag system and NPC dialogue features and many more.

This is a portrait-mode, mobile-first 2D turn-based RPG built in Unity (C#).
Combat is 1 vs multiple enemies per room (5–20). Turn order is determined by
Attack Speed. Skills have per-turn cooldowns and define their maximum number
of selectable targets.

The skill system is equipment-driven: equipped weapons determine which skills
can be used (e.g., sword weapons unlock sword-only skills). Skills unlock via
level and stat requirements rather than classes. Core stats (STR, AGI, END, WIS)
are fully respeccable. Gear has rarity tiers.

Theme is fantasy isekai. UI is tap-based (no drag-and-drop).

- I’m using Unity’s additive scene loading to layer multiple scenes—like persistent UI and the game world—so they coexist without unloading each other.

---