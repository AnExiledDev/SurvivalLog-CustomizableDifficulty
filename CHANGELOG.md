# Changelog

## 0.9.1

- Now in Spanish too. This is a machine translation. For Spanish you need Exiled's Toolkit 0.53.1 or later.

## 0.9.0

- The Fine-tune panel has a new look, with the presets on the left and every value on the right. The Difficulty tab in Mod Manager has it too.
- A row at the top shows every setting with its level and how many of its values you changed. Click one to go to it.
- New search box. It finds a value or another mod's setting by name.
- Each preset shows its levels as small bars.
- The panel only redraws what changed when you change a level or a value.
- Made for Survival Log 1.3.25706. Needs Exiled's Toolkit 0.51.0 or newer.

## 0.8.9

- Now in Korean, Japanese, Russian and French too. These are machine translations. They need Exiled's Toolkit 0.47.0 or later.
- Made for Survival Log 1.2.24806.

## 0.8.8

- Made for Survival Log 1.2.24510. Needs Exiled's Toolkit 0.39.0 or newer.
- Morale and dish quality now say "1 point" where they said "1 points".

## 0.8.7

- Made for Survival Log 1.2.24510. Needs Exiled's Toolkit 0.36.0 or newer.
- Cleaned up how the mod keeps its text, so it can be translated.
- The count of mod settings at the top of the panel is now bold, like the count of changed values.

## 0.8.6

- Made for Survival Log 1.2.24510.
- The panel now follows the game's new difficulty rules. Struggling Survivor takes the lowest level of the six settings, and you can pick levels for Self-Production, Prices and Power Load on any page.
- In the Difficulty tab, a world keeps the name of one of the game's presets only while all its levels still match it, the same way the game's difficulty screen names it. Any other change makes it Custom.

## 0.8.5

- A world started on the Struggling Survivor page keeps that name after you change its levels in the Difficulty tab, the same way the game's difficulty screen names it. Before, any change made it Custom.
- The Difficulty tab no longer offers the lowest level on a Struggling Survivor world, since that page doesn't allow it.
- If Self-Production, Prices and Power Load can't be set on your game version, the log says so once instead of after every change.

## 0.8.4

- Made for Survival Log 1.2.24330.
- A world started on the Struggling Survivor page now shows as Struggling Survivor in the save list and on the Difficulty tab only when its Self-Production, Prices and Power Load still match that page.
- Self-Production, Prices and Power Load, the three settings Struggling Survivor added, now have sliders in the panel and the Difficulty tab: seed chance, crop growth time, trap catches, cooking time, dish quality, trading post prices, discounts and restock, planning prices, and the power use of furniture and defenses.
- These sliders work on every page. Like before, only the Struggling Survivor page picks a level for those three settings.

## 0.8.3

- Made for Survival Log 1.2.24311.
- Fixed for Survival Log 1.2.24311: the "tuned" marks on the difficulty screen could show under the wrong setting. Each mark now shows under the setting you changed.
- On the Struggling Survivor page, the panel greys out the lowest level of each setting, because that page doesn't allow it. Loading a preset with any setting at its lowest level moves the screen to the Custom page first.
- Changing a value on the Struggling Survivor page now keeps the screen on that page instead of switching to Custom.

## 0.8.2

- Fixed for Survival Log 1.1.22650: the Difficulty tab lost the game's presets, and in new worlds it showed no levels to change. Both work again.
- Time Flow, the game's new difficulty setting, has nothing to fine-tune. The panel, your presets and the Difficulty tab leave it as you picked it.
- Made for Survival Log 1.1.22650.

## 0.8.1

- Mod Manager's Conflicts tab can now see what Customizable Difficulty changes in the game, like the difficulty values and the endless tiers, so it can show when another mod changes the same things.
- Now needs Exiled's Toolkit 0.25.0 or newer.
- Made for Survival Log 1.1.21271.

## 0.8.0

- When you start a new pure endless world, you now get the difficulty screen first. It's the same screen a new story game shows, with the Fine-tune button. Back takes you to the endless character screen. If you'd rather skip it, turn off `EndlessScreen`.
- Made for Survival Log 1.1.21271.

## 0.7.2

- Simpler wording in the settings and on screen.
- Made for Survival Log 1.1.21271.

## 0.7.1

- Fixed: the Difficulty tab could stop saving your changes if you turned the tab off or left the world right after changing something.
- Fixed: if you set a world's value to the same number as the default, it got reset the next time you changed something else in the tab.
- Fixed: the Difficulty tab could sometimes show the last world's values after loading a save.
- Made for Survival Log 1.1.21271.

## 0.7.0

- You can now change difficulty while you play. With Mod Manager installed, open its Mods screen, go to this mod's page and open the Difficulty tab. It has the same panel as the new-game screen. Changes apply right away and are saved with the world.
- You can change the six levels in the tab too. Your score still comes from the levels, so changing them changes your score.
- Loading a preset in the tab applies it to the world you're playing. You can undo it.
- Starting money and prep time changes only apply after your next restart. The tab tells you this next to them.
- The tab doesn't show in the tutorial or in challenges. You can turn it off with the `DifficultyTab` setting.
- Made for Survival Log 1.1.21271.

## 0.6.2

- Your presets now have an Update button. It saves what you have set into that preset, so you don't have to save a new one with the same name. It only shows when you've changed something, and you can undo it.
- Tab moves to the next number box and Shift+Tab to the one before.
- Clicking a number box selects the number, so what you type replaces it. Selected text is now highlighted.
- Settings with lots of buttons, like Machine Speed's Preset, now wrap to a second line instead of covering their description.
- Made for Survival Log 1.1.21271.

## 0.6.1

- Your presets now show at the top of the preset list. Before, a new preset went to the bottom, where you couldn't see it without scrolling.
- Fixed: after you saved a preset, the name box said a preset with that name already existed.
- Made for Survival Log 1.1.21271.

## 0.6.0

- The Fine-tune panel now remembers what you set when you leave the new-game screen, until you close the game.
- Other mods' settings now have sliders too, with a mark at that mod's normal value. The Global button is now next to the setting's name.
- Descriptions are wider, so they're easier to read.
- The panel now fits on smaller screens and with Windows display scaling.
- Fixed: the panel flickered when you changed a value.
- Fixed: a slider set exactly on one of the four levels was hard to drag.
- Made for Survival Log 1.1.21271.

## 0.5.1

- Clearer wording in the settings and on screen.
- Made for Survival Log 1.1.20719.

## 0.5.0

- You can now share presets as codes. Each of your presets has a Copy code button that copies it as one line of text. Paste a code into the Paste code box and press Add to put that preset in your list. If you already have a preset with that name, the new one gets a number added to its name. Turn off `ShareCodes` to hide the button and the box.
- Needs Exiled's Toolkit 0.21.0 or newer.
- Made for Survival Log 1.1.20719.

## 0.4.1

- Fixed: typing in the Fine-tune panel didn't work. The cursor showed, but nothing you typed appeared. Arrow keys on sliders work now too.
- Made for Survival Log 1.1.20719.

## 0.4.0

- New settings for endless mode. They all start at the normal game values, so nothing changes until you change them:
  - `MapPointsFall`: turn it off to stop map areas from falling as the threat level goes up.
  - `WaveCountGrowth` and `WaveHpGrowth`: how fast waves get bigger and zombies get tougher with each threat level. 1 is normal, 0 keeps them like threat level 1, and 3 is the most.
  - `Crises` and `CrisesAtOnce`: turn crises off, or set how many can happen at once.
  - `DronePowerGrowth`: how fast drone trade trips cost more power in pure endless.
- You can change them while you play, and each world can have its own. Set them in the Fine-tune panel's Other mods tab or on Mod Manager's Mods screen.
- Made for Survival Log 1.1.20719.

## 0.3.3

- Needs Exiled's Toolkit 0.20.0 or newer.
- Made for Survival Log 1.1.20719.

## 0.3.2

- Needs Exiled's Toolkit 0.19.0 or newer.
- Made for Survival Log 1.1.20719.

## 0.3.1

- In the Other mods tab, each mod's settings are now grouped by section (Combat, Unlocks and so on) instead of one long list.
- Made for Survival Log 1.1.20151.

## 0.3.0

- New Fine-tune panel. The Fine-tune button is now under the six levels and shows how many values you've changed. Each of the six settings lists the values behind it. Every value has a slider with a mark at each of the four levels (click a mark to jump to it) and a short line on what it does. Other mods' settings have their own tab.
- The game's presets are in the panel too. Pick one and adjust from there.
- The three presets that come with the mod now have a short description, and every preset shows a small chart of its six levels.
- Sliders go much further: starting money up to 10x, prep time from 30 minutes up to 38 extra hours, hunger, health, zombie damage and loot from 0x to 5x, horde size from 0.05x to 5x, and morale from -100 to +100.
- Changing a level or picking a preset resets the values you changed under it. A message tells you, with an Undo button.
- The difficulty screen marks the levels you've changed values for.
- Made for Survival Log 1.1.20151.

## 0.2.1

- Saved presets now include what you set for other mods, and loading one puts those values back. Older presets and the three that come with the mod don't touch other mods' values.
- Made for Survival Log 1.1.20151.

## 0.2.0

- You can now set other mods' settings for each new world. The Fine-tune panel lists them under Other mods, and the world keeps them through every restart. Needs Exiled's Toolkit 0.17.0 or newer.
- While playing, you can change a value for just that world on Mod Manager's Mods screen. A prep time change applies after your next restart.
- The save list now shows how much prep time a world actually has.
- Made for Survival Log 1.1.20151.

## 0.1.0

- First release. Press Fine-tune on the new-game difficulty screen to set every value behind the six difficulty settings yourself.
- Each world keeps its own values through every restart.
- Values you set in the mod's settings apply to every world that doesn't have its own, including worlds you started before installing the mod.
- Save and load your own presets. Three come with the mod: Builder, Scavenger and Nightmare.
- You can turn extra major horde waves on or off without changing Zombie Horde Intensity.
- Made for Survival Log 1.1.20151.
