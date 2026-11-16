# Changelog

## 0.7.1

- The Difficulty tab could stop taking your changes after you turned it off or left a world right after changing something. It no longer gets stuck.
- A value you set for a world that matched the default was cleared the next time you changed something else in the tab. It now stays.
- If a world loaded before the game's difficulty table was ready, the tab could still show the last world's values. It now starts clean.
- Made for Survival Log 1.1.21271.

## 0.7.0

- You can change difficulty while you play. With the Mod Manager installed, this mod's page on its Mods screen gets a Difficulty tab with the same panel as the new-game screen. Changes apply to the world right away and are saved with it.
- The tab changes the world's levels too. Levels also change the run score, extra major horde waves follow the Zombie Horde Intensity level, and adaptive waves only come at its second level.
- Loading a preset in the tab applies it to the world, with an Undo.
- Starting money and Prep Time can be changed in the tab, but they apply from the next restart. The tab says so next to them.
- The tab doesn't show in the tutorial or in challenges. Turn it off with `DifficultyTab` under In game.
- Made for Survival Log 1.1.21271.

## 0.6.2

- Your presets get an Update button. Set things the way you want and press it to save them into that preset, instead of saving a new one with the same name. It shows when the preset differs from what you have set now, and you get an Undo.
- Tab jumps to the next number box and Shift+Tab to the one before, so you can fill in a list of values without the mouse.
- Clicking a number box selects the number in it, so what you type replaces it. Selected text is now highlighted.
- Settings with lots of choices, like Machine Speed's Preset, wrap onto a second line instead of running over their description.
- Made for Survival Log 1.1.21271.

## 0.6.1

- Your own presets now sit at the top of the preset list. Before, a preset you saved landed at the bottom, out of sight until you scrolled.
- The name box clears after you save, so it no longer says you already have a preset with that name.
- Made for Survival Log 1.1.21271.

## 0.6.0

- The Fine-tune panel keeps what you set when you leave the new-game screen. Come back and the levels, the values and other mods' settings are all still there, until you close the game.
- Settings from other mods now get a slider like the difficulty values, with a mark where that mod's own setting sits. The Global button moved next to the setting's name.
- Descriptions get more room, so they no longer wrap after a few words.
- The panel fits on smaller screens and on Windows display scaling, header and buttons included.
- Changing a value no longer makes the panel flicker.
- A slider sitting on one of the game's levels drags off it now. Before, you had to grab it a bit to the side.
- Made for Survival Log 1.1.21271.

## 0.5.1

- Clearer wording in the settings and on screen.
- Made for Survival Log 1.1.20719.

## 0.5.0

- You can now share presets as codes. Each of your presets gets a Copy code button that puts it on the clipboard as one line of text you can paste in a chat. Paste a code into the new box under Yours and press Add to put that preset in your list. If the name is already taken, the new preset gets a number after it. Adding a code never loads it. The new `ShareCodes` setting in the Presets section hides the button and the box when you turn it off.
- Now needs Exiled's Toolkit 0.21.0 or newer.
- Made for Survival Log 1.1.20719.

## 0.4.1

- Typing in the Fine-tune panel's boxes works now, both the preset name and the number beside a slider. Before, a box could show the cursor but nothing you typed came through. The arrow keys on a slider you clicked now work too.
- Made for Survival Log 1.1.20719.

## 0.4.0

- New endless mode settings, in a new Endless section. Every one starts at what the game does, so nothing changes until you change it:
  - `MapPointsFall`: turn it off and no more map areas fall as the threat level goes up.
  - `WaveCountGrowth` and `WaveHpGrowth`: how fast waves get bigger and zombies get tougher with each threat level. 1 is the game's pace, 0 keeps every threat level like the first, up to 3.
  - `Crises` and `CrisesAtOnce`: turn crises off, or set how many can run at once.
  - `DronePowerGrowth`: how fast a drone trade trip's power cost grows in pure endless.
- They apply while you play, and each world can have its own. Set them on the Fine-tune panel's Other mods tab, under Customizable Difficulty, or on the Mod Manager's Mods screen while playing.
- Made for Survival Log 1.1.20719.

## 0.3.3

- Now needs Exiled's Toolkit 0.20.0 or newer.
- Made for Survival Log 1.1.20719.

## 0.3.2

- Now uses Exiled's Toolkit for code it shares with other mods, so it needs Exiled's Toolkit 0.19.0 or newer.
- Made for Survival Log 1.1.20719.

## 0.3.1

- On the Fine-tune panel's tab for other mods, each mod's settings are now grouped under the sections of that mod's settings (Combat, Unlocks and so on) instead of all sitting under one heading.
- Made for Survival Log 1.1.20151.

## 0.3.0

- A new Fine-tune panel. The Fine-tune button now sits under the six levels and shows how many changes you made. In the panel, each value sits under the setting it belongs to, its slider marks the game's four levels (click a mark to snap to it), and a short line says what the value does. Other mods' settings have their own tab.
- The game's presets are in the panel too. Pick one as a base, then fine-tune from there.
- The three presets that come with the mod now have a short description, and every preset shows a small chart of its six levels.
- Sliders go much further: up to x10 starting money, prep time from 30 minutes to 48 hours, hunger, health, zombie damage and loot from x0 to x5, horde size from x0.05 to x5, and morale from -100 to +100.
- Changing a level or picking a preset clears the values fine-tuned under it, tells you so and gives you an Undo button.
- The main screen marks the levels that have fine-tuned values.
- Made for Survival Log 1.1.20151.

## 0.2.1

- Presets you save now also keep what you set for other mods under Other mods, and loading one puts those values back. Older presets and the three that come with the mod leave other mods' values as they are.
- Made for Survival Log 1.1.20151.

## 0.2.0

- Other mods' settings can now be set for each new world too. The Fine-tune panel lists them under Other mods, and a world keeps what you pick there through every restart. Needs Exiled's Toolkit 0.17.0 or newer.
- While playing, you can change a world's values for that world alone on the Mod Manager's Mods screen. A change to prep time applies from the next restart.
- The save list now shows how much prep time a world really has left. Before, it showed what the world's level alone would give.
- Made for Survival Log 1.1.20151.

## 0.1.0

- First release. Set every value behind the six difficulty settings yourself on the new-game screen: press Fine-tune at the bottom of the difficulty screen.
- Each world keeps its own values through every restart.
- Global defaults in the mod's settings apply to every world that doesn't have its own values, including worlds started before the mod was installed.
- Save and load your own presets on the Fine-tune panel. Three come with the mod: Builder, Scavenger and Nightmare.
- Extra major horde waves can be turned on or off by themselves.
- Made for Survival Log 1.1.20151.
