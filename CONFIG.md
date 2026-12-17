# Customizable Difficulty settings

The settings file is `BepInEx\config\com.dev.survivallog.customizabledifficulty.cfg`. It's made the first time you start the game with the mod. Change settings in game on Mod Manager's Mods screen, where they take effect right away, or edit the file while the game is closed. Delete the file to get the defaults back.

## Global

These apply to every world that doesn't have its own values from the new-game screen, including worlds you started before installing the mod. On Mod Manager's Mods screen you can also set each one for just the world you're playing, and the file keeps the global value. Leave a setting blank to use the difficulty level you picked for that world. A value past a slider's limit is set to the limit.

The settings from `SeedChance` to `DefensePower` belong to Self-Production, Prices and Power Load. Only the Struggling Survivor page picks a level for those, so on every other page a blank one is `1` (`0` for `DishQuality`). They take effect right away, and don't change anything in the tutorial or challenges.

| Setting | Default | What it does |
| --- | --- | --- |
| `StartingMoney` | blank | Starting money, as a multiplier. `0` to `10`. You get it when a run starts, so a change during a run takes effect after your next restart. |
| `PrepHours` | blank | Hours added to prep time. Use a minus sign to take hours away. `-9.5` to `38`. Prep time never goes below 30 minutes. A change during a run takes effect after your next restart. |
| `HungerSpeed` | blank | How fast you get hungry, as a multiplier. `0` to `5`. At `0` you never get hungry. |
| `Morale` | blank | Points added to morale. `-100` to `100`. |
| `HealthRegen` | blank | How fast health comes back on its own, as a multiplier. `0` to `5`. |
| `HealthFromItems` | blank | Health from items, as a multiplier. `0` to `5`. |
| `ZombieDamage` | blank | Zombie damage, as a multiplier. `0` to `5`. |
| `HordeSize` | blank | How many zombies a horde has and how much health each one has, as a multiplier. `0.05` to `5`. |
| `Crawlers` | blank | How many crawlers come, as a multiplier. `0.05` to `1`. |
| `HarsherWeather` | blank | The daily chance the weather gets harsher, from `-1` to `1`. `0.5` is a 50% chance. Below 0 it's a chance the weather gets milder. |
| `ClearWeather` | blank | The daily chance bad weather clears up, from `0` to `1`. |
| `ExplorationLoot` | blank | Loot in containers on expeditions, as a multiplier. `0` to `5`. |
| `GroundLoot` | blank | Loot on the ground, as a multiplier. `0` to `5`. |
| `SeedChance` | blank | The chance to get seeds when you harvest, as a multiplier. `0.05` to `5`. |
| `GrowthTime` | blank | How long crops take to grow, as a multiplier. `0.05` to `5`. |
| `TrapCatch` | blank | How likely a trap is to catch prey instead of nothing, as a multiplier. `0.05` to `5`. |
| `TrapInterval` | blank | Time between trap catches, as a multiplier. `0.05` to `5`. |
| `CookTime` | blank | How long cooking takes, as a multiplier. `0.05` to `5`. |
| `DishQuality` | blank | Points added to the quality of every dish you cook. `-100` to `100`. Quality stays between 0 and 100. |
| `TradeValue` | blank | Price of goods on trading post shelves, as a multiplier. `0.05` to `5`. |
| `TradeDiscount` | blank | Discounts trading posts give, as a multiplier. `0` to `5`. At `0` they give none. |
| `Restock` | blank | How many goods trading post shelves restock, as a multiplier. `0` to `5`. At `0` they never restock. |
| `PlanCost` | blank | Planning Points that furniture plans, survival plans and new furniture slots cost, as a multiplier. `0` to `5`. At `0` they're free. |
| `HomePower` | blank | Power use of furniture other than defenses, as a multiplier. `0.05` to `5`. |
| `DefensePower` | blank | Power use of defenses, as a multiplier. `0.05` to `5`. |
| `ExtraMajorHordeWaves` | `Default` | `On` or `Off` for the extra major horde waves. With `Default` you get them at Zombie Horde Intensity's third and fourth levels. |

## New game

| Setting | Default | What it does |
| --- | --- | --- |
| `OpenFineTune` | `false` | Opens the Fine-tune panel as soon as the new-game difficulty screen opens. When it's off, press Fine-tune to open the panel. |
| `EndlessScreen` | `true` | Shows the difficulty screen when you start a new pure endless world, like a new story game. Turn it off to start pure endless the way the game does, with no difficulty levels picked. |

## In game

| Setting | Default | What it does |
| --- | --- | --- |
| `DifficultyTab` | `true` | Adds a Difficulty tab to this mod's page on Mod Manager's Mods screen while you play, so you can change the world's levels and values without leaving the game. Changes take effect right away and are saved with the world. Starting money and prep time changes take effect after your next restart. The tab doesn't show in the tutorial or challenges. Turn it off to hide the tab. |

## Presets

| Setting | Default | What it does |
| --- | --- | --- |
| `ShareCodes` | `true` | Shows a Copy code button on each of your presets and a Paste code box under Yours, so you can share presets as text. A code is one line starting with `SLCD1-`. A pasted code is added to Yours but not loaded. If the name is taken, it gets a number after it. Turn it off to hide the button and the box. |

## Endless

These work in pure endless and in endless after the story. They all start at the normal game values. Each one can also be set for just one world, on the Fine-tune panel's Other mods tab under Customizable Difficulty or on Mod Manager's Mods screen. You can change them while you play.

| Setting | Default | What it does |
| --- | --- | --- |
| `MapPointsFall` | `true` | Map areas fall as the threat level goes up. Turn it off and no more areas fall. Areas that already fell stay fallen. If you turn it back on, the areas for every threat level you've reached fall the next time the save loads. |
| `WaveCountGrowth` | `1` | How fast waves get bigger with each threat level. `1` is normal, `0` keeps waves about the size they are at threat level 1, `2` is twice as fast. `0` to `3`. Takes effect from the next wave. |
| `WaveHpGrowth` | `1` | How fast zombies get tougher with each threat level. `1` is normal, `0` keeps zombie health as it is at threat level 1, `2` is twice as fast. `0` to `3`. Takes effect from the next wave. |
| `Crises` | `true` | Crises start at threat level 4. Turn it off and no new crises start. A crisis that already started still runs to the end. |
| `CrisesAtOnce` | `0` | How many crises can happen at once. `0` is normal: none before threat level 4, then 1, then 2 from level 8 and 3 from level 12. `1` to `4` sets the number from threat level 4. |
| `DronePowerGrowth` | `1` | How fast drone trade trips cost more power as the threat level goes up, in pure endless only. `1` is normal (up to 1.8 times the power, then back to normal from threat level 21). `0` keeps the normal cost. `0` to `3`. Takes effect from the next trip. |

These settings don't change crisis waves. The six difficulty levels still apply on top of them. A pure endless world has no difficulty levels, so it plays at the second level of each, with your global defaults on top.
