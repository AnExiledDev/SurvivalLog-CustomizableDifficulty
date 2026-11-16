Name: Customizable Difficulty
Summary: Set every number behind the six difficulty settings yourself, far past the game's four levels: starting money, prep time, hunger, morale, health, zombie damage, horde size, crawlers, weather and loot. Change them while you play from the Mods screen, keep them for each world through restarts, and save presets or share them as codes.

Description (BBCode):
[center][img]https://sldb.core-directive.com/media/save/2-changes-stay.png[/img]
[img]https://sldb.core-directive.com/media/notice/beta.png[/img][/center]

Customizable Difficulty lets you set every value behind Survival Log's six difficulty settings yourself.

[size=5]Main features[/size]
[list]
[*][b]Fine-tune on the new-game screen[/b]: pick the levels as usual, then press Fine-tune under the six levels. Every value gets a slider under the setting it belongs to. It starts at the level you picked, has the game's four levels marked on it, and a short line says what the value does.[/*]
[*][b]Change difficulty while you play[/b]: with the Mod Manager, this mod's page on its Mods screen gets a Difficulty tab with the same panel. Change the levels, the values, other mods' settings or load a preset, and the world takes it at once and keeps it through every restart. Starting money and prep time apply from the next restart. Levels also change the score. Turn the tab off with DifficultyTab.[/*]
[*][b]Your changes stay put[/b]: leave the new-game screen and come back, and the panel still has what you set until you close the game.[/*]
[*][b]Start from the game's presets[/b]: the panel lists the game's presets too. Pick one as a base, then fine-tune from there.[/*]
[*][b]Thirteen values[/b]: starting money, hours added to prep time, hunger speed, morale bonus, health regen, health gained from items, zombie damage, horde size and zombie health, crawler count, the daily chance of harsher weather, the daily chance bad weather clears, and loot in containers and on the ground.[/*]
[*][b]Far past the game's levels[/b]: up to ten times the starting money or none at all, prep time cut to 30 minutes or 38 hours longer, zombies hitting five times as hard or not at all, five times the loot or none, and hunger turned off completely.[/*]
[*][b]Extra major horde waves[/b]: turn them on or off by themselves, instead of following Zombie Horde Intensity.[/*]
[*][b]Each world keeps its own[/b]: the values you set are saved with that world and stay with it through every restart.[/*]
[*][b]Global defaults[/b]: set any value once in the mod's settings and it applies to every world that doesn't have its own. Worlds started before you installed the mod use them too. A change reaches a running world right away, except starting money and prep time, which apply from the next restart.[/*]
[*][b]Presets[/b]: save the levels and every value under a name, other mods' values included, and load them for the next new game. Update one of yours with a button. Three come with the mod: Builder (easier than Fully Stocked), Scavenger (short on supplies, with weak zombies) and Nightmare (harder than every setting at its hardest).[/*]
[*][b]Share presets as codes[/b]: copy one of your presets as a line of text and send it to a friend. Paste a code you got into the Paste code box and it joins your list.[/*]
[*][b]Other mods' settings for each world[/b]: the Fine-tune panel also lists settings from other mods that each world can have on its own, and the new world keeps what you pick. While playing, you can change a world's values for that world alone on the Mod Manager's Mods screen.[/*]
[*][b]Endless mode settings[/b]: stop map areas from falling, set how fast waves grow and zombies get tougher with each threat level, turn crises off or set how many run at once, and set how fast a drone trade trip's power cost grows. All of them start at what the game does, apply while you play, and can be set for each world.[/*]
[*][b]The real prep time in the save list[/b]: the save list shows how much prep time a world really has left.[/*]
[*][b]Tutorial, challenges and score[/b]: the tutorial and the challenges always use the game's difficulty, and your score still comes from the levels.[/*]
[*][b]Safe to remove[/b]: the values are stored in a place the game ignores when the mod isn't installed, so every save still loads after you delete CustomizableDifficulty.dll. Levels you changed on the Difficulty tab stay changed, since the levels are normal game settings.[/*]
[*][b]English and Chinese[/b]: every label and description comes in both.[/*]
[/list]

[size=5]Known issues[/size]
This is an early test build.

[center][img]https://sldb.core-directive.com/img/mods-banner.jpg[/img]
[size=4][url=https://www.nexusmods.com/survivallog/mods/73]Get Mod Manager[/url] to set up all your mods in game  |  [url=https://sldb.core-directive.com/en/]Open the Survival Log wiki[/url] for items, recipes and maps[/size][/center]

[size=5]Requirements[/size]
[list]
[*]Survival Log 1.1.21271. A game update can break it until the mod is updated.[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/12]BepInEx for Survival Log[/url]. Install it first.[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url] 0.21.0 or newer. Customizable Difficulty does not load without it. It lets settings changed on the Mod Manager's Mods screen take effect without restarting the game, lets other mods' settings be kept for each world, and lets you change a world's values while playing.[/*]
[*]Optional: [url=https://www.nexusmods.com/survivallog/mods/73]Mod Manager[/url]. With it, you can change every setting in game on its Mods screen and see what each one does, without opening the config file. It is also where the Difficulty tab lives, for changing difficulty while you play. Everything else works without it.[/*]
[/list]

[size=5]Installation[/size]
[list=1]
[*]Install [url=https://www.nexusmods.com/survivallog/mods/12]BepInEx[/url] [i](if no other mods were installed before, start the game once so BepInEx finishes setup, then quit)[/i].[/*]
[*]Install [url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url] the same way: download its zip and extract it into the game folder.[/*]
[*]Download the zip from the Files tab.[/*]
[*]Extract it into the game folder (the folder with [font=Courier New]SurvivalLog.exe[/font]). The zip holds a BepInEx folder, so the DLL lands in the right place. When asked, merge the folders. The result should be:
[code]C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\CustomizableDifficulty.dll[/code][/*]
[/list]

[size=5]Uninstall[/size]
Delete [font=Courier New]CustomizableDifficulty.dll[/font] from the [font=Courier New]BepInEx\plugins[/font] folder. Every save still loads with its levels as they are, including any you changed on the Difficulty tab. Fine-tuned values go back to what the levels give. For a clean slate, also delete [font=Courier New]com.dev.survivallog.customizabledifficulty.cfg[/font], [font=Courier New]customizable-difficulty-presets.json[/font] and [font=Courier New]customizable-difficulty-prep.json[/font] from [font=Courier New]BepInEx\config[/font].

[size=5]Configuration[/size]
To change settings, edit [font=Courier New]BepInEx\config\com.dev.survivallog.customizabledifficulty.cfg[/font] while the game is closed, or do it in game on the Mod Manager's Mods screen (see [url=https://github.com/AnExiledDev/SurvivalLog-CustomizableDifficulty/blob/main/CONFIG.md]CONFIG.md[/url] for every setting). Your presets are kept in [font=Courier New]BepInEx\config\customizable-difficulty-presets.json[/font].

[size=5]Feedback[/size]
Found a bug or have an idea? Come say hi on the [url=https://discord.gg/trTsyxUFqg]Core Directive Discord[/url], or post in this page's Posts tab. For bugs, please include [font=Courier New]BepInEx\LogOutput.log[/font].
To reach me directly, message [b]exiled.dev[/b] on Discord, you can find me in the [url=https://discord.gg/MZGg4gQAUe]official Survival Log Discord[/url]. I'm also on X as [url=https://x.com/AnExiledDev]@AnExiledDev[/url].

[size=5]Source and license[/size]
Open source under MIT: [url=https://github.com/AnExiledDev/SurvivalLog-CustomizableDifficulty]github.com/AnExiledDev/SurvivalLog-CustomizableDifficulty[/url]

[line]
[size=5]简体中文[/size]

自定义难度让你亲手设定《Survival Log》六项难度设置背后的每一个数值。

[size=5]主要功能[/size]
[list]
[*][b]在新游戏界面微调[/b]：照常选好各项档位，再点六项档位下方的「微调」。每个数值都在所属设置下方有自己的滑块，从所选档位的数值开始，滑块上标出游戏的四个档位，下面还有一句话说明这个数值的作用。[/*]
[*][b]边玩边改难度[/b]：装了 Mod Manager，它的「模组」界面上本模组的页面会多一个「难度」标签页，里面是同样的面板。修改档位、数值、其他模组的设置或载入预设，当前存档会立刻生效，每次重开都会保留。初始资金和准备时间从下次重开才生效。档位也会影响分数。用 DifficultyTab 可以关闭这个标签页。[/*]
[*][b]改动不会丢[/b]：离开新游戏界面再回来，面板里仍是你设好的内容，直到关闭游戏。[/*]
[*][b]以游戏的预设为基础[/b]：面板里也列出游戏里的预设。选一个作为基础，再从那里微调。[/*]
[*][b]十三个数值[/b]：初始资金、准备时间增减、饱腹消耗速度、心态加成、生命自愈速度、物品恢复生命、丧尸伤害、尸潮数量与血量、爬行者数量、每日天气变恶劣的几率、每日坏天气转晴的几率，以及探索容器物资和地面物资。[/*]
[*][b]远超游戏的四个档位[/b]：初始资金最高十倍，也可以一分没有。准备时间最短 30 分钟，最多延长 38 小时。丧尸伤害最高五倍，也可以毫无伤害。物资最高五倍，也可以完全没有。还可以完全不会饿。[/*]
[*][b]大尸潮波次+1[/b]：可以单独开关，不必跟随「尸潮强度」。[/*]
[*][b]每个存档各自保存[/b]：设定的数值随这个存档保存，每次重开本轮都会保留。[/*]
[*][b]全局默认值[/b]：在模组设置里设一次，所有没有单独设置的存档都会使用，包括安装模组前开始的存档。游戏中修改会立刻生效，只有初始资金和准备时间要从下次重开才生效。[/*]
[*][b]预设[/b]：把各项档位和所有数值（包括其他模组的数值）存成一个名字，下次新游戏时直接载入。用「更新」按钮可以改写自己的预设。模组带有三个：「安心建造」（比「满仓无忧」更轻松）、「拾荒求生」（物资紧缺但丧尸很弱）和「噩梦」（比所有档位都调到最难还难）。[/*]
[*][b]用代码分享预设[/b]：把你的预设复制成一行文字发给朋友。把收到的代码粘贴到「粘贴代码」框里，它就会加进你的列表。[/*]
[*][b]其他模组的设置也能按存档设置[/b]：「微调」面板还会列出其他模组里可以按存档单独设置的选项，新存档会保留你选的值。游戏中也可以在 Mod Manager 的「模组」界面只为当前存档修改数值。[/*]
[*][b]无尽模式设置[/b]：可以让地图区域不再沦陷，设定尸潮人数和丧尸生命值随威胁等级增长的速度，关闭危机或设定同时进行的危机数量，以及设定无人机交易出行耗电的增长速度。默认都与游戏一致，游戏中修改就会生效，也可以按存档设置。[/*]
[*][b]存档列表显示真实的准备时间[/b]：存档列表显示这个存档实际剩余的准备时间。[/*]
[*][b]教程、挑战和分数[/b]：教程和挑战始终使用游戏的难度，分数仍按档位计算。[/*]
[*][b]可以放心移除[/b]：数值保存在没装模组时游戏会忽略的地方，删除 CustomizableDifficulty.dll 后所有存档都能正常读取。在「难度」标签页改过的档位会保留，因为档位本来就是游戏的设置。[/*]
[*][b]中英双语[/b]：所有文字和说明都有中文和英文。[/*]
[/list]

[size=5]已知问题[/size]
这是早期测试版。

[url=https://www.nexusmods.com/survivallog/mods/73]获取 Mod Manager[/url]，在游戏里设置所有模组。[url=https://sldb.core-directive.com/zh/]打开 Survival Log 维基[/url]，物品、配方、地图一查就有。

[size=5]前置需求[/size]
[list]
[*]Survival Log 1.1.21271。游戏更新后，在模组更新前可能无法使用。[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/12]BepInEx for Survival Log[/url]，请先安装。[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url] 0.21.0 或更新版本。没有它本模组不会加载。它让在 Mod Manager 的「模组」界面改动的设置无需重启游戏即可生效，让其他模组的设置可以按存档保存，也让游戏中可以修改存档数值。[/*]
[*]可选：[url=https://www.nexusmods.com/survivallog/mods/73]Mod Manager[/url]。装了它，可以在游戏里它的「模组」界面修改每项设置，并看到每项的说明，不用打开配置文件。边玩边改难度用的「难度」标签页也在那里。其他功能不需要它。[/*]
[/list]

[size=5]安装[/size]
[list=1]
[*]安装 [url=https://www.nexusmods.com/survivallog/mods/12]BepInEx[/url] [i]（如果之前没有装过其他模组，先启动一次游戏，让 BepInEx 完成初始化，然后退出）[/i]。[/*]
[*]用同样的方式安装 [url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url]：下载它的压缩包并解压到游戏目录。[/*]
[*]在「文件」页下载压缩包。[/*]
[*]把压缩包解压到游戏目录（[font=Courier New]SurvivalLog.exe[/font] 所在的文件夹）。压缩包里带有 BepInEx 文件夹，DLL 会自动放到正确位置。如果提示合并文件夹，选择合并。解压后应为：
[code]C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\CustomizableDifficulty.dll[/code][/*]
[/list]

[size=5]卸载[/size]
从 [font=Courier New]BepInEx\plugins[/font] 文件夹中删除 [font=Courier New]CustomizableDifficulty.dll[/font]。所有存档都能正常读取。存档的档位保持不变，包括在「难度」标签页改过的档位，微调过的数值回到档位本身的数值。想彻底清除，再从 [font=Courier New]BepInEx\config[/font] 删除 [font=Courier New]com.dev.survivallog.customizabledifficulty.cfg[/font]、[font=Courier New]customizable-difficulty-presets.json[/font] 和 [font=Courier New]customizable-difficulty-prep.json[/font]。

[size=5]配置[/size]
可以在游戏内 Mod Manager 的「模组」界面修改，也可以在游戏关闭时编辑 [font=Courier New]BepInEx\config\com.dev.survivallog.customizabledifficulty.cfg[/font]。配置文件中每项设置都有中文说明，完整说明见 [url=https://github.com/AnExiledDev/SurvivalLog-CustomizableDifficulty/blob/main/CONFIG.md]CONFIG.md[/url]（英文）。你的预设保存在 [font=Courier New]BepInEx\config\customizable-difficulty-presets.json[/font]。

[size=5]反馈[/size]
发现 bug 或有好点子？欢迎来 [url=https://discord.gg/trTsyxUFqg]Core Directive Discord[/url] 打个招呼，或在本页的「Posts」标签里发帖。报告 bug 时，请附上 [font=Courier New]BepInEx\LogOutput.log[/font]。
想直接联系我，可以在 Discord 上给 [b]exiled.dev[/b] 发消息，我在 [url=https://discord.gg/MZGg4gQAUe]Survival Log 官方 Discord[/url] 里。也可以在 X 上找我：[url=https://x.com/AnExiledDev]@AnExiledDev[/url]。

[size=5]源代码与许可[/size]
基于 MIT 许可开源：[url=https://github.com/AnExiledDev/SurvivalLog-CustomizableDifficulty]github.com/AnExiledDev/SurvivalLog-CustomizableDifficulty[/url]
