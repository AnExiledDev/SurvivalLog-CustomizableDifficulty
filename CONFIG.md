# Customizable Difficulty settings

Settings live in `BepInEx\config\com.dev.survivallog.customizabledifficulty.cfg`, created the first time the game starts with the mod. Change them in game on the Mod Manager's Mods screen, where they take effect at once, or edit the file while the game is closed. Delete the file to get the defaults back. Without Exiled's Toolkit installed, changes made on the Mods screen take effect at the next game start instead.

## Global

The global defaults, for every world that has not set its own value on the new-game screen, worlds started before the mod was installed included. With Exiled's Toolkit 0.17.0 or newer, each of these can also be set for the running world alone on the Mod Manager's Mods screen; the file keeps the global value. Leave a setting blank to follow the difficulty level picked for that world. A value outside the slider's limits is brought inside them.

| Setting | Default | What it does |
| --- | --- | --- |
| `StartingMoney` | blank | Starting money, as a multiplier. `0` to `10`. Paid at the start of a run, so a change during a run applies from the next restart. |
| `PrepHours` | blank | Hours added to the prep time (take hours away with a minus sign). `-9.5` to `38`. The game never goes under 30 minutes. A change during a run applies from the next restart. |
| `HungerSpeed` | blank | How fast hunger goes down, as a multiplier. `0` to `5`. At `0` you never get hungry. |
| `Morale` | blank | Points added to morale. `-100` to `100`. |
| `HealthRegen` | blank | How fast health comes back on its own, as a multiplier. `0` to `5`. |
| `HealthFromItems` | blank | Health gained from items, as a multiplier. `0` to `5`. |
| `ZombieDamage` | blank | Zombie damage, as a multiplier. `0` to `5`. |
| `HordeSize` | blank | How many zombies a horde has and how much health each has, as a multiplier. `0.05` to `5`. |
| `Crawlers` | blank | How many crawlers come, as a multiplier. `0.05` to `1`. |
| `HarsherWeather` | blank | The daily chance the weather turns harsher, from `-1` to `1`. `0.5` is a 50% chance; below 0 it is a chance the weather turns milder. |
| `ClearWeather` | blank | The daily chance bad weather turns clear, from `0` to `1`. |
| `ExplorationLoot` | blank | Loot in containers on expeditions, as a multiplier. `0` to `5`. |
| `GroundLoot` | blank | Loot lying on the ground, as a multiplier. `0` to `5`. |
| `ExtraMajorHordeWaves` | `Default` | `On` or `Off` for the extra major horde waves. `Default` follows Zombie Horde Intensity, which turns them on at its third and fourth levels. |

## New game

| Setting | Default | What it does |
| --- | --- | --- |
| `OpenFineTune` | `false` | Opens the Fine-tune panel as soon as the new-game difficulty screen opens. When off, the panel opens with its Fine-tune button. |
