# Chrono Digger

### Commands

Play the game CLI-version:
```bash
cd Dotnet
dotnet run --project Cli                                          # pick an encounter from a menu
dotnet run --project Cli -- --encounter ZombieAndShaman --seed 7  # replay a specific fight
```
Options:
```bash
--action-delay <ms>
--tick-delay <ms>
```

Test the game:
```bash
cd Dotnet
dotnet test
```