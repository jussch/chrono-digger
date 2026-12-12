# Chrono Digger Combat

Chrono Digger's combat is a "turn-based" environment, revolving around the concept and theme of time.

**Reading this doc.** Each system has two parts:
- **Intent**: Justin's design, the plain bullets right under a heading. Treat it as fixed: don't reword it, and ask before changing it.
- **Rulings**: decisions made with Justin while building the system: edge cases, exact timing, how the code resolves something intent leaves open. A ruling's **Why** records a rejected alternative, so it doesn't come up again.

If a ruling and intent disagree, intent wins: point it out and ask. New rulings go under the system they belong to. Update an existing ruling instead of adding a near-duplicate.

## Premise

- Time only moves when you do. Enemies are paused in time until the player queues an action. Time then runs, tick by tick, until the player's queued action completes, and stops again when the player needs to choose their next action.
- (Nearly) Every action takes time. Casting a fireball will literally "cost" 3 time (a windup of 3). During which enemies will use that "spent" time to act against you.

## Systems

### Ticks and intents

- Every actor, enemies included, chooses its next action between ticks, the same way the player does.
- When time ticks down, every actor is pinged, with priority given to the player. For example, if both a player's fireball and a zombie's claw is going to fire on the next tick, the player's fireball will act first and resolve before the zombie's claw action does. Order among the other actors doesn't matter for now, but it could later.
- Once an action fires, it goes on cooldown before it can be used again.
- An action can have a windup of 0. It resolves instantly, and the player is prompted for another action before any tick resolves. Whether any actions actually use this will be decided while prototyping.

**Rulings**
- 0-windup actions are for the player only. Enemies are not expected to have them, and the code treats one as a mistake.
- Cooldowns count down by 1 every tick, whatever the actor is doing (including winding up another action). An action with Cooldown 2 that fires on tick T can be chosen again once tick T+2 has resolved.
- An idle actor is asked again before every tick, so an enemy with nothing usable stays idle and tries again later.
- A player with no usable action (everything on cooldown, unaffordable, out of range, or blocked by an ailment) isn't prompted: they wait automatically and time keeps running until something becomes usable.

### Death

**Rulings**
- A dead actor no longer acts. Its pending intent is cancelled the moment it dies (the zombie killed by the fireball never claws).
- Time stops passing for a dead actor: no regen, cooldowns or status effects.
- A dead actor can't be targeted. An action aimed at an actor who dies before it fires fizzles.
- Dead actors stay in the combat data, because they'll be lootable later.

### Grid

- Combat is played on a 3d grid with the player living outside the grid as a window, peering in.
- The player is likely a part of the grid in code for simplicity, but the player will not experience themselves as a part of the grid.
- The player never moves. They are always peering into the room and interacting with it from their stationary place.
- Enemies DO move. Melee enemies will attempt to close the gap and move towards the player.
- Enemies have a height and can fly.
- Actions will typically target areas of rows/columns. Some actions will target actor's directly.
- Arenas will typically include obstacles and other interactable objects.

### Action speed

- The ActionSpeed stat (100% by default) scales how fast intents wind up. Slowed lowers it.

**Rulings**
- Each tick an intent gains ActionSpeed% of a tick of progress, and each whole tick of progress removes 1 from its remaining windup. At 50%, a windup of 2 takes 4 ticks; at 200% it takes 1.
- Progress belongs to the intent: leftover partial progress is lost when it fires, so each use of an action takes the same time.
- At 0% or below an intent makes no progress.
- ActionSpeed doesn't affect 0-windup actions, cooldowns or status durations.

### Durations

Shared by temporary values and status effects (Tick countdown).

**Rulings**
- A duration of N means active for the N ticks after the one it was applied in.
- The remaining count goes down by 1 at the start of each tick, and anything at 0 is removed at the end of that tick. So it stays active for the whole tick in which it reaches 0.
- Between ticks, the number shown is exactly how many more ticks it will be active. During a tick it reads one lower, so on its last tick it shows 0.
- Applying mid-tick doesn't cost a tick: applying 5 during tick T means active for ticks T+1 through T+5 (as well as the rest of T).
- Adding stacks or refreshing works the same way: the new count is how many ticks it lasts after the current one.

### Temporary values

- Any actor state value (health, mana, block, stamina) can have timed temporary amounts on top of its base.

**Rulings**
- The value an actor reports is base + temporary. The base stays tracked separately.
- Losses (damage, block absorbing a hit, action costs) spend temporary amounts first, soonest-expiring first, then base.
- Each temporary amount expires following [Durations](#durations).
- Max Health and Max Mana cap the total, so temporary health or mana only fills what's missing. Healing can't push the total past max either.

### Status effects

- A status has stacks, an expiry, and optionally a cycle.
- Stacks are the status's intensity. They can scale its stat modifiers and feed its cycle effects (e.g. Burning's damage per hit equals its stacks).
- Example: Burning cycles every 3 ticks and expires after 3 cycles, dealing its stacks as damage each cycle.

**Rulings**
- Applying a status the actor already has adds the new stacks to it and refreshes its duration.
- A status can cap its stacks. When stacks change, stat modifiers scaled by stacks change with them.
- A cycle fires every CycleTime ticks. Each cycle applies the status's cycle effects, then removes CycleStacksLost stacks (never below 0). A status with no cycle never fires one.
- Expiry decides what ends a status and what its base time counts:
    - Time: ends after its base time in ticks.
    - MaxCycles: ends after its base time in cycles, so it's guaranteed that many cycles.
    - NoStacks: ends when its stacks reach 0.
    - Never: doesn't end on its own.
- Refreshing resets the remaining ticks or cycles to the base time. It sets them, it doesn't add to them, and it doesn't reset the cycle timer, so reapplying never delays the next cycle.
    - Example: an enemy with Burning 5 and one cycle left that gains another 5 Burning takes 3 more hits of 10 damage, on the same cycle timing as before.
- Stacks used as time (Vulnerable, Weak, ailments) is a 1-tick cycle that loses 1 stack, with NoStacks expiry.
- Countdown decides when a status counts down (its time, cycles and cycle stack loss) and when it is removed:
    - Tick (the default, e.g. Vulnerable, Weak, Burning): follows [Durations](#durations). It counts down at the start of each tick and is removed at the end of the tick it runs out.
    - ActorTurn (ailments and Slowed): takes effect immediately, counts down at the end of each of its actor's turns, and is removed right then. N stacks cover the actor's next N turns, whatever the turn order: a player's Dazed 1 on an enemy whose turn hasn't come yet in this tick costs that turn (so it can interrupt an action about to fire), and an enemy's Dazed 1 on a player who already acted costs the player's next turn.
    - **Why:** under Tick, a status applied mid-tick also affects the rest of that tick. For stat statuses that's harmless, but for behaviour it meant the player's Dazed 1 cost an enemy two turns while an enemy's Dazed 1 cost the player one.

### Ailments

- Status effects can apply a range of ailments that change actor behavior. This is a working list of the effects Justin is shooting for:

| Ailment  | Intent | Flags (ruling) |
|----------|--------|----------------|
| Dazed    | No intent progress. | HaltIntent |
| Frozen   | No intent progress, cooldown progress or regen progress. | HaltIntent + HaltCooldowns + HaltRegen |
| Stunned  | Intent cleared and no intent progress. | BlockAll |
| Severed  | No cooldown progress. | HaltCooldowns |
| Blinded  | Inability to use actor-targeted actions. Clear current intent if single-targeted. Might have a range limit instead of ALL actor-targeted actions. | BlockActorTargeted (no range limit for now) |
| Silenced | Inability to use spell actions. Clear current intent if spell. | BlockSpells |
| Disarmed | Inability to use equipment actions. Clear current intent if equipment. | BlockEquipment |
| Slowed   | Windups take longer. | None: an ActionSpeed penalty |

**Rulings**
- An ailment is a status effect carrying one or more behaviour flags. A status effect can combine any of them with stat modifiers.
    - HaltIntent: the current intent's windup doesn't progress.
    - HaltCooldowns: action cooldowns don't progress.
    - HaltRegen: the health and mana regen cycles pause.
    - BlockAll, BlockSpells, BlockEquipment, BlockActorTargeted: matching actions can't be declared. Spells and equipment are an action's category; actor-targeted means the action picks a single actor.
- When a block is applied, a current intent it matches is cleared. Its costs aren't refunded and no cooldown starts.
- Ailments use stacks as time, like Vulnerable and Weak, with ActorTurn countdown. Applying more adds stacks.
- Status durations keep counting down under every ailment, so a Frozen actor still thaws.
- HaltRegen still pauses that tick's regen when its last stack is used up during the actor's turn.
- Stunned 1 applied before the target's turn clears its intent and costs that turn. The target can declare again at the end of the tick.

### Combat logs

**Rulings**
- Actors report what happens to them as typed logs, so displays (the CLI now, Unity later) can show it without diffing state. The engine relays every actor's logs from one place.
- Damage: reported after resistances and block, with the amount block absorbed, the health lost, whether it killed, and the damage info. The damage info names the actor who dealt it and the effect source (the action or status effect that dealt it).
- Regen: health or mana gained from a regen cycle, after the max cap. Nothing is reported when nothing is gained.
- Status effect cycled: a cycle fired that has cycle effects, reported before those effects resolve. A status with no cycle effects (e.g. stacks used as time) doesn't report its cycles.
- Status effect expired: reported when the status is removed: at the end of the tick it ran out (Tick countdown), or at the end of the actor's turn (ActorTurn countdown).
- Logs from the start of a tick (cycles and their damage) come after the tick has started, so they belong to the new tick.

### Levels

Spells, equipment, enemies and trait upgrades each have a level, fed into their profiles as `ItemLevel`.

**Rulings**
- Level 0 is the base. Everything starts at level 0, and leveling up only adds growth on top.
- Profiles carry their own base value: `ParameterProfile` entries have a base value, and `StatModifierProfile` entries have a base modifier. Level-scaled modifiers are folded into that base, so "+2 Wizardry, +2 per level" gives +2 at level 0.
    - **Why:** Starting at level 1 and scaling by `(Level - 1)`, or scaling stat modifiers by `(Level + 1)`, were both rejected. The offset would be hidden in the math, and `StatModifierProfile` also scales by other item stats (e.g. `Variance`), which an offset would distort.
- Players see `Level + 1` (`DisplayLevel`), so the base reads as level 1. Only display code adds the 1.

## Visual

While visuals will get more fleshed out as we implement Unity, here are some mechanical details of how the visual plays out:
- The game is played in first person. Enemies will face the player's camera.
- Despite everything "technically" happening at once, actors and their actions resolve one at a time, with short pauses between resolutions for player visual clarity.
- Once a single time tick resolves, the engine checks if it requires player input (when they don't have an action intent that is currently firing). If not, instead it has a longer pause and the next tick starts.
- (Unity) all actions (the player's spell bar and enemy intents) will display little pips to represent how much time is left for that action to fire.

## Headless Environment

While the code exists outside of a Unity environment, I consider this project headless. I will want to write a CLI prototype for this combat that has some of these systems slightly simplified to test the non-visual flow.

Most notably, while headless, the 3d grid is hard to represent. So while I don't want to ignore this part of the code, we can also save its full implementation for the Unity integration.

The CLI's current simplifications are listed in `Tools/CombatCli/README.md`.

## Dictionary

This will be fleshed out as I find words to describe the game.
- Time Tick: One unit of time played out in the world. A tick is a "turn".
- Frame: The usual game term for a single rendered frame. Many frames can pass during one tick, and ticks don't advance with frames.
- Action: Something an actor can do, such as a spell or a claw attack.
- Intent: An action an actor has chosen and queued, counting down to fire.
- Windup: How many ticks an intent takes to play out before it fires.
- Cooldown: How many ticks after firing before an action can be used again.
- Temporary value: A timed amount added on top of a state value's base, spent before the base and lost when it expires.
- Stack: One unit of a status effect's intensity. Some statuses also spend stacks as their timer.
- Cycle: A status effect's repeating trigger, firing every few ticks to apply its effects and shed stacks.
- Ailment: A status effect that changes what an actor can do (halts progress or blocks actions), rather than only its stats.
- Action speed: How fast an actor's intents wind up, as a percentage of normal.

## Open Questions

- Resolution order beyond "player first". It doesn't matter yet, but it could later.
- Multiplayer is a possibility, not a certainty. The code allows more than one player, but the design assumes one.
- Whether dead actors stay actors or become objects once looting exists.

## Looking forward

When getting later into this prototype, the combat engine will probably be renamed to something more general. The game actually has two separate modes with sub-phases:
- Base-Building Mode
    - The player uses their resources to build and research new tools, maps, and other fun things. Time progresses in here only as much as the player earns in the Exploration Mode.
- Exploration Mode
    - The player is "dungeon delving", clearing rooms one by one with a limited amount of time.
    - Often these rooms will include combat encounters, but they will also include interactable objects like chests or other goodies.
    - Time-as-a-resource is always at play, whether actively fighting or not. Opening chests takes time. Looting monsters takes time.
    - When the player is done with a room they'll "spend time" moving to another room via a map, akin to Slay the Spire, and the process continues.
    - Exploration ends when either the final boss is slain, the player runs out of time, or the player dies.

When time starts mattering outside combat, Ticks and Durations will likely move into their own `time.md` that combat and exploration both reference.
