# Traits

## Synopsis
Traits are the core component of in-run upgrades. A trait is a category of equippable things, (spells/equipment/consumables) that defines the types of upgrades that you can get in a run.

## Mechanics
- Each spell, equipment, item, (classified as **components** in this document) have a short list of "Traits". They may describe something about their attached component, but it may also describe their class or school of component.
- The player will collect a total of all of their described traits based on the build they've decided. This will define their TraitTable.
- The more a certain trait has been picked within the player's build, the higher level that trait will be and the greater its potency.
- Each component can have multiple levels of each trait. (Marked as "2 Frost", or "3 Defensive") Multiple levels of a trait will further increase its potency.
- When a player levels up during a run, they'll be given an option of three Trait Upgrades.
    - Trait Upgrades provide simple-to-complex in-run stat buffs and powers that tweak or enhance the player's build. The classic rogue-like drafting system.
    - The Trait Upgrade's availability and likelyhood are based on the level of that trait for the player. Players highly invested in a single trait will see its upgrades more often, and stronger upgrades from that trait will be available.
    - (Undecided:) Availablilty will likely be implemented in break points: Level 1 in a trait unlocks the commons, level 3 in a trait will unlock uncommons, level 6 unlocks rares, level 10 unlocks legendaries.
    - Trait Upgrade can have multiple levels. The same trait upgrade can be offered to the player multiple times, with its level increasing per time its chosen.

## Examples
- Some example traits:
    - Frost: components that deal frost damage or apply freezing or slowing
    - Flaming: components that deal fire damage or apply burning
    - Clobbering: components that apply stun
    - Finese: compoenents that are quick or dexterious
    - Sorcery: components that build upon the basics of spell casting.
    - Fighting: components that build upon the basics of weapon-based combat.
    - Hearty: components that build fortitude or constitution.
    - Defensive: components that generate block or defensive stats.
- Some example component-trait combos then:
    - Ice Blast: 2 Frost, Sorcery.
    - Fireball: 2 Flaming, Sorcery.
    - Arcane Bolt: 3 Sorcery.
    - Sword: 2 Fighting, Defensive.
    - Dagger: 2 Finese, 1 Fighting.
    - Shield: Clobbering, Defensive, Hearty.
- Example Trait Upgrade:
    - Brawn (Common Hearty) - Increases MaxHP by 5.
    - Magic Attunement (Uncommon Sorcery) - Increases Wizardry by 1.
    - Aftershock (Rare Clobbering) - Passive: stunning an enemy will deal 4 damage to all enemies.