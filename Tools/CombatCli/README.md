# Combat CLI

A headless REPL for playing combat without Unity. Run it from the repo root with `dotnet run --project Dotnet/Cli -- --seed 1` (see `--help`).

Its current simplifications of `docs/design/combat-design.md`:
- Enemies stand at fixed rows and never move. Range checks (row distance) still apply.
- The fight ends when one whole side is dead. Dead actors stay listed, marked `[DEAD]`.
- Pauses: a short one after each action resolves and a longer one between ticks that don't need player input. Both can be tuned with `--action-delay` and `--tick-delay`, and both are off when input is piped.
