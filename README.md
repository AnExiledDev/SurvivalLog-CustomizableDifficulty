# Customizable Difficulty

Lets you set every number behind Survival Log's six difficulty settings yourself, well past the four levels the game offers. Pick the levels as usual on the new-game screen, then press Fine-tune under the six levels to open the Fine-tune panel and set each value on a slider: starting money, prep time, hunger, morale, health, zombie damage, horde size, crawlers, weather and loot. Each slider sits under the setting it belongs to, its notches mark the game's four levels, and a line under it says what the value does.

- **Each world keeps its own values.** What you set on the new-game screen is saved with that world and stays with it through every restart.
- **Global defaults.** Set the same values once in the mod's settings and they apply to every world that doesn't have its own. Worlds started before you installed the mod use them too.
- **The game's presets as a base.** The panel lists the game's presets (Fully Stocked, Standard Survival and the rest). Pick one to start from it, then fine-tune from there. Picking one clears the values you had fine-tuned, and you get an Undo button.
- **Presets.** Save the levels and every value you set, other mods' values included, under a name, and load them again for the next new game. Loading a preset moves the game's level arrows to its levels. To change one of yours, set things the way you want and press its Update button. Three come with the mod: Builder (easier than Fully Stocked), Scavenger (short on supplies, with weak zombies) and Nightmare (harder than every setting at its hardest).
- **Share presets as codes.** Each of your presets gets a Copy code button that puts the preset on the clipboard as one line of text, ready to paste in a chat. Paste a code someone sent you into the Paste code box and press Add, and the preset joins your list. If one of your presets or one that comes with the mod already has that name, the new one gets a number after it. Adding a code doesn't load it, so pick it in the list when you want it. To hide the button and the box, turn off `ShareCodes` in the Presets section of the settings.
- **Change difficulty while you play.** With the Mod Manager installed, this mod's page on its Mods screen has a Difficulty tab with the same panel, for the world you're playing. Change the levels, the values or other mods' settings there and the world takes them at once. See [Changing values during a run](#changing-values-during-a-run).
- **Your changes stay put.** Leave the new-game screen and come back, and the Fine-tune panel still has the levels and values you set, other mods' settings included, until you close the game.
- **Custom page.** While any value is fine-tuned, the difficulty screen stays on its Custom page. Going to one of the game's presets with the screen's arrows clears the fine-tuned values.
- **Extra major horde waves** can be turned on or off by themselves, instead of following Zombie Horde Intensity.
- **Other mods' settings for each world.** The Fine-tune panel also lists settings from other mods that each world can have on its own, under Other mods. Pick a value there and the new world keeps it through every restart. Leave it on Global and the world uses that mod's normal setting.
- **Endless mode settings.** Stop map areas from falling, set how fast waves grow and zombies get tougher with each threat level, turn crises off or set how many run at once, and set how fast a drone trade trip's power cost grows. All of them start at what the game does. See [Endless mode](#endless-mode).
- The tutorial and the challenges always play with the game's difficulty.
- Your score still comes from the levels. Fine-tuned values don't change it.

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

A negative chance of harsher weather is a chance the weather turns milder instead. Prep time starts at 10 hours (12 after a restart), and it never goes under 30 minutes however many hours you take away.

## Endless mode

The Endless section of the settings works in pure endless and in endless after the story. Every setting starts at what the game does, so nothing changes until you change it.

- **Map areas fall** (`MapPointsFall`): turn it off and no more map areas fall as the threat level goes up. Areas that already fell stay fallen. Turn it back on and the areas of every threat level reached so far fall the next time the save loads.
- **Wave size** (`WaveCountGrowth`) and **zombie health** (`WaveHpGrowth`): how fast each grows with the threat level. `1` is the game's pace, `0` keeps every threat level like the first, `2` grows twice as fast, up to `3`.
- **Crises** (`Crises`, `CrisesAtOnce`): turn new crises off, or set how many can run at once (1 to 4) from threat level 4 on. `0` follows the game.
- **Drone power** (`DronePowerGrowth`): how fast a drone trade trip's power cost grows with the threat level, in pure endless. `0` keeps the normal cost.

You can change these while playing. The wave settings take effect from the next wave, the crisis settings right away and drone power from the next trip. Each world can keep its own, on the Fine-tune panel's Other mods tab under Customizable Difficulty, or on the Mod Manager's Mods screen while playing. See [CONFIG.md](CONFIG.md) for the details.

## Changing values during a run

You set a world's values on the new-game screen. While playing, open the Mod Manager's Mods screen, go to this mod's page and pick the Difficulty tab. It has the same panel as the new-game screen, and every change there applies to the world right away and is saved with it, so it stays through saving, loading and restarts.

- **Levels** can be changed in the tab too. They also change the run score. Extra major horde waves follow the Zombie Horde Intensity level, and adaptive waves only come at its second level. Changing a level clears the values you had fine-tuned for that setting, with an Undo.
- **Presets** you load in the tab apply to the world, with an Undo.
- **Starting money and Prep Time** can be changed, but they apply from the next restart. The tab says so next to them.
- A pure endless world has no levels, so the tab changes only its values there.
- The tab doesn't show in the tutorial or in challenges. To hide it, turn off `DifficultyTab` in the In game section of the settings.

You can also change a world's values one by one in this mod's settings on the Mods screen, or set them back to global there. A change to the global defaults reaches a running world right away for every value that world doesn't set itself. Starting money and prep time are the two exceptions. Starting money is paid at the start of a run and prep time is worked out when the countdown starts, so a change to either applies from the next restart.

On the Fine-tune panel, Esc closes the panel and Enter saves the preset name you typed. In the box for pasting a code, Enter only starts a new line. None of these keys do anything while the panel is closed.

## Settings

Settings live in `BepInEx\config\com.dev.survivallog.customizabledifficulty.cfg`, created the first time the game starts with the mod. Change them in game on the Mod Manager's Mods screen, or edit the file while the game is closed. See [CONFIG.md](CONFIG.md) for every setting.

Presets are kept in `BepInEx\config\customizable-difficulty-presets.json`. A preset you save also keeps what you set for other mods under Other mods. Loading it puts back the values for the mods that are still installed.

The prep time left in the save list comes from `BepInEx\config\customizable-difficulty-prep.json`, which records each world's prep time when you play it. A world that hasn't been played with the mod yet shows the prep time from its level and your global default until you load it once.

## Save safety

The mod stores a world's values in the save, in a place the game ignores when the mod isn't installed. Removing the mod leaves every save loadable, and the worlds go back to the game's difficulty levels. In endless mode, map areas held back while `MapPointsFall` was off fall the next time the save loads without the mod.

## Uninstall

Delete `CustomizableDifficulty.dll` from the `BepInEx\plugins` folder. Every save still loads with its levels as they are, including any you changed on the Difficulty tab. Fine-tuned values go back to what the levels give. For a clean slate, also delete `com.dev.survivallog.customizabledifficulty.cfg`, `customizable-difficulty-presets.json` and `customizable-difficulty-prep.json` from `BepInEx\config`. Settings from other mods that a world kept for itself go back to those mods' normal settings.

## Requirements

- Survival Log 1.1.21271.
- BepInEx for Survival Log.
- [Exiled's Toolkit](https://github.com/AnExiledDev/SurvivalLog-ExiledToolkit) 0.21.0 or newer. Customizable Difficulty does not load without it. It's what lets settings changed on the Mod Manager's Mods screen apply without restarting the game, and what lets a world keep its own values and other mods' settings.
- Optional: the Mod Manager, for the Difficulty tab. Everything else works without it.

## Install

1. Install Exiled's Toolkit. Download `ExiledToolkit-x.y.z.zip` from [its latest release](https://github.com/AnExiledDev/SurvivalLog-ExiledToolkit/releases/latest) or from [Nexus Mods](https://www.nexusmods.com/survivallog/mods/61), and extract it into the game folder (the folder with `SurvivalLog.exe`).
2. Copy `CustomizableDifficulty.dll` into `BepInEx/plugins`.
