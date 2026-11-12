# Customizable Difficulty settings

Settings live in `BepInEx\config\com.dev.survivallog.customizabledifficulty.cfg`, created the first time the game starts with the mod. Change them in game on the Mod Manager's Mods screen, where they take effect at once, or edit the file while the game is closed. Delete the file to get the defaults back.

## Global

The global defaults, for every world that has not set its own value on the new-game screen, worlds started before the mod was installed included. Each of these can also be set for the running world alone on the Mod Manager's Mods screen; the file keeps the global value. Leave a setting blank to follow the difficulty level picked for that world. A value outside the slider's limits is brought inside them.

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

## Presets

| Setting | Default | What it does |
| --- | --- | --- |
| `ShareCodes` | `true` | Shows a Copy code button on each of your presets and a box under Yours to paste a code into, so you can share presets as text. Copy code puts the preset on the clipboard as one line starting with `SLCD1-`. A pasted code is added to Yours under a free name and is not loaded. Off hides both. |

## Endless

Endless mode, pure endless and endless after the story alike. Every setting starts at what the game does. Like the Global values, each one can be set for one world alone, on the Fine-tune panel's Other mods tab (under Customizable Difficulty) or on the Mod Manager's Mods screen, and each one applies at once.

| Setting | Default | What it does |
| --- | --- | --- |
| `MapPointsFall` | `true` | Map areas fall as the threat level goes up. Turn it off and no more areas fall, the ones the game put off for later included. Areas that already fell stay fallen. Turn it back on and the areas of every threat level reached so far fall the next time the save loads. |
| `WaveCountGrowth` | `1` | How fast waves get bigger with each threat level. `1` is the game's pace, `0` keeps every wave about the size of threat level 1's, `2` grows twice as fast. `0` to `3`. Applies from the next wave. |
| `WaveHpGrowth` | `1` | How fast zombies get tougher with each threat level. `1` is the game's pace, `0` keeps threat level 1's health, `2` grows twice as fast. `0` to `3`. Applies from the next wave. |
| `Crises` | `true` | Crises start from threat level 4. Turn it off and no new crises start; one already under way runs its course. |
| `CrisesAtOnce` | `0` | How many crises can run at once. `0` follows the game: none before threat level 4, then 1, 2 from level 8 and 3 from level 12. `1` to `4` sets that number from threat level 4 on. |
| `DronePowerGrowth` | `1` | How fast a drone trade trip's power cost grows with the threat level, in pure endless only. `1` is the game's pace (up to 1.8 times the power, back to normal from threat level 21), `0` keeps the normal cost. `0` to `3`. |

Crisis waves keep their own size and health whatever these say. The six difficulty levels still apply on top: a pure endless world has none of its own, so it plays at the game's second level of each, with your global defaults on top.
