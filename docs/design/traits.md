# Traits

## Vocabulary
- Spells/Equipment/Consumables are classified as Traitable Components, or **TC** for short, in this document.

## Synopsis
Traits are the core component of in-run upgrades. They represent a category of TC that corresponds to the types of upgrades that you see in a run. This game is drafting focused (the player chooses what TC they enter the game with), therefore the player is choosing their "deck" of upgrade options they'll get to choose from.

There may be other benefits to reaching certain levels of a specific Trait, such as starting stat bonuses, but that will be defined later.

## Mechanics
- Each TC has a short list of "Traits". They may describe something about their attached TC, but it may also describe their class or school of TC.
- The player will collect a total of all of their described traits based on the build they've decided. This will define their TraitTable.
- The more a certain trait has been picked within the player's build, the higher level that trait will be and the greater its potency.
- Each TC can have multiple levels of each trait. (Marked as "2 Frost", or "3 Defensive") Multiple levels of a trait will further increase its potency.
- When a player levels up during a run, they'll be given an option of three Trait Upgrades.
    - Trait Upgrades provide simple-to-complex in-run stat buffs and powers that tweak or enhance the player's build. The classic rogue-like drafting system.
    - The Trait Upgrade's availability and likelihood are based on the level of that trait for the player. Players highly invested in a single trait will see its upgrades more often, and stronger upgrades from that trait will be available.
    - (Undecided:) Availability will likely be implemented in break points: Level 1 in a trait unlocks the commons, level 3 in a trait will unlock uncommons, level 6 unlocks rares, level 10 unlocks legendaries.
    - Trait Upgrade can have multiple levels. The same trait upgrade can be offered to the player multiple times, with its level increasing per time its chosen.

## Examples
- Some example traits:
    - Frost: TCs that deal frost damage or apply freezing or slowing
    - Flaming: TCs that deal fire damage or apply burning
    - Clobbering: TCs that apply stun
    - Finesse: TCs that are quick or dexterous
    - Sorcery: TCs that build upon the basics of spell casting.
    - Fighting: TCs that build upon the basics of weapon-based combat.
    - Hearty: TCs that build fortitude or constitution.
    - Defensive: TCs that generate block or defensive stats.
- Some example TC-trait combos then:
    - Ice Blast: 2 Frost, Sorcery.
    - Fireball: 2 Flaming, Sorcery.
    - Arcane Bolt: 3 Sorcery.
    - Sword: 2 Fighting, Defensive.
    - Dagger: 2 Finesse, 1 Fighting.
    - Shield: Clobbering, Defensive, Hearty.
- Example Trait Upgrade:
    - Brawn (Common Hearty) - Increases MaxHP by 5.
    - Magic Attunement (Uncommon Sorcery) - Increases Wizardry by 1.
    - Aftershock (Rare Clobbering) - Passive: stunning an enemy will deal 4 damage to all enemies.

## Rulings
Not final design, but code should be written to support these.
- A trait listed without a number counts as 1. A trait's level in the TraitTable is the sum across all of the player's TCs.
- The TraitTable can change during a run (gaining or losing TCs), and a TC's trait counts can scale with its level. Locking the table may turn out to be the better design, but code should handle both.
- Consumables brought into a run count toward traits (they can be restored). One-off consumables found during a run do not.
- Trait level can scale the effect of that trait's upgrades, not only their availability.
- Offer weighting:
    - Higher trait levels make that trait's upgrades more likely, but never guaranteed (10 Sorcery vs. 1 in everything else still shows non-Sorcery upgrades).
    - The weighting formula is undecided and should be easy to customize.
    - The same Trait Upgrade never appears more than once in a single offer.
- Duo-trait upgrades exist. One is only available when the player meets its rarity break point in *both* traits.
- Trait Upgrades have max ranks (`MaxRanks`: how many times the upgrade can be taken, 0 for unlimited), and each defines its own per-level scaling.
    - Upgrades follow the shared [level rulings](combat-design.md#levels): taken once is internal level 0, shown as level 1, so the profile's base value is the first-rank effect.

## Out of scope for now
- Triggered passives (e.g. Aftershock). Start with stat-buff upgrades.
- Where player XP and level-ups come from.
- Starting stat bonuses from trait levels.

## Implementation notes
- Upgrade effects (`UpgradeEffect`) are their own system and don't know about traits, so other kinds of upgrade can reuse them. A Trait Upgrade is a list of them.
- An upgrade's level scales its effects through its `ParameterProfile`, with the level fed in as `ItemLevel`, the same way spell and equipment levels scale actions.
- An effect has two hooks:
    - `ApplyStats` runs every time the player's stats are built (e.g. +5 Max Health), so it must give the same result each time.
    - `OnGained` runs once each time the upgrade is gained, when first taken and on each level up (e.g. level up a random spell).
    - Gaining goes through `TraitUpgradeGranter.Grant`, which throws if the upgrade is already at its max ranks.
