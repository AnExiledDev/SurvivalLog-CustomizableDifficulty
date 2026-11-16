# Customizable Difficulty settings

Settings live in `BepInEx\config\com.dev.survivallog.customizabledifficulty.cfg`, created the first time the game starts with the mod. Change them in game on the Mod Manager's Mods screen, where they take effect at once, or edit the file while the game is closed. Delete the file to get the defaults back.

## Global

The global defaults apply to every world that has no value of its own from the new-game screen, including worlds started before the mod was installed. Each of these can also be set for the running world alone on the Mod Manager's Mods screen, and the file keeps the global value. Leave a setting blank to follow the difficulty level picked for that world. A value outside the slider's limits is moved to the nearest limit.

| Setting | Default | What it does |
| --- | --- | --- |
| `StartingMoney` | blank | Starting money, as a multiplier. `0` to `10`. Paid at the start of a run, so a change during a run applies from the next restart. |
| `PrepHours` | blank | Hours added to the prep time (take hours away with a minus sign). `-9.5` to `38`. The total never goes under 30 minutes. A change during a run applies from the next restart. |
| `HungerSpeed` | blank | How fast hunger goes down, as a multiplier. `0` to `5`. At `0` you never get hungry. |
| `Morale` | blank | Points added to morale. `-100` to `100`. |
| `HealthRegen` | blank | How fast health comes back on its own, as a multiplier. `0` to `5`. |
| `HealthFromItems` | blank | Health gained from items, as a multiplier. `0` to `5`. |
| `ZombieDamage` | blank | Zombie damage, as a multiplier. `0` to `5`. |
| `HordeSize` | blank | How many zombies a horde has and how much health each has, as a multiplier. `0.05` to `5`. |
| `Crawlers` | blank | How many crawlers come, as a multiplier. `0.05` to `1`. |
| `HarsherWeather` | blank | The daily chance the weather turns harsher, from `-1` to `1`. `0.5` is a 50% chance. Below 0 it is a chance the weather turns milder. |
| `ClearWeather` | blank | The daily chance bad weather clears up, from `0` to `1`. |
| `ExplorationLoot` | blank | Loot in containers on expeditions, as a multiplier. `0` to `5`. |
| `GroundLoot` | blank | Loot lying on the ground, as a multiplier. `0` to `5`. |
| `ExtraMajorHordeWaves` | `Default` | `On` or `Off` for the extra major horde waves. `Default` follows Zombie Horde Intensity, which turns them on at its third and fourth levels. |

## New game

| Setting | Default | What it does |
| --- | --- | --- |
| `OpenFineTune` | `false` | Opens the Fine-tune panel as soon as the new-game difficulty screen opens. When it's off, press the Fine-tune button to open the panel. |

## In game

| Setting | Default | What it does |
| --- | --- | --- |
| `DifficultyTab` | `true` | Adds a Difficulty tab to this mod's page on the Mod Manager's Mods screen while you play a world, so you can change its levels and values without leaving the game. Changes apply at once and are saved with the world. Starting money and Prep Time apply from the next restart. The tab doesn't show in the tutorial or in challenges. Turn it off to hide the tab. |

## Presets

| Setting | Default | What it does |
| --- | --- | --- |
| `ShareCodes` | `true` | Shows a Copy code button on each of your presets and a box under Yours to paste a code into, so you can share presets as text. Copy code puts the preset on the clipboard as one line starting with `SLCD1-`. A pasted code is added to Yours without being loaded, with a number after its name if that name is already taken. Turn it off to hide the button and the box. |

## Endless

These work in pure endless and in endless after the story. Every setting starts at what the game does. Like the Global values, each one can be set for one world alone, on the Fine-tune panel's Other mods tab (under Customizable Difficulty) or on the Mod Manager's Mods screen, and each one applies while you play.

| Setting | Default | What it does |
| --- | --- | --- |
| `MapPointsFall` | `true` | Map areas fall as the threat level goes up. Turn it off and no more areas fall, including areas the game had left to fall later. Areas that already fell stay fallen. Turn it back on and the areas of every threat level reached so far fall the next time the save loads. |
| `WaveCountGrowth` | `1` | How fast waves get bigger with each threat level. `1` is the game's pace, `0` keeps every wave about the size of threat level 1's, `2` grows twice as fast. `0` to `3`. Applies from the next wave. |
| `WaveHpGrowth` | `1` | How fast zombies get tougher with each threat level. `1` is the game's pace, `0` keeps zombies at threat level 1's health, `2` grows twice as fast. `0` to `3`. Applies from the next wave. |
| `Crises` | `true` | Crises start from threat level 4. Turn it off and no new crises start. A crisis already under way still runs to its end. |
| `CrisesAtOnce` | `0` | How many crises can run at once. `0` follows the game: none before threat level 4, then 1, 2 from level 8 and 3 from level 12. `1` to `4` sets that number from threat level 4 on. |
| `DronePowerGrowth` | `1` | How fast a drone trade trip's power cost grows with the threat level, in pure endless only. `1` is the game's pace (up to 1.8 times the power, back to normal from threat level 21), `0` keeps the normal cost. `0` to `3`. Applies from the next trip. |

These settings don't change the size or health of crisis waves. The six difficulty levels still apply on top. A pure endless world has no difficulty levels of its own, so it plays at the second level of each, with your global defaults on top.
