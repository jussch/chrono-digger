# Chrono Digger Combat

Chrono Digger's combat is a "turn-based" environment, revolving around the concept and theme of time.

## Mechanics

The mechanical premise is that: 
- Time only moves when you do. Enemies are paused in time until the player queues an action. Time then runs, tick by tick, until the player's queued action completes, and stops again when the player needs to choose their next action.
- (Nearly) Every action takes time. Casting a fireball will literally "cost" 3 time (a windup of 3). During which enemies will use that "spent" time to act against you.
- An action can have a windup of 0. It resolves instantly, and the player is prompted for another action before any tick resolves. Whether any actions actually use this will be decided while prototyping. This is for the player only: enemies are not expected to have 0-windup actions, and the code treats one as a mistake.
- Once an action fires, it goes on cooldown before it can be used again.
    - Cooldowns count down by 1 every tick, whatever the actor is doing (including winding up another action). An action with Cooldown 2 that fires on tick T can be chosen again once tick T+2 has resolved.
- When time ticks down, every actor is pinged, with priority given to the player. For example, if both a player's fireball and a zombie's claw is going to fire on the next tick, the player's fireball will act first and resolve before the zombie's claw action does. Order among the other actors doesn't matter for now, but it could later.
- Every actor, enemies included, chooses its next action between ticks, the same way the player does.
- A dead actor no longer acts. Its pending intent is cancelled the moment it dies (the zombie killed by the fireball never claws), time stops passing for it (no regen, cooldowns or status effects), and it can't be targeted. An action aimed at an actor who dies before it fires fizzles.
    - Dead actors stay in the combat data, because they'll be lootable later. Whether they stay actors or become objects is undecided.
    - An idle actor is asked again before every tick, so an enemy with nothing usable stays idle and tries again later.
    - A player with no usable action (everything on cooldown, unaffordable, or out of range) isn't prompted: they wait automatically and time keeps running until something becomes usable.
- Combat is played on a 3d grid with the player living outside the grid as a window, peering in.
    - The player is likely a part of the grid in code for simplicity, but the player will not experience themselves as a part of the grid.
    - The player never moves. They are always peering into the room and interacting with it from their stationary place.
    - Enemies DO move. Melee enemies will attempt to close the gap and move towards the player.
    - Enemies have a height and can fly.
    - Actions will typically target areas of rows/columns. Some actions will target actor's directly.
    - Arenas will typically include obstacles and other interactable objects.
- Temporary values: any actor state value (health, mana, block, stamina) can have timed temporary amounts on top of its base.
    - The value an actor reports is base + temporary. The base stays tracked separately.
    - Losses (damage, block absorbing a hit, action costs) spend temporary amounts first, soonest-expiring first, then base.
    - Each temporary amount expires after its time runs out, counting down 1 per tick like cooldowns.
    - Max Health and Max Mana cap the total, so temporary health or mana only fills what's missing. Healing can't push the total past max either.
- Durations: temporary values and status effects (time-based, or stacks used as time) share one rule. A duration of N means active for the N ticks after the one it was applied in.
    - The remaining count goes down by 1 at the start of each tick, and anything at 0 is removed at the end of that tick. So it stays active for the whole tick in which it reaches 0.
    - Between ticks, the number shown is exactly how many more ticks it will be active. During a tick it reads one lower, so on its last tick it shows 0.
    - Applying mid-tick doesn't cost a tick: applying 5 during tick T means active for ticks T+1 through T+5 (as well as the rest of T).
    - Adding stacks or refreshing works the same way: the new count is how many ticks it lasts after the current one.

## Visual

While visuals will get more fleshed out as we implement Unity, here are some mechanical details of how the visual plays out:
- The game is played in first person. Enemies will face the player's camera.
- Despite everything "technically" happening at once, actors and their actions resolve one at a time, with short pauses between resolutions for player visual clarity.
- Once a single time tick resolves, the engine checks if it requires player input (when they don't have an action intent that is currently firing). If not, instead it has a longer pause and the next tick starts.
- (Unity) all actions (the player's spell bar and enemy intents) will display little pips to represent how much time is left for that action to fire.

## Dictionary

This will be fleshed out as I find words to describe the game.
- Time Tick: One unit of time played out in the world. A tick is a "turn".
- Frame: The usual game term for a single rendered frame. Many frames can pass during one tick, and ticks don't advance with frames.
- Action: Something an actor can do, such as a spell or a claw attack.
- Intent: An action an actor has chosen and queued, counting down to fire.
- Windup: How many ticks an intent takes to play out before it fires.
- Cooldown: How many ticks after firing before an action can be used again.
- Temporary value: A timed amount added on top of a state value's base, spent before the base and lost when it expires.

## Open Questions

- Resolution order beyond "player first". It doesn't matter yet, but it could later.
- Multiplayer is a possibility, not a certainty. The code allows more than one player, but the design assumes one.

## Headless Environment

While the code exists outside of a Unity environment, I consider this project headless. I will want to write a CLI prototype for this combat that has some of these systems slightly simplified to test the non-visual flow.

Most notably, while headless, the 3d grid is hard to represent. So while I don't want to ignore this part of the code, we can also save its full implementation for the Unity integration.

The CLI lives in `Tools/CombatCli/` (run with `dotnet run --project Dotnet/Cli`). Its current simplifications:
- Enemies stand at fixed rows and never move. Range checks (row distance) still apply.
- The fight ends when one whole side is dead. Dead actors stay listed, marked `[DEAD]`.
- Pauses: a short one after each action resolves and a longer one between ticks that don't need player input. Both can be tuned with `--action-delay` and `--tick-delay`, and both are off when input is piped.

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