# Customizable Difficulty

Lets you set every number behind Survival Log's six difficulty settings yourself, well past the four levels the game offers. Pick the levels as usual on the new-game screen, then press Fine-tune under the six levels to open the Fine-tune panel and set each value on a slider: starting money, prep time, hunger, morale, health, zombie damage, horde size, crawlers, weather and loot. Each slider sits under its level, its notches mark the game's four levels, and a line under it says in plain words what the value does.

- **Each world keeps its own values.** What you set on the new-game screen is saved with that world and stays with it through every restart.
- **Global defaults.** The same values can be set once in the mod's settings, for every world that has not set its own. A world started before the mod was installed follows them too.
- **The game's presets as a base.** The panel lists the game's presets (Fully Stocked, Standard Survival and the rest). Pick one to start from it, then fine-tune from there. Picking one clears the values you had fine-tuned, with an Undo.
- **Presets.** Save the levels and every value you set, other mods' values included, under a name, and load them again for the next new game. Loading a preset moves the game's level arrows to its levels. Three come with the mod: Builder (easier than Fully Stocked), Scavenger (short on supplies, with weak zombies) and Nightmare (harder than every setting at its hardest).
- **Share presets as codes.** Each of your presets gets a Copy code button that puts the preset on the clipboard as one line of text, ready to paste in a chat. Paste a code someone sent you into the box under Yours and press Add, and the preset joins your list. If you already have a preset with that name, the new one gets a number after it. Adding a code never loads it; pick it in the list when you want it. To hide both, turn off `ShareCodes` in the Presets section of the settings.
- **Custom page.** While any value is fine-tuned, the screen shows its Custom page. Picking one of the game's presets with its arrows clears the fine-tuned values.
- **Extra major horde waves** can be turned on or off on its own, instead of following Zombie Horde Intensity.
- **Other mods' settings for each world.** The Fine-tune panel also lists the settings other mods let a world keep for itself, under Other mods. Pick a value there and the new world keeps it through every restart; leave it on Global and the world follows that mod's own setting.
- **Endless mode settings.** Stop map areas from falling, set how fast waves grow and zombies get tougher with each threat level, turn crises off or set how many run at once, and set how fast a drone trade trip's power cost grows. All of them start at what the game does. See [Endless mode](#endless-mode).
- The tutorial and the challenges always play with the game's difficulty.
- Your score is still worked out from the levels you picked, not from the values you set.

## The values

Each slider starts at the value of the level you picked. Every value is your choice, inside these limits:

| Setting | Value | The game's levels 1 / 2 / 3 / 4 | Slider |
| --- | --- | --- | --- |
| Starting Funds | Starting money | x1.5 / x1 / x0.7 / x0.4 | x0 to x10 |
| Prep Time | Hours added to prep time | +3h / 0 / -1.5h / -3h | -9.5h to +38h |
| Survival Consumption | Hunger speed | x0.75 / x1 / x1.25 / x1.5 | x0 to x5 |
| Survival Consumption | Morale bonus | +10 / 0 / -10 / -25 | -100 to +100 |
| Survival Consumption | Health regen speed | x1.25 / x1 / x0.5 / x0 | x0 to x5 |
| Survival Consumption | Health gained from items | x1.25 / x1 / x0.75 / x0.5 | x0 to x5 |
| Zombie Horde Intensity | Zombie damage | x0.5 / x1 / x1.25 / x1.5 | x0 to x5 |
| Zombie Horde Intensity | Horde size and zombie health | x0.75 / x1 / x1.25 / x1.5 | x0.05 to x5 |
| Zombie Horde Intensity | Crawler count | x0.5 / x1 / x1 / x1 | x0.05 to x1 |
| Extreme Weather | Daily chance of harsher weather | -50% / 0 / +50% / +100% | -100% to +100% |
| Extreme Weather | Daily chance bad weather clears | 50% / 0 / 0 / 0 | 0 to 100% |
| Exploration Resources | Loot in exploration containers | x1.3 / x1 / x0.75 / x0.5 | x0 to x5 |
| Exploration Resources | Loot on the ground | x1.3 / x1 / x0.75 / x0.5 | x0 to x5 |

A negative chance of harsher weather is a chance the weather turns milder instead. The game's prep time is 10 hours (12 after a restart), and it never goes under 30 minutes however many hours you take away.

## Endless mode

The Endless section of the settings changes endless mode, pure endless and endless after the story alike. Every setting starts at what the game does, so nothing changes until you change it.

- **Map areas fall** (`MapPointsFall`): turn it off and no more map areas fall as the threat level goes up. Areas that already fell stay fallen. Turn it back on and the areas of every threat level reached so far fall the next time the save loads.
- **Wave size** (`WaveCountGrowth`) and **zombie health** (`WaveHpGrowth`): how fast each grows with the threat level. `1` is the game's pace, `0` keeps every threat level like the first, `2` grows twice as fast, up to `3`.
- **Crises** (`Crises`, `CrisesAtOnce`): turn new crises off, or set how many can run at once (1 to 4) from threat level 4 on. `0` follows the game.
- **Drone power** (`DronePowerGrowth`): how fast a drone trade trip's power cost grows with the threat level, in pure endless. `0` keeps the normal cost.

Each one applies at once: waves from the next wave, crises and drone trips straight away. Each world can keep its own, on the Fine-tune panel's Other mods tab under Customizable Difficulty, or on the Mod Manager's Mods screen while playing. See [CONFIG.md](CONFIG.md) for the details.

## Changing values during a run

A world's own values are set on the new-game screen. They can also be changed while playing on the Mod Manager's Mods screen, for that world alone, and set back to global there. A change to the global defaults reaches a running world at once for every value that world did not set itself, except two: starting money is paid at the start of a run and prep time is worked out when the countdown starts, so a change to either applies from the next restart.

On the Fine-tune panel, Esc closes the panel and Enter saves the preset name you typed. In the box for pasting a code, Enter only starts a new line. None of these keys do anything while the panel is closed.

## Settings

Settings live in `BepInEx\config\com.dev.survivallog.customizabledifficulty.cfg`, created the first time the game starts with the mod. Change them in game on the Mod Manager's Mods screen, or edit the file while the game is closed. See [CONFIG.md](CONFIG.md) for every setting.

Presets are kept in `BepInEx\config\customizable-difficulty-presets.json`. A preset you save also keeps what you set for other mods under Other mods; loading it puts back the values of those mods that are still installed.

The save list's prep time left comes from `BepInEx\config\customizable-difficulty-prep.json`, which notes each world's prep time when it is played. A world not played since this version shows the prep time of its level and the global default until it is loaded once.

## Save safety

The mod keeps a world's values in the save next to the game's counters, where the game without the mod ignores them. Removing the mod leaves every save loadable, and the worlds go back to the game's difficulty levels. In endless mode, map areas held back while `MapPointsFall` was off fall the next time the save loads without the mod.

## Uninstall

Delete `CustomizableDifficulty.dll` from the `BepInEx\plugins` folder. For a clean slate, also delete `com.dev.survivallog.customizabledifficulty.cfg`, `customizable-difficulty-presets.json` and `customizable-difficulty-prep.json` from `BepInEx\config`. Other mods' settings that a world kept go back to those mods' own settings.

## Requirements

- Survival Log 1.1.20719.
- BepInEx for Survival Log.
- [Exiled's Toolkit](https://github.com/AnExiledDev/SurvivalLog-ExiledToolkit) 0.21.0 or newer. Customizable Difficulty does not load without it. It applies settings changed on the Mod Manager's Mods screen without restarting the game, lets other mods' settings be kept for each world, and lets a world's values be changed while playing.

## Install

1. Install Exiled's Toolkit. Download `ExiledToolkit-x.y.z.zip` from [its latest release](https://github.com/AnExiledDev/SurvivalLog-ExiledToolkit/releases/latest) or from [Nexus Mods](https://www.nexusmods.com/survivallog/mods/61), and extract it into the game folder (the folder with `SurvivalLog.exe`).
2. Copy `CustomizableDifficulty.dll` into `BepInEx/plugins`.
