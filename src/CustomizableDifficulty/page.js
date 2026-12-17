// Fine-tune panel for the game's difficulty screen (DifficultySelect.html). Run inside that frame by the plugin, so it
// sees the screen's own `state` (the levels picked) and `core` (the screen's line to the game). Every change is sent
// to the plugin at once; the plugin keeps the last one and writes it into the new world when it starts.
//
// The same panel is also the Difficulty tab on this mod's page in the Mod Manager's Mods screen, for the world being
// played. The plugin sets window.__slcdWorld before it runs the script in the game's main page for that. In the tab,
// every change goes to the plugin as the world's own value at once, and the levels are the world's, not the screen's.
(function () {
  'use strict';

  const isWorld = window.__slcdWorld === true;

  if (isWorld ? window.__slcdtab : window.__slcdiff) return;
  if (!isWorld && (typeof state === 'undefined' || typeof core === 'undefined' || typeof Vue === 'undefined')) throw new Error('not the difficulty screen');

  const screen = isWorld ? null : state;
  const gameCore = isWorld ? null : core;
  const doc = document;
  const GUID = 'com.dev.survivallog.customizabledifficulty';
  const TAB_ID = 'difficulty';
  const TAB_TITLE = { en: 'Difficulty', zh: '难度' };
  const TYPES = [1, 2, 3, 4, 5, 6];
  // Hard's extra settings (Self-Production, Prices, Power Load). Only the Hard page picks a level for them, from 2 up;
  // on every other page the game keeps them at Standard.
  const EXTRA_TYPES = [8, 9, 10];
  const ALL_TYPES = TYPES.concat(EXTRA_TYPES);
  const STANDARD = 2;
  // On Hard the game takes no level below this for any of the six settings, and drops a change that asks for one.
  const HARD_MIN_LEVEL = 2;
  const FUNDS_TYPE = 1;
  const PREP_TYPE = 2;
  const SIEGE_TYPE = 4;
  const PREP_BASE = 10;
  const PREP_RESTART_BASE = 12;
  const MAX_PRESETS = 50;
  const PREFIX = 'slmod|cdiff|';

  const TEXT = {
    en: {
      tabDiff: 'DIFFICULTY', tabMods: 'OTHER MODS', deco: '// FINE-TUNE', changedN: '<b>{n}</b> CHANGED', onlyChanged: 'Changed only', close: 'CLOSE',
      grpGame: "The game's presets", grpMod: 'More presets', grpYours: 'Yours', grpSave: 'Save these settings', yoursEmpty: 'Presets you save show up here.',
      builtIn: 'BUILT IN', pmeta: '{v} values \u00b7 {r} mod settings', pmeta11: '{v} value \u00b7 {r} mod setting', pmeta10: '{v} value \u00b7 {r} mod settings', pmeta01: '{v} values \u00b7 {r} mod setting', pmetaNone: 'The levels only',
      saveNote: 'Saves the six levels, every changed value and what you set for other mods.', replaceNote: 'You already have a preset with this name. Saving replaces it.',
      saved: 'Saved "{name}".', updated: 'Updated "{name}" to these settings.', loaded: 'Loaded "{name}".', deleted: 'Deleted "{name}".', undo: 'Undo',
      levelToast1: '{type} is now {level}. Its fine-tuned value went back to {level}.',
      levelToast: '{type} is now {level}. The {n} values you changed under it went back to {level}.',
      presetToast1: 'Picked "{name}". The fine-tuned value was cleared.',
      presetToast: 'Picked "{name}". The {n} values you changed were reset.',
      resetToast: 'Every value is back to its level.', sectionToast: '{type}: every value is back to {level}.',
      intro: "<b>Pick a level for each setting, then drag a slider to change just that value.</b> The notches on a slider are the four levels. Click one to jump to it. Everything here is saved with this world.",
      score: '<b>Your score</b> only comes from the six levels. Changing values doesn\'t change it.',
      emptyBig: 'NOTHING CHANGED', emptyText: 'Every value matches its level.', emptyMods: 'Nothing from other mods is set for this world. Every mod uses its global setting.',
      tuned: '{n} changed', resetSection: 'Reset section \u21ba', fineNote: 'Changed. {level} is {v}.', globalNote: 'Changed. Your global setting is {v}.', fromGlobal: 'From your global setting instead of {level}.', past: 'Past the four levels.',
      hordeWarn: 'Hordes above x2 can lower the frame rate.', prepRestart: 'After a game over, the next run starts from 12 h instead of 10, so you get {t} h.',
      follow: 'Follow level ({v})', wavesFollow: 'Follows the level: {v} at {level}.', milder: 'MILDER', harsher: 'HARSHER',
      modsSub: '{n} settings \u00b7 {s} set for this world', modsSub1: '{n} setting \u00b7 {s} set for this world', worldOnly: 'This world only. Global is {g}.', globalChip: 'Global \u00b7 {g}', usesGlobal: 'Uses the global setting: {g}.',
      tagMark: '\u25c6 {n} tuned', resetAll: 'Reset all', done: 'Done', rules: '{n} MOD SETTINGS', rules1: '{n} MOD SETTING',
      tabIntro: '<b>Changes here take effect right away</b> and are saved with this world. The notches on a slider are the four levels. Click one to jump to it.',
      levelsNote: 'Changing a level changes your score. Extra major horde waves depend on the {siege} level, and adaptive waves only come at {standard}.',
      noLevels: 'This world has no difficulty levels, so only the values can be changed here.',
      restartFunds: 'You get starting money when a run starts, so a change here takes effect after your next restart.',
      restartPrep: 'The countdown that is running keeps its time. A change here takes effect after your next restart.',
      extraOffHard: 'Only the {page} page picks a level for this. On other pages it stays at {level}, but the sliders here still work.',
      extraTab: "This world's level for it was set when the world started and can't be changed here. The sliders here still work."
    },
    zh: {
      tabDiff: '难度', tabMods: '其他模组', deco: '// 微调', changedN: '已改 <b>{n}</b> 项', onlyChanged: '只看已改', close: '关闭',
      grpGame: '游戏预设', grpMod: '更多预设', grpYours: '我的预设', grpSave: '保存当前设置', yoursEmpty: '保存的预设会显示在这里，下次开新档时直接选用。',
      builtIn: '内置', pmeta: '{v} 项数值 \u00b7 {r} 项模组设置', pmetaNone: '只有档位',
      saveNote: '保存六个档位、所有改动的数值和你为其他模组设的值。', replaceNote: '已有同名的预设，保存会覆盖它。',
      saved: '已保存「{name}」。', updated: '已把「{name}」更新为当前设置。', loaded: '已载入「{name}」。', deleted: '已删除「{name}」。', undo: '撤销',
      levelToast1: '{type}已改为「{level}」，微调的数值已回到该档位。',
      levelToast: '{type}已改为「{level}」，你改过的 {n} 项数值已回到该档位。',
      presetToast1: '已选择「{name}」，微调的数值已清除。',
      presetToast: '已选择「{name}」，你改过的 {n} 项数值已重置。',
      resetToast: '所有数值已回到各自档位。', sectionToast: '{type}：所有数值已回到「{level}」。',
      intro: '<b>先为每项设置选一个档位，再拖动滑块单独调整某个数值。</b>滑块上的刻度是四个档位，点一下就能跳过去。这里的设置都随这个存档保存。',
      score: '<b>评分</b>只看六个档位，改数值不影响评分。',
      emptyBig: '没有改动', emptyText: '所有数值都与档位一致。', emptyMods: '这个存档没有单独设置其他模组的选项，各模组都使用全局设置。',
      tuned: '已改 {n} 项', resetSection: '重置本节 \u21ba', fineNote: '已改。「{level}」档为 {v}。', globalNote: '已改。全局设置为 {v}。', fromGlobal: '使用全局设置，而不是「{level}」档的数值。', past: '超出了四个档位。',
      hordeWarn: '尸潮超过 x2 可能会降低帧率。', prepRestart: '游戏结束后，下一轮从 12 小时算起，而不是 10 小时，所以你会有 {t} 小时。',
      follow: '跟随档位（{v}）', wavesFollow: '跟随档位：「{level}」为{v}。', milder: '更温和', harsher: '更恶劣',
      modsSub: '{n} 项设置\u00b7 已设 {s} 项',worldOnly: '仅对这个存档生效。全局为 {g}。', globalChip: '全局 \u00b7 {g}', usesGlobal: '使用全局设置：{g}。',
      tagMark: '\u25c6 已调 {n}', resetAll: '全部重置', done: '完成', rules: '已设 <b>{n}</b> 项模组设置',
      tabIntro: '<b>这里的改动立刻生效</b>，并随这个存档保存。滑块上的刻度是四个档位，点一下就能跳过去。',
      levelsNote: '改档位会改变评分。「大尸潮波次+1」取决于「{siege}」的档位，自适应尸潮只在「{standard}」档出现。',
      noLevels: '这个存档没有难度档位，这里只能修改数值。',
      restartFunds: '初始资金在每轮开始时发放，所以这里的改动要下次重开才生效。',
      restartPrep: '正在进行的倒计时不变，这里的改动要下次重开才生效。',
      extraOffHard: '只有「{page}」页面能为这一项选档位。其他页面固定为「{level}」，但这里的滑块照样生效。',
      extraTab: '这个存档这一项的档位在开局时就定了，这里不能改。这里的滑块照样生效。'
    }
  };

  // One plain sentence per value, always against Standard, so a number never has to be read on its own.
  // [more, less, same, at zero]
  const SAY = {
    StartingMoney: { en: ['{p}% more starting money than Standard.', '{p}% less starting money than Standard.', 'The same starting money as Standard.', 'No starting money at all.'],
      zh: ['初始资金比标准多 {p}%。', '初始资金比标准少 {p}%。', '初始资金与标准相同。', '开局没有任何资金。'] },
    HungerSpeed: { en: ['You get hungry {p}% faster than Standard.', 'You get hungry {p}% slower than Standard.', 'You get hungry as fast as Standard.', 'You never get hungry.'],
      zh: ['饱腹下降比标准快 {p}%。', '饱腹下降比标准慢 {p}%。', '饱腹下降速度与标准相同。', '永远不会饿。'] },
    HealthRegen: { en: ['Health comes back {p}% faster than Standard.', 'Health comes back {p}% slower than Standard.', 'Health comes back as fast as Standard.', 'Health never comes back on its own.'],
      zh: ['生命自愈比标准快 {p}%。', '生命自愈比标准慢 {p}%。', '生命自愈速度与标准相同。', '生命不会自己恢复。'] },
    HealthFromItems: { en: ['Items heal {p}% more than Standard.', 'Items heal {p}% less than Standard.', 'Items heal as much as Standard.', 'Items heal nothing.'],
      zh: ['物品恢复的生命比标准多 {p}%。', '物品恢复的生命比标准少 {p}%。', '物品恢复的生命与标准相同。', '物品不再恢复生命。'] },
    ZombieDamage: { en: ['Zombies hit {p}% harder than Standard.', 'Zombies do {p}% less damage than Standard.', 'Zombies hit as hard as Standard.', 'Zombies do no damage at all.'],
      zh: ['丧尸伤害比标准高 {p}%。', '丧尸伤害比标准低 {p}%。', '丧尸伤害与标准相同。', '丧尸完全不造成伤害。'] },
    HordeSize: { en: ['Hordes are {p}% bigger and tougher than Standard.', 'Hordes are {p}% smaller and weaker than Standard.', 'Hordes are the same as Standard.'],
      zh: ['尸潮数量与血量比标准多 {p}%。', '尸潮数量与血量比标准少 {p}%。', '尸潮与标准相同。'] },
    Crawlers: { en: ['{p}% more crawlers than Standard.', '{p}% fewer crawlers than Standard.', 'As many crawlers as Standard.'],
      zh: ['爬行者比标准多 {p}%。', '爬行者比标准少 {p}%。', '爬行者数量与标准相同。'] },
    ExplorationLoot: { en: ['{p}% more loot in exploration containers than Standard.', '{p}% less loot in exploration containers than Standard.', 'The same loot in containers as Standard.', 'Exploration containers are always empty.'],
      zh: ['探索容器物资比标准多 {p}%。', '探索容器物资比标准少 {p}%。', '探索容器物资与标准相同。', '探索容器永远是空的。'] },
    GroundLoot: { en: ['{p}% more loot on the ground than Standard.', '{p}% less loot on the ground than Standard.', 'The same loot on the ground as Standard.', 'There is never any loot on the ground.'],
      zh: ['地面物资比标准多 {p}%。', '地面物资比标准少 {p}%。', '地面物资与标准相同。', '地上永远不会有物资。'] },
    SeedChance: { en: ['Harvests give seeds {p}% more often than Standard.', 'Harvests give seeds {p}% less often than Standard.', 'Harvests give seeds as often as Standard.'],
      zh: ['收获时获得种子的几率比标准高 {p}%。', '收获时获得种子的几率比标准低 {p}%。', '收获时获得种子的几率与标准相同。'] },
    GrowthTime: { en: ['Crops take {p}% longer to grow than Standard.', 'Crops take {p}% less time to grow than Standard.', 'Crops take as long to grow as Standard.'],
      zh: ['作物生长时间比标准长 {p}%。', '作物生长时间比标准短 {p}%。', '作物生长时间与标准相同。'] },
    // The value weighs prey against an empty trap, so it says more or less often without a share.
    TrapCatch: { en: ['Traps catch prey more often than Standard.', 'Traps catch prey less often than Standard.', 'Traps catch prey as often as Standard.'],
      zh: ['陷阱捕到猎物比标准更频繁。', '陷阱捕到猎物比标准更少。', '陷阱捕到猎物的频率与标准相同。'] },
    TrapInterval: { en: ['Traps take {p}% longer between catches than Standard.', 'Traps take {p}% less time between catches than Standard.', 'Traps take as long between catches as Standard.'],
      zh: ['陷阱两次捕获的间隔比标准长 {p}%。', '陷阱两次捕获的间隔比标准短 {p}%。', '陷阱两次捕获的间隔与标准相同。'] },
    CookTime: { en: ['Cooking takes {p}% longer than Standard.', 'Cooking takes {p}% less time than Standard.', 'Cooking takes as long as Standard.'],
      zh: ['烹饪时间比标准长 {p}%。', '烹饪时间比标准短 {p}%。', '烹饪时间与标准相同。'] },
    TradeValue: { en: ['Goods on trading post shelves cost {p}% more than Standard.', 'Goods on trading post shelves cost {p}% less than Standard.', 'Goods on trading post shelves cost the same as Standard.'],
      zh: ['交易点货架上的货物比标准贵 {p}%。', '交易点货架上的货物比标准便宜 {p}%。', '交易点货架上的货物价格与标准相同。'] },
    TradeDiscount: { en: ['Trading posts give {p}% bigger discounts than Standard.', 'Trading posts give {p}% smaller discounts than Standard.', 'Trading posts give the same discounts as Standard.', 'Trading posts give no discounts.'],
      zh: ['交易点的让利比标准多 {p}%。', '交易点的让利比标准少 {p}%。', '交易点的让利与标准相同。', '交易点不再让利。'] },
    Restock: { en: ['Trading post shelves restock {p}% more goods than Standard.', 'Trading post shelves restock {p}% fewer goods than Standard.', 'Trading post shelves restock as much as Standard.', 'Trading post shelves never restock.'],
      zh: ['交易点货架补货比标准多 {p}%。', '交易点货架补货比标准少 {p}%。', '交易点货架补货与标准相同。', '交易点货架不再补货。'] },
    PlanCost: { en: ['Plans cost {p}% more Planning Points than Standard.', 'Plans cost {p}% fewer Planning Points than Standard.', 'Plans cost as many Planning Points as Standard.', 'Plans cost no Planning Points.'],
      zh: ['规划花费的信念点比标准多 {p}%。', '规划花费的信念点比标准少 {p}%。', '规划花费的信念点与标准相同。', '规划不花信念点。'] },
    HomePower: { en: ['Furniture other than defenses uses {p}% more power than Standard.', 'Furniture other than defenses uses {p}% less power than Standard.', 'Furniture other than defenses uses as much power as Standard.'],
      zh: ['防御设施以外的家具耗电比标准多 {p}%。', '防御设施以外的家具耗电比标准少 {p}%。', '防御设施以外的家具耗电与标准相同。'] },
    DefensePower: { en: ['Defenses use {p}% more power than Standard.', 'Defenses use {p}% less power than Standard.', 'Defenses use as much power as Standard.'],
      zh: ['防御设施耗电比标准多 {p}%。', '防御设施耗电比标准少 {p}%。', '防御设施耗电与标准相同。'] }
  };

  // The panel shows Prep Time as total hours and the weather values as two-way sliders, so their row names say that.
  const LABEL = {
    PrepHours: { en: 'Prep time', zh: '准备时间' },
    HarsherWeather: { en: 'Weather turning harsher or milder', zh: '天气变恶劣或变温和' },
    ClearWeather: { en: 'Bad weather clearing up', zh: '坏天气转晴' }
  };
  const knobLabel = knob => LABEL[knob.key] ? LABEL[knob.key][lang] : knob.name;

  // A player's preset may not take a built-in name, in either language.
  const BUILT_IN_NAMES = ['builder', 'scavenger', 'nightmare', '\u5b89\u5fc3\u5efa\u9020', '\u62fe\u8352\u6c42\u751f', '\u5669\u68a6'];

  const MOD_LOOK = { 'Game Rules': ['GR', '#3c5a2a'], 'Loot Restock': ['LR', '#5a3a1a'], 'Day Length': ['DL', '#30305a'] };

  let lang = 'en';
  let T = TEXT.en;
  let data = null;
  let words = {};
  let knobs = [];
  let rules = [];
  let builtIn = [];
  let yours = [];
  let set = {};
  let waves = null;
  let others = {};
  let pending = null;
  // In the tab: the world's six levels (null for a world without them), and the number of the last change sent.
  let worldLevels = null;
  let sentSeq = 0;
  let isTabListed = false;
  let isRedrawOwed = false;
  let lastLevels = currentLevels();
  let lastExtra = currentExtraLevels();
  let ui = null;
  let isTyping = false;
  let lastNoteId = 0;
  // What the panel showed last time it was drawn: the entry animations play only when that changes, not on every redraw.
  const drawn = { open: false, rail: null, pane: null, toast: null };
  // A press on a slider, so a click near a notch can snap to it while a drag never does.
  let press = null;
  const view = { open: false, tab: 'diff', onlyChanged: false, mod: null, saveName: '', railToTop: false, pasteText: '', pasteNote: null, bad: {}, toast: null, toastTimer: 0 };

  // ---- the plugin's side ----

  function send(verb, payload) {
    const target = (window.top && window.top.vuplex) || window.vuplex;

    if (target) target.postMessage(PREFIX + verb + '|' + payload);
  }

  // Values still waiting for the screen to show their level go too, so leaving the screen before then loses nothing.
  function sendValues() {
    const values = Object.assign({}, waitingValues(), set);

    // The plugin answers with the world as it now is, numbered, so the tab can tell that answer from an older one.
    if (isWorld) return send('world', JSON.stringify({ values, extraWaves: waves, rules: others, levels: worldLevels, seq: ++sentSeq }));

    const held = pending ? pending.levels : lastLevels;

    send('values', JSON.stringify({ values, extraWaves: pending && !pending.done[4] ? pending.waves : waves, rules: others, levels: held }));
  }

  function waitingValues() {
    const out = {};

    if (!pending) return out;

    knobs.forEach(k => { if (!pending.done[k.type] && has(pending.values, k.key)) out[k.key] = pending.values[k.key]; });

    return out;
  }

  // The game sends keys to the page only while it is told a box has focus, and nothing on this screen tells it, so
  // without this a box here takes focus and gets nothing typed. Checked when focus moves and after every redraw, since
  // a redraw or closing the panel takes the box away without a blur.
  function syncTyping() {
    // On the Mods screen the Mod Manager gives the keyboard to a box with focus itself.
    if (isWorld) return;

    const field = doc.activeElement;
    const typing = view.open && !!ui && !!field && (field.tagName === 'INPUT' || field.tagName === 'TEXTAREA') && ui.root.contains(field);

    if (typing === isTyping) return;

    isTyping = typing;
    send('focus', typing ? '1' : '0');
  }

  // ---- values ----

  function currentLevels() {
    if (isWorld) return worldLevels ? worldLevels.slice() : TYPES.map(() => STANDARD);

    const parts = String(screen.selection.levels || '').split(';');

    return TYPES.map(t => {
      const n = Number(parts[t - 1]);

      return n >= 1 && n <= 4 ? n : STANDARD;
    });
  }

  // Hard's extra settings as the screen has them now (Standard off Hard), or in the tab as the world started with them.
  function currentExtraLevels() {
    const world = isWorld && data && data.world ? data.world.extraLevels : null;
    const parts = isWorld ? (Array.isArray(world) ? world : []) : String(screen.selection.levels || '').split(';');

    return EXTRA_TYPES.map((t, i) => {
      const n = Number(isWorld ? parts[i] : parts[t - 1]);

      return n >= 1 && n <= 4 ? n : STANDARD;
    });
  }

  const has = (o, k) => Object.prototype.hasOwnProperty.call(o, k);
  const same = (a, b) => Math.abs(a - b) < 1e-6;
  const isExtraType = type => EXTRA_TYPES.indexOf(type) >= 0;
  const levelOf = type => isExtraType(type) ? lastExtra[type - EXTRA_TYPES[0]] : lastLevels[type - 1];
  // A value set in the plugin's config for every world takes the place of the level's own value.
  const hasGlobal = knob => knob.global !== null && knob.global !== undefined;
  const baseAt = (knob, level) => hasGlobal(knob) ? knob.global : knob.levels[level - 1];
  const base = knob => baseAt(knob, levelOf(knob.type));
  const valueOf = knob => has(set, knob.key) ? set[knob.key] : base(knob);
  const wavesAt = level => data && data.globalWaves !== null && data.globalWaves !== undefined ? data.globalWaves : level >= 3;
  const wavesNow = () => waves === null ? wavesAt(levelOf(4)) : waves;

  // The game stays on Hard until the player picks another page, and while it does the screen names Hard as its preset.
  function isHard() {
    if (isWorld) return false;

    const id = Number(screen.selection.selectedPresetId);

    return (screen.presets || []).some(p => Number(p.presetId) === id && Number(p.isHard) === 1);
  }

  // A world started on Hard keeps Hard's lowest level in the tab, so it stays a Hard world.
  const isHardWorld = () => isWorld && !!(data && data.world && data.world.struggling);
  const isBelowHard = level => level < HARD_MIN_LEVEL && (isHard() || isHardWorld());
  // Only the Hard page on the screen sets a level for Hard's extra settings.
  const canPickExtra = level => !isWorld && level >= HARD_MIN_LEVEL && isHard();

  function tunedIn(type) {
    let n = knobs.filter(k => k.type === type && has(set, k.key)).length;

    if (type === 4 && waves !== null) n++;

    return n;
  }

  const countValues = () => ALL_TYPES.reduce((n, t) => n + tunedIn(t), 0);
  const countRules = () => Object.keys(others).length;

  function snapshot() {
    return { set: Object.assign({}, set), waves, others: Object.assign({}, others), levels: lastLevels.slice(), extra: lastExtra.slice() };
  }

  // Values for a level go in once the screen shows that level; until then a level change is not the player's.
  function restore(snap) {
    set = {};
    waves = null;
    others = Object.assign({}, snap.others);
    startPending({ levels: snap.levels, extraLevels: snap.extra, values: snap.set, waves: snap.waves, exact: true });
  }

  function startPending(p) {
    pending = { levels: p.levels, extraLevels: p.extraLevels || null, values: p.values || {}, waves: p.waves === undefined ? null : p.waves, exact: !!p.exact, done: {} };

    if (isWorld) useLevelsNow();
    else {
      // Hard won't take the lowest level, so the screen moves to its Custom page first, as the arrows would.
      const leavesHard = TYPES.some(t => isBelowHard(p.levels[t - 1]));

      if (leavesHard) gameCore.UnitySendEvent('SELECT_PRESET', { index: -1 });

      TYPES.forEach(t => {
        if (p.levels[t - 1] !== levelOf(t)) gameCore.UnitySendEvent('SET_PARAM', { index: t * 10 + p.levels[t - 1] });
      });

      // Only an undo brings levels for Hard's extra settings, and only while the screen stays on Hard.
      if (pending.extraLevels && !leavesHard) {
        EXTRA_TYPES.forEach((t, i) => {
          const level = pending.extraLevels[i];

          if (level !== levelOf(t) && canPickExtra(level)) gameCore.UnitySendEvent('SET_PARAM', { index: t * 10 + level });
        });
      }
    }

    applyPending();
  }

  // In the tab there is no screen to wait for: the levels change at once. A world without levels keeps its own, and
  // only the values are taken.
  function useLevelsNow() {
    if (worldLevels) worldLevels = pending.levels.slice();
    else pending.levels = lastLevels.slice();

    lastLevels = currentLevels();
  }

  function applyPending() {
    if (!pending) return;

    let waiting = false;

    for (const type of TYPES) {
      if (pending.done[type]) continue;

      if (levelOf(type) !== pending.levels[type - 1]) {
        waiting = true;
        continue;
      }

      pending.done[type] = true;
      knobs.forEach(k => {
        if (k.type === type && has(pending.values, k.key) && !same(pending.values[k.key], base(k))) set[k.key] = pending.values[k.key];
      });

      if (type === 4) setWaves(pending.waves);
    }

    // Hard's extra settings wait for the six: a preset that leaves Hard puts them back at Standard on the way.
    const sixWaiting = waiting;

    EXTRA_TYPES.forEach((type, i) => {
      if (pending.done[type]) return;

      const want = pending.extraLevels ? pending.extraLevels[i] : levelOf(type);

      if (sixWaiting || (levelOf(type) !== want && canPickExtra(want))) {
        waiting = true;
        return;
      }

      pending.done[type] = true;
      knobs.forEach(k => {
        if (k.type === type && has(pending.values, k.key) && !same(pending.values[k.key], base(k))) set[k.key] = pending.values[k.key];
      });
    });

    if (!waiting) pending = null;
  }

  // Extra waves the same as the level gives are not a change.
  function setWaves(choice) {
    waves = choice === null || choice === undefined || choice === wavesAt(levelOf(4)) ? null : choice;
  }

  function onLevels() {
    const levels = currentLevels();
    const before = snapshot();
    const cleared = [];

    TYPES.forEach(t => {
      if (levels[t - 1] === lastLevels[t - 1]) return;

      const loading = pending && pending.levels[t - 1] === levels[t - 1];
      const n = tunedIn(t);

      if (!loading && n > 0) cleared.push({ type: t, n });
      if (!loading) clearType(t);
    });

    const extra = currentExtraLevels();

    EXTRA_TYPES.forEach((t, i) => {
      if (extra[i] === lastExtra[i] || (pending && !pending.done[t])) return;

      const n = tunedIn(t);

      if (n > 0) cleared.push({ type: t, n });

      clearType(t);
    });

    lastLevels = levels;
    lastExtra = extra;
    applyPending();

    if (cleared.length === 1) {
      const c = cleared[0];
      toast(fill(c.n === 1 ? T.levelToast1 : T.levelToast, { type: typeName(c.type), level: levelName(c.type, levelOf(c.type)), n: c.n }), () => restore(before));
    }

    changed();
  }

  function clearType(type) {
    knobs.forEach(k => { if (k.type === type) delete set[k.key]; });

    if (type === 4) waves = null;
  }

  function changed() {
    sendValues();
    render();
    refreshScreen();
  }

  // ---- the game's texts ----

  // The screen's own names, or in the tab the same names read by the plugin from the game's tables.
  function param(type, level) {
    const params = (isWorld ? data && data.params : screen.params) || [];

    return params.find(p => p.paramType === type && p.level === level) || {};
  }

  const typeName = type => param(type, STANDARD).paramName || data.types[type - 1] || '';
  const levelName = (type, level) => param(type, level).levelName || String(level);

  // ---- how a value reads ----

  const trim = v => String(Math.round(v * 100) / 100);
  const fill = (s, o) => s.replace(/\{(\w+)\}/g, (m, k) => has(o, k) ? o[k] : m);
  const esc = s => String(s === null || s === undefined ? '' : s).replace(/[&<>"]/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' })[c]);
  const prepTotal = v => Math.max(0.5, PREP_BASE + v);

  function fmt(knob, v) {
    if (knob.key === 'PrepHours') return trim(prepTotal(v)) + ' h';
    if (knob.key === 'Morale' || knob.key === 'DishQuality') return (v > 0 ? '+' : '') + trim(v);
    if (knob.key === 'HarsherWeather') return (v > 0 ? '+' : '') + Math.round(v * 100) + '%';
    if (knob.key === 'ClearWeather') return Math.round(v * 100) + '%';

    return 'x' + trim(v);
  }

  // The slider and the number box show Prep Time as the total hours, not the hours added.
  const toShown = (knob, v) => knob.key === 'PrepHours' ? PREP_BASE + v : v;
  const fromShown = (knob, v) => knob.key === 'PrepHours' ? v - PREP_BASE : v;
  const shownMin = knob => toShown(knob, knob.min);
  const shownMax = knob => toShown(knob, knob.max);

  function parseShown(knob, text) {
    let n = Number(String(text).replace(/[x\u00d7h%+\s小时]/gi, ''));

    if (!isFinite(n) || String(text).trim() === '') return null;
    if (knob.key === 'HarsherWeather' || knob.key === 'ClearWeather') n = n / 100;

    const v = fromShown(knob, n);

    if (v < knob.min - 1e-9 || v > knob.max + 1e-9) return null;

    return Math.round(Math.round(v / knob.step) * knob.step * 10000) / 10000;
  }

  function sayValue(knob, v) {
    const zh = lang === 'zh';

    if (knob.key === 'PrepHours') return { text: fill(zh ? '灾难前有 {t} 小时准备（标准为 10 小时）。' : '{t} h to get ready before the disaster (Standard: 10 h).', { t: trim(prepTotal(v)) }) };
    if (knob.key === 'Morale') {
      if (same(v, 0)) return { text: zh ? '心态与标准相同。' : 'Morale settles where it does on Standard.' };

      return { text: fill(zh ? (v > 0 ? '心态会稳定在比标准高 {p} 点的位置。' : '心态会稳定在比标准低 {p} 点的位置。') : (v > 0 ? 'Morale settles {p} points higher than Standard.' : 'Morale settles {p} points lower than Standard.'), { p: trim(Math.abs(v)) }) };
    }

    if (knob.key === 'HarsherWeather') {
      if (same(v, 0)) return { text: zh ? '天气不会每天额外变恶劣或变温和。' : 'No daily chance of the weather turning harsher or milder.' };

      return { text: fill(zh ? (v > 0 ? '每天有 {p}% 的几率天气变得更恶劣一级。' : '每天有 {p}% 的几率天气变得更温和一级。') : (v > 0 ? 'Each day there is a {p}% chance the weather turns one step harsher.' : 'Each day there is a {p}% chance the weather turns one step milder.'), { p: Math.round(Math.abs(v) * 100) }) };
    }

    if (knob.key === 'DishQuality') {
      if (same(v, 0)) return { text: zh ? '料理品质与标准相同。' : 'Dishes come out at the same quality as Standard.' };

      return { text: fill(zh ? (v > 0 ? '料理品质比标准高 {p} 点。' : '料理品质比标准低 {p} 点。') : (v > 0 ? 'Dishes come out {p} quality points higher than Standard.' : 'Dishes come out {p} quality points lower than Standard.'), { p: trim(Math.abs(v)) }) };
    }

    if (knob.key === 'ClearWeather') {
      if (same(v, 0)) return { text: zh ? '坏天气没有每天转晴的几率。' : 'Bad weather has no daily chance to clear up.' };

      return { text: fill(zh ? '每天有 {p}% 的几率坏天气转晴。' : 'Each day there is a {p}% chance bad weather clears up.', { p: Math.round(v * 100) }) };
    }

    const lines = SAY[knob.key][lang];
    const standard = knob.levels[STANDARD - 1];

    if (same(v, 0) && lines[3]) return { text: lines[3], warn: knob.key.indexOf('Loot') >= 0 };

    const p = Math.round(Math.abs(v / standard - 1) * 100);

    if (p === 0) return { text: lines[2] };

    return { text: fill(v > standard ? lines[0] : lines[1], { p }) };
  }

  function fineNote(knob) {
    if (hasGlobal(knob)) return fill(T.globalNote, { v: fmt(knob, base(knob)) });

    return fill(T.fineNote, { level: levelName(knob.type, levelOf(knob.type)), v: fmt(knob, base(knob)) });
  }

  function notesFor(knob, v) {
    const notes = [];
    const lo = Math.min.apply(null, knob.levels);
    const hi = Math.max.apply(null, knob.levels);

    if (has(set, knob.key)) notes.push({ cls: 'note', text: fineNote(knob) });
    else if (hasGlobal(knob)) notes.push({ cls: 'note', text: fill(T.fromGlobal, { level: levelName(knob.type, levelOf(knob.type)) }) });
    if (knob.key === 'HordeSize' && v > 2) notes.push({ cls: 'warn', text: T.hordeWarn });
    if ((v < lo - 1e-6 || v > hi + 1e-6) && !(knob.key === 'HordeSize' && v > 2)) notes.push({ cls: 'dim', text: T.past });
    if (knob.key === 'PrepHours') notes.push({ cls: 'dim', text: fill(T.prepRestart, { t: trim(Math.max(0.5, PREP_RESTART_BASE + v)) }) });

    return notes;
  }

  // ---- drawing: the panel ----

  function render() {
    if (!ui) return;

    ui.root.classList.toggle('on', view.open);

    if (!view.open) {
      drawn.open = false;
      syncTyping();
      return;
    }

    const rail = view.tab;
    const paneShown = view.tab + '|' + (view.tab === 'mods' ? view.mod : '');

    ui.root.classList.toggle('enter', !drawn.open);
    ui.root.classList.toggle('rail-in', !drawn.open || drawn.rail !== rail);
    ui.root.classList.toggle('pane-in', !drawn.open || drawn.pane !== paneShown);
    const newToast = !!view.toast && view.toast !== drawn.toast;
    drawn.open = true;
    drawn.rail = rail;
    drawn.pane = paneShown;
    drawn.toast = view.toast;

    const pane = ui.root.querySelector('.pane');
    const keep = pane && pane.dataset.tab === view.tab ? pane.scrollTop : 0;
    const keepRail = ui.root.querySelector('.list') && !view.railToTop ? ui.root.querySelector('.list').scrollTop : 0;
    view.railToTop = false;
    const nValues = countValues();
    const nRules = countRules();
    const focused = doc.activeElement && ui.root.contains(doc.activeElement) && doc.activeElement.dataset.act ? doc.activeElement : null;
    const refocus = focused ? '[data-act="' + focused.dataset.act + '"]' + (focused.dataset.key ? '[data-key="' + focused.dataset.key + '"]' : '') + (focused.dataset.id ? '[data-id="' + focused.dataset.id + '"]' : '') : null;

    ui.root.innerHTML = '<div class="win">'
      + '<span class="corner tl"></span><span class="corner tr"></span><span class="corner bl"></span><span class="corner br"></span>'
      + '<div class="hd"><div class="hd-tabs">'
      + '<div class="hd-title' + (view.tab === 'diff' ? ' on' : '') + '" data-act="tab" data-tab="diff">' + T.tabDiff + (nValues ? ' <i>' + nValues + '</i>' : '') + '</div>'
      + (rules.length ? '<div class="hd-title' + (view.tab === 'mods' ? ' on' : '') + '" data-act="tab" data-tab="mods">' + T.tabMods + (nRules ? ' <i>' + nRules + '</i>' : '') + '</div>' : '')
      + '</div><div class="hd-deco"><span>' + T.deco + '</span><span>' + fill(T.changedN, { n: nValues }) + '</span>' + (nRules ? '<span>' + fill(nRules === 1 && T.rules1 ? T.rules1 : T.rules, { n: nRules }) + '</span>' : '') + '</div><div class="hd-sp"></div>'
      + '<span class="chip' + (view.onlyChanged ? ' on' : '') + '" data-act="only">' + T.onlyChanged + '</span>'
      + (isWorld ? '' : '<div class="hint-k"><span class="kbd">ESC</span> ' + T.close + '</div><div class="close-btn" data-act="close">&#x2715;</div>') + '</div>'
      + '<div class="bd"><div class="rail"><div class="list">' + (view.tab === 'diff' ? presetRail() : modRail()) + '</div>' + (view.tab === 'diff' ? saveBox() + pasteBox() : '') + '</div>'
      + '<div class="pane" data-tab="' + view.tab + '">' + (view.tab === 'diff' ? diffPane() : modsPane()) + '</div></div>'
      + '<div class="ft"><div class="status-dot' + (nValues ? ' warn' : '') + '"></div><div class="ft-t"><span>' + T.score + '</span></div>'
      + '<div class="ft-acts"><span class="key-btn' + (nValues || nRules ? '' : ' dim') + '" data-act="reset-all">' + T.resetAll + '</span>' + (isWorld ? '' : '<span class="key-btn primary" data-act="close">' + T.done + '</span>') + '</div></div>'
      + (view.toast ? toastHtml(newToast ? 'toast new' : 'toast') : '')
      + '</div>';

    ui.root.querySelector('.pane').scrollTop = keep;
    ui.root.querySelector('.list').scrollTop = keepRail;

    // Arrow keys on a slider commit each step; keep the slider focused through the redraw.
    const again = refocus && focused.tagName === 'INPUT' && focused.type === 'range' ? ui.root.querySelector(refocus) : null;

    if (again) again.focus();

    syncTyping();
  }

  function toastHtml(cls) {
    return '<div class="' + cls + '"><span>' + esc(view.toast.text) + '</span>' + (view.toast.undo ? '<span class="' + (cls.indexOf('toast ') === 0 || cls === 'toast' ? 'key-btn' : 'undo') + '" data-act="undo">' + T.undo + '</span>' : '') + '</div>';
  }

  function bars(levels) {
    return '<div class="bars">' + levels.map(l => '<span class="l' + l + '"></span>').join('') + '</div>';
  }

  // A preset keeps the six levels only, so Hard's extra settings are at the level they have now.
  const presetLevel = (p, type) => isExtraType(type) ? levelOf(type) : p.levels[type - 1];

  function presetValue(p, knob) {
    return p.values && has(p.values, knob.key) ? p.values[knob.key] : baseAt(knob, presetLevel(p, knob.type));
  }

  // A saved preset that holds exactly what is set now, other mods' settings included. Its Update button is hidden.
  function sameAsNow(p) {
    const mine = p.rules || {};

    return matches(p) && Object.keys(mine).length === Object.keys(others).length && Object.keys(mine).every(id => has(others, id) && String(others[id]) === String(mine[id]));
  }

  function matches(p) {
    if (p.levels.some((l, i) => l !== lastLevels[i])) return false;
    if (!knobs.every(k => same(presetValue(p, k), valueOf(k)))) return false;

    const pw = p.extraWaves === null || p.extraWaves === undefined ? wavesAt(p.levels[3]) : p.extraWaves;

    return pw === wavesNow();
  }

  function changedIn(p) {
    return knobs.filter(k => !same(presetValue(p, k), baseAt(k, presetLevel(p, k.type)))).length;
  }

  // The game's presets, as the screen lists them: picking one is that preset as it is, a base to fine-tune from.
  function gamePresets() {
    // A world without levels has none of the game's presets to load.
    const all = (isWorld ? worldLevels && data.gamePresets : screen.presets) || [];

    return all.filter(p => p && Array.isArray(p.levels) && p.levels.length === TYPES.length);
  }

  // The player's own presets come first: the list scrolls, and the one just saved should be in sight.
  function presetRail() {
    const games = gamePresets();
    let out = '<div class="grp">' + T.grpYours + '</div>';

    if (!yours.length) out += '<div class="rail-empty">' + T.yoursEmpty + '</div>';

    yours.forEach(p => {
      const nr = p.rules ? Object.keys(p.rules).length : 0;
      const nv = changedIn(p);
      const form = T['pmeta' + (nv === 1 ? 1 : 0) + (nr === 1 ? 1 : 0)] || T.pmeta;
      const meta = nv || nr ? fill(form, { v: nv, r: nr }) : T.pmetaNone;
      out += '<div class="pc' + (matches(p) ? ' sel' : '') + '" data-act="load" data-id="' + esc(p.id) + '">' + bars(p.levels)
        + '<div><div class="pname">' + esc(p.name) + '</div><div class="pmeta">' + esc(meta) + '</div></div>'
        + '<span class="pacts">' + (sameAsNow(p) ? '' : '<span class="pcopy" data-act="update" data-id="' + esc(p.id) + '">' + esc(words.update) + '</span>') + (data.shareCodes ? '<span class="pcopy" data-act="copy" data-id="' + esc(p.id) + '">' + esc(words.copyCode) + '</span>' : '')
        + '<span class="pdel" data-act="delete" data-id="' + esc(p.id) + '" title="' + esc(words['delete']) + '">&#x2715;</span></span></div>';
    });

    if (games.length) out += '<div class="grp">' + T.grpGame + '</div>';

    games.forEach(g => {
      const on = g.levels.every((l, i) => l === lastLevels[i]) && countValues() === 0;
      out += '<div class="pc' + (on ? ' sel' : '') + '" data-act="game" data-id="' + esc(g.presetId) + '">' + bars(g.levels)
        + '<div><div class="pname">' + esc(g.name) + '</div><div class="psub clip">' + esc(g.desc) + '</div></div><span></span></div>';
    });

    out += '<div class="grp">' + T.grpMod + '</div>';

    builtIn.forEach(b => {
      out += '<div class="pc' + (matches(b) ? ' sel' : '') + '" data-act="load" data-id="' + b.id + '">' + bars(b.levels)
        + '<div><div class="pname">' + esc(b.name) + '</div><div class="psub">' + esc(b.desc) + '</div></div>'
        + '<span class="pip bi">' + T.builtIn + '</span></div>';
    });

    return out;
  }

  function saveState() {
    const name = view.saveName.trim();

    if (!name) return { ok: false, cls: '', text: T.saveNote };
    if (BUILT_IN_NAMES.indexOf(name.toLowerCase()) >= 0) return { ok: false, cls: 'warn', text: words.nameTaken };

    const exists = yours.some(p => p.name.toLowerCase() === name.toLowerCase());

    if (!exists && yours.length >= MAX_PRESETS) return { ok: false, cls: 'warn', text: words.full };
    if (exists) return { ok: true, cls: 'note', text: T.replaceNote };

    return { ok: true, cls: '', text: T.saveNote };
  }

  function saveBox() {
    const s = saveState();

    return '<div class="save"><div class="grp" style="padding-left:0;padding-right:0">' + T.grpSave + '</div>'
      + '<div class="save-row"><input class="txt" data-act="save-name" maxlength="40" placeholder="' + esc(words.namePlaceholder) + '" value="' + esc(view.saveName) + '">'
      + '<span class="key-btn primary' + (s.ok ? '' : ' dim') + '" data-act="save">' + esc(words.save) + '</span></div>'
      + '<div class="save-note ' + s.cls + '">' + esc(s.text) + '</div></div>';
  }

  // A pasted code only goes to Yours; loading it is the player's next click, like any other preset.
  function pasteBox() {
    if (!data.shareCodes) return '';

    const note = view.pasteNote;

    return '<div class="save paste"><div class="grp" style="padding-left:0;padding-right:0">' + esc(words.pasteCode) + '</div>'
      + '<div class="save-row"><textarea class="txt code" data-act="paste-text" rows="3" spellcheck="false" placeholder="' + esc(words.pastePlaceholder) + '">' + esc(view.pasteText) + '</textarea>'
      + '<span class="key-btn primary" data-act="paste-add">' + esc(words.add) + '</span></div>'
      + (note ? '<div class="save-note paste-note ' + note.cls + '">' + esc(note.text) + '</div>' : '') + '</div>';
  }

  function diffPane() {
    let out = '';
    let shown = 0;

    if (!view.onlyChanged) out += '<div class="notice"><span class="ico">i</span><div>' + (isWorld ? worldIntro() : T.intro) + '</div></div>';

    out += '<div class="sets">';

    ALL_TYPES.forEach(type => {
      const list = knobs.filter(k => k.type === type && (!view.onlyChanged || has(set, k.key)));
      const showWaves = type === 4 && (!view.onlyChanged || waves !== null);

      if (!list.length && !showWaves) return;

      shown++;
      out += section(type, list, showWaves);
    });

    out += '</div>';

    if (!shown) return '<div class="empty"><div class="big">' + T.emptyBig + '</div>' + T.emptyText + '</div>';

    return out;
  }

  function section(type, list, showWaves) {
    const level = levelOf(type);
    const n = tunedIn(type);
    const isExtra = isExtraType(type);
    // Hard's extra settings have no level 1, and a level only the Hard page on the screen can pick.
    const hasLevels = isExtra || !isWorld || !!worldLevels;
    const canPick = isExtra ? canPickExtra(STANDARD) : hasLevels;
    const seg = (isExtra ? [2, 3, 4] : [1, 2, 3, 4]).map(l => isBelowHard(l)
      ? '<span class="off">' + esc(levelName(type, l)) + '</span>'
      : '<span class="' + (l === level ? 'on' : '') + '" data-act="level" data-type="' + type + '" data-level="' + l + '">' + esc(levelName(type, l)) + '</span>').join('');
    const desc = String(param(type, level).effectDesc || '').replace(/\n/g, ' ');

    return '<div class="sec" id="cdx-sec-' + type + '"><div class="sec-hd"><div class="sec-t">' + esc(typeName(type)) + '</div>' + (canPick ? '<div class="seg lv">' + seg + '</div>' : '') + '</div>'
      + '<div class="sec-sub">' + (hasLevels ? '<span>' + esc(levelName(type, level)) + ': ' + esc(desc) + '</span>' : '')
      + (n ? '<span class="tuned">' + fill(T.tuned, { n }) + '</span><span class="link" data-act="reset-type" data-type="' + type + '">' + T.resetSection + '</span>' : '') + '</div>'
      + restartNote(type) + (isExtra && !canPick ? extraNote(type) : '') + list.map(knobRow).join('') + (showWaves ? wavesRow() : '') + '</div>';
  }

  // Why a section of Hard's extra settings has no level to pick.
  function extraNote(type) {
    const hard = isWorld ? null : (screen.presets || []).find(p => Number(p.isHard) === 1);
    const text = isWorld ? T.extraTab : fill(T.extraOffHard, { page: hard ? hard.name : '', level: levelName(type, STANDARD) });

    return '<div class="sec-sub"><span class="restart">' + esc(text) + '</span></div>';
  }

  // In the tab: what the world being played takes now, and what waits for the next restart.
  function worldIntro() {
    const levels = worldLevels ? fill(T.levelsNote, { siege: esc(typeName(SIEGE_TYPE)), standard: esc(levelName(SIEGE_TYPE, STANDARD)) }) : T.noLevels;

    return T.tabIntro + '<br>' + levels;
  }

  function restartNote(type) {
    const text = !isWorld ? '' : type === FUNDS_TYPE ? T.restartFunds : type === PREP_TYPE ? T.restartPrep : '';

    return text ? '<div class="sec-sub"><span class="restart">' + esc(text) + '</span></div>' : '';
  }

  function knobRow(knob) {
    const v = valueOf(knob);
    const chg = has(set, knob.key);
    const said = sayValue(knob, v);
    const notes = notesFor(knob, v);

    return '<div class="row' + (chg ? ' chg' : '') + '" data-key="' + knob.key + '">'
      + '<div><div class="lab">' + esc(knobLabel(knob)) + '</div>'
      + '<div class="hint say' + (said.warn ? ' warn' : '') + '">' + esc(said.text) + '</div>'
      + notes.map(x => '<div class="hint ' + x.cls + '">' + esc(x.text) + '</div>').join('') + '</div>'
      + '<div class="ctl">' + slider(knob, v) + '<input class="num' + (view.bad[knob.key] ? ' bad' : '') + '" data-act="num" data-key="' + knob.key + '" value="' + esc(view.bad[knob.key] || fmt(knob, v)) + '"></div>'
      + '<div class="reset" data-act="reset-key" data-key="' + knob.key + '" title="' + esc(fineNote(knob)) + '">&#x21BA;</div></div>';
  }

  const pct = (knob, shown) => (shown - shownMin(knob)) / (shownMax(knob) - shownMin(knob));
  const at = p => 'calc(10px + (100% - 20px) * ' + p.toFixed(4) + ')';

  // The fill runs from the middle on a value that goes both ways, from the left on any other.
  function fillStyle(knob, v) {
    const p = pct(knob, toShown(knob, v));

    if (knob.key === 'HarsherWeather') {
      const mid = pct(knob, 0);

      return 'left:' + at(Math.min(p, mid)) + ';width:calc((100% - 20px) * ' + Math.abs(p - mid).toFixed(4) + ')';
    }

    return 'left:0;width:' + at(p);
  }

  function hotZone(knob) {
    if (knob.key === 'HordeSize') return '<span class="hot" style="left:' + at(pct(knob, 2)) + ';right:0"></span>';
    if (knob.key === 'ExplorationLoot' || knob.key === 'GroundLoot') return '<span class="hot" style="left:0;width:' + at(pct(knob, 0.02)) + '"></span>';

    return '';
  }

  function slider(knob, v) {
    const level = levelOf(knob.type);
    const groups = [];

    knob.levels.forEach((lv, i) => {
      // Hard's extra settings have no level 1.
      if (isExtraType(knob.type) && i + 1 < HARD_MIN_LEVEL) return;

      const g = groups.find(x => same(x.v, lv));

      if (g) g.levels.push(i + 1);
      else groups.push({ v: lv, levels: [i + 1] });
    });

    const notches = groups.map(g => {
      const p = pct(knob, toShown(knob, g.v));
      const edge = p < 0.1 ? ' lo' : p > 0.9 ? ' hi' : '';
      const names = g.levels.map(l => levelName(knob.type, l)).join(' \u00b7 ');

      return '<span class="notch' + (g.levels.indexOf(level) >= 0 ? ' cur' : '') + edge + '" data-v="' + g.v + '"'
        + ' data-cur="' + esc(levelName(knob.type, level)) + '" data-l="' + esc(names + ': ' + fmt(knob, g.v)) + '" style="left:' + at(p) + '"></span>';
    }).join('');
    const ends = knob.key === 'HarsherWeather' ? '<div class="ends"><span>' + T.milder + '</span><span>' + T.harsher + '</span></div>' : '';

    return '<div class="slider">' + ends + '<div class="track"><span class="fill" style="' + fillStyle(knob, v) + '"></span>' + hotZone(knob) + '</div>'
      + '<input type="range" data-act="slide" data-key="' + knob.key + '" min="' + shownMin(knob) + '" max="' + shownMax(knob) + '" step="' + knob.step + '" value="' + toShown(knob, v) + '">' + notches + '</div>';
  }

  function wavesRow() {
        const level = levelOf(4);
    const follow = wavesAt(level) ? words.on : words.off;
    const opts = [[null, fill(T.follow, { v: follow })], [true, words.on], [false, words.off]];
    const seg = opts.map(o => '<span class="' + (o[0] === waves ? 'on' : '') + '" data-act="waves" data-v="' + o[0] + '">' + esc(o[1]) + '</span>').join('');
    const hint = waves === null ? fill(T.wavesFollow, { v: follow, level: levelName(4, level) }) : fill(T.fineNote, { level: levelName(4, level), v: follow });

    return '<div class="row' + (waves !== null ? ' chg' : '') + '"><div><div class="lab">' + esc(words.extraWaves) + '</div><div class="hint ' + (waves !== null ? 'note' : 'say') + '">' + esc(hint) + '</div></div>'
      + '<div class="ctl"><div class="seg">' + seg + '</div></div><div class="reset" data-act="waves" data-v="null">&#x21BA;</div></div>';
  }

  // ---- drawing: other mods ----

  function modNames() {
    return rules.map(r => r.mod).filter((m, i, a) => a.indexOf(m) === i);
  }

  function modRail() {
    let out = '<div class="grp">' + T.tabMods + '</div>';

    modNames().forEach(m => {
      const list = rules.filter(r => r.mod === m);
      const nSet = list.filter(r => has(others, r.id)).length;
      const look = MOD_LOOK[m] || [m.slice(0, 2).toUpperCase(), '#444'];
      out += '<div class="mod' + (m === view.mod ? ' sel' : '') + '" data-act="mod" data-mod="' + esc(m) + '"><div class="mono" style="background:' + look[1] + '">' + look[0] + '</div>'
        + '<div><div class="mname">' + esc(m) + '</div><div class="msub">' + fill(list.length === 1 && T.modsSub1 ? T.modsSub1 : T.modsSub, { n: list.length, s: nSet }) + '</div></div>'
        + (nSet ? '<span class="pip chg">' + nSet + '</span>' : '') + '</div>';
    });

    return out;
  }

  const labelOf = key => key.replace(/([a-z])([A-Z])/g, '$1 $2').replace(/ ([A-Z])(?=[a-z])/g, (m, c) => ' ' + c.toLowerCase());

  function globalText(rule) {
    if (rule.kind === 'bool') return rule.global === 'true' ? words.on : words.off;

    return rule.global;
  }

  // The cfg section the rule's setting is in; the mod keeps its sections together in the list.
  const sectionOf = rule => rule.section || rule.mod;

  function modsPane() {
    const list = rules.filter(r => r.mod === view.mod && (!view.onlyChanged || has(others, r.id)));

    if (!list.length) return '<div class="empty"><div class="big">' + T.emptyBig + '</div>' + T.emptyMods + '</div>';

    let out = view.onlyChanged ? '' : '<div class="notice"><span class="ico">i</span><div>' + esc(words.otherHint) + '</div></div>';
    let sectionName = '';

    out += '<div class="sets">';
    list.forEach(r => {
      const section = sectionOf(r);

      if (section !== sectionName) out += (sectionName ? '</div>' : '') + '<div class="sec"><div class="sec-hd"><div class="sec-t">' + esc(section) + '</div></div>';

      sectionName = section;
      out += ruleRow(r);
    });

    return out + '</div></div>';
  }

  function ruleRow(rule) {
    const isSet = has(others, rule.id);
    const g = globalText(rule);
    const bad = view.bad[rule.id];
    const note = bad ? '<div class="hint warn">' + esc(words.badNumber) + '</div>' : '<div class="hint ' + (isSet ? 'note' : 'dim') + '">' + esc(isSet ? fill(T.worldOnly, { g }) : fill(T.usesGlobal, { g })) + '</div>';
    let ctl;
    let chip = '';

    if (rule.kind === 'bool' || rule.kind === 'choice') {
      const opts = [['', words.global + ' (' + g + ')']].concat(rule.kind === 'bool' ? [['true', words.on], ['false', words.off]] : (rule.choices || []).map(c => [c, c]));
      ctl = '<div class="seg">' + opts.map(o => '<span class="' + ((isSet ? others[rule.id] : '') === o[0] ? 'on' : '') + '" data-act="rule" data-id="' + esc(rule.id) + '" data-v="' + o[0] + '">' + esc(o[1]) + '</span>').join('') + '</div>';
    } else {
      const value = isSet ? Number(others[rule.id]) : Number(rule.global);
      const ranged = rule.min !== null && rule.max !== null;
      chip = '<span class="chip' + (isSet ? '' : ' on') + '" data-act="rule" data-id="' + esc(rule.id) + '" data-v="">' + esc(fill(T.globalChip, { g })) + '</span>';
      ctl = (ranged ? ruleSlider(rule, value) : '')
        + '<input class="num' + (bad ? ' bad' : '') + '" data-act="rule-num" data-id="' + esc(rule.id) + '" placeholder="' + esc(rule.global) + '" value="' + esc(bad || (isSet ? others[rule.id] : '')) + '">';
    }

    return '<div class="row' + (isSet ? ' chg' : '') + '"><div><div class="lab">' + esc(labelOf(rule.key)) + chip + '</div>' + (rule.text ? '<div class="hint">' + esc(rule.text) + '</div>' : '') + note + '</div>'
      + '<div class="ctl">' + ctl + '</div><div class="reset" data-act="rule" data-id="' + esc(rule.id) + '" data-v="">&#x21BA;</div></div>';
  }

  const SLIDE = 1000;
  const isWide = rule => rule.kind !== 'int' && rule.min > 0 && rule.max / rule.min >= 20;

  // Where a value sits along a rule's slider, 0 to 1.
  function ruleAt(rule, v) {
    const p = isWide(rule) ? Math.log(v / rule.min) / Math.log(rule.max / rule.min) : (v - rule.min) / (rule.max - rule.min);

    return isFinite(p) ? Math.max(0, Math.min(1, p)) : 0;
  }

  // The value at a slider position, rounded so it reads as a number a person would type.
  function ruleValueAt(rule, pos) {
    const p = pos / SLIDE;

    if (rule.kind === 'int') return Math.round(rule.min + p * (rule.max - rule.min));
    if (isWide(rule)) return Number((rule.min * Math.pow(rule.max / rule.min, p)).toPrecision(2));

    const step = Math.pow(10, Math.floor(Math.log10((rule.max - rule.min) / 100)));

    return Math.round((rule.min + p * (rule.max - rule.min)) / step) * step;
  }

  // Laid out like a difficulty slider, with a mark where the mod's own setting sits.
  function ruleSlider(rule, value) {
    const global = Number(rule.global);
    const inRange = isFinite(global) && global >= rule.min && global <= rule.max;
    const g = ruleAt(rule, global);
    const mark = inRange ? '<span class="notch cur' + (g < 0.1 ? ' lo' : g > 0.9 ? ' hi' : '') + '" style="left:' + at(g) + '" data-cur="' + esc(words.global) + '"></span>' : '';

    return '<div class="slider"><div class="track"><span class="fill" style="left:0;width:' + at(ruleAt(rule, value)) + '"></span></div>' + mark
      + '<input type="range" data-act="rule-slide" data-id="' + esc(rule.id) + '" min="0" max="' + SLIDE + '" step="1" value="' + Math.round(ruleAt(rule, value) * SLIDE) + '"></div>';
  }

  // ---- drawing: the game's screen ----

  function refreshScreen() {
    if (!ui || isWorld) return;

    keepCustom();

    const n = countValues() + countRules();
    ui.open.classList.toggle('on', n > 0);
    ui.open.querySelector('.t').textContent = words.open;
    ui.open.querySelector('.n').textContent = n;

    const tags = doc.querySelector('.ds-tags');

    if (tags && ui.open.previousElementSibling !== tags) tags.after(ui.open);
    else if (!tags && !ui.open.parentNode) doc.body.appendChild(ui.open);

    const typeByName = paramTypesByName();

    doc.querySelectorAll('.ds-tag').forEach(tag => {
      const name = tag.querySelector('.ds-tag-name');
      const t = name ? typeByName.get(name.textContent.trim()) : undefined;
      const n = ALL_TYPES.indexOf(t) >= 0 ? tunedIn(t) : 0;
      let mark = tag.querySelector('.cdx-mark');

      if (!n) {
        if (mark) mark.remove();
        return;
      }

      if (!mark) {
        mark = doc.createElement('div');
        mark.className = 'cdx-mark';
        mark.addEventListener('click', e => { e.stopPropagation(); openAt(Number(mark.dataset.type)); });
        tag.appendChild(mark);
      }

      mark.dataset.type = t;
      mark.textContent = fill(T.tagMark, { n });
    });

    let screenToast = doc.querySelector('.cdx-screen-toast');

    if (view.toast && !view.open) {
      if (!screenToast) {
        screenToast = doc.createElement('div');
        doc.body.appendChild(screenToast);
      }

      screenToast.outerHTML = toastHtml('cdx-screen-toast');
      doc.querySelector('.cdx-screen-toast').addEventListener('click', onClick);
    } else if (screenToast) {
      screenToast.remove();
    }
  }

  // The screen sorts its tags into groups, so a tag's place says nothing about its setting. Its name does.
  function paramTypesByName() {
    const types = new Map();

    (screen.params || []).forEach(p => {
      const name = String(p.paramName || '').trim();

      if (!types.has(name)) types.set(name, p.paramType);
    });

    return types;
  }

  // While any value is fine-tuned the screen shows its Custom page: the world is no longer one of the game's presets.
  // Hard is left alone. The game keeps Hard on until the player picks another page, so showing Custom there would be wrong.
  function keepCustom() {
    const custom = (screen.presets || []).length;

    if (custom > 0 && countValues() > 0 && screen.focusIdx !== custom && !isHard()) screen.focusIdx = custom;
  }

  function toast(text, undo) {
    clearTimeout(view.toastTimer);
    view.toast = { text, undo };
    view.toastTimer = setTimeout(() => { view.toast = null; render(); refreshScreen(); }, 8000);
  }

  function openAt(type) {
    view.open = true;
    view.tab = 'diff';
    view.onlyChanged = false;
    render();
    refreshScreen();

    const sec = ui.root.querySelector('#cdx-sec-' + type);

    if (!sec) return;

    ui.root.querySelector('.pane').scrollTop = sec.offsetTop - 14;
    sec.classList.add('flash');
  }

  // ---- input ----

  function onClick(e) {
    const el = e.target.closest('[data-act]');

    if (!el) return;

    const act = el.dataset.act;
    const knob = knobs.find(k => k.key === el.dataset.key);

    if (act === 'tab') view.tab = el.dataset.tab;
    else if (act === 'only') view.onlyChanged = !view.onlyChanged;
    else if (act === 'close') view.open = false;
    else if (act === 'mod') view.mod = el.dataset.mod;
    else if (act === 'undo') return undoToast();
    else if (act === 'level') return pickLevel(Number(el.dataset.type), Number(el.dataset.level));
    else if (act === 'reset-key') return setKnob(knob, base(knob));
    else if (act === 'reset-type') return resetType(Number(el.dataset.type));
    else if (act === 'reset-all') return resetAll();
    else if (act === 'waves') return setWavesChoice(el.dataset.v);
    else if (act === 'rule') return setRule(el.dataset.id, el.dataset.v);
    else if (act === 'load') return loadPreset(el.dataset.id);
    else if (act === 'game') return loadGamePreset(Number(el.dataset.id));
    else if (act === 'delete') { e.stopPropagation(); return deletePreset(el.dataset.id); }
    else if (act === 'update') { e.stopPropagation(); return updatePreset(el.dataset.id); }
    else if (act === 'copy') { e.stopPropagation(); return copyCode(el.dataset.id); }
    else if (act === 'save') return savePreset();
    else if (act === 'paste-add') return send('paste', JSON.stringify(view.pasteText));
    else return;

    render();
    refreshScreen();
  }

  function undoToast() {
    const undo = view.toast && view.toast.undo;
    clearTimeout(view.toastTimer);
    view.toast = null;

    if (undo) undo();

    changed();
  }

  // On the screen the screen changes the level and tells the panel; in the tab the panel changes the world's level.
  function pickLevel(type, level) {
    if (level === levelOf(type) || isBelowHard(level)) return;
    if (isExtraType(type) && !canPickExtra(level)) return;
    if (!isWorld) return gameCore.UnitySendEvent('SET_PARAM', { index: type * 10 + level });
    if (!worldLevels) return;

    worldLevels[type - 1] = level;
    onLevels();
  }

  function setKnob(knob, v) {
    delete view.bad[knob.key];

    if (same(v, base(knob))) delete set[knob.key];
    else set[knob.key] = v;

    pending = null;
    changed();
  }

  function resetType(type) {
    const before = snapshot();
    clearType(type);
    toast(fill(T.sectionToast, { type: typeName(type), level: levelName(type, levelOf(type)) }), () => restore(before));
    changed();
  }

  function resetAll() {
    const before = snapshot();
    set = {};
    waves = null;
    others = {};
    pending = null;
    toast(T.resetToast, () => restore(before));
    changed();
  }

  function setWavesChoice(v) {
    setWaves(v === 'null' ? null : v === 'true');
    pending = null;
    changed();
  }

  function setRule(id, value) {
    delete view.bad[id];

    if (value === '' || value === null) delete others[id];
    else others[id] = value;

    changed();
  }

  // What the panel held the last time the screen was open this game, so the player can carry on where they left off.
  function restoreHeld(held) {
    if (!held || !Array.isArray(held.levels) || held.levels.length !== TYPES.length) return;

    const values = held.values || {};
    const kept = knownRules(held.rules);
    const heldWaves = held.extraWaves === true || held.extraWaves === false ? held.extraWaves : null;

    if (!Object.keys(values).length && !Object.keys(kept).length && heldWaves === null) return;

    restore({ set: values, waves: heldWaves, others: kept, levels: held.levels });
  }

  function findPreset(id) {
    return builtIn.find(b => b.id === id) || yours.find(p => p.id === id) || null;
  }

  function knownRules(list) {
    const kept = {};

    rules.forEach(r => { if (list && typeof list[r.id] === 'string' && list[r.id] !== '') kept[r.id] = list[r.id]; });

    return kept;
  }

  function loadPreset(id) {
    const p = findPreset(id);

    if (!p) return;

    const before = snapshot();
    set = {};
    waves = null;

    if (p.rules) others = knownRules(p.rules);
    if (id.indexOf('u:') === 0) view.saveName = p.name;

    toast(fill(T.loaded, { name: p.name }), () => restore(before));
    startPending({ levels: p.levels, values: p.values, waves: p.extraWaves });
    changed();
  }

  // The screen's own message for a preset, so its title, text and dots follow, as if picked with its arrows.
  function loadGamePreset(id) {
    const g = gamePresets().find(x => x.presetId === id);

    if (!g) return;

    const before = snapshot();
    set = {};
    waves = null;
    pending = null;
    toast(fill(T.loaded, { name: g.name }), () => restore(before));

    if (isWorld) startPending({ levels: g.levels });
    else gameCore.UnitySendEvent('SELECT_PRESET', { index: g.presetId });

    changed();
  }

  function savePreset() {
    const s = saveState();
    const name = view.saveName.trim();

    if (!s.ok) return;

    const preset = { id: 'u:' + name, name, levels: lastLevels.slice(), values: Object.assign({}, set), extraWaves: waves, rules: Object.assign({}, others) };
    const i = yours.findIndex(p => p.name.toLowerCase() === name.toLowerCase());

    if (i >= 0) yours[i] = preset;
    else yours.push(preset);

    send('save', JSON.stringify({ name, levels: preset.levels, values: preset.values, extraWaves: waves === null ? undefined : waves, rules: preset.rules }));
    view.saveName = '';
    view.railToTop = true;
    toast(fill(T.saved, { name }), null);
    changed();
  }

  // Update writes what is set now into a saved preset under the same name. Undo puts the old one back.
  function updatePreset(id) {
    const i = yours.findIndex(p => p.id === id);

    if (i < 0) return;

    const old = yours[i];
    const preset = { id: old.id, name: old.name, levels: lastLevels.slice(), values: Object.assign({}, set), extraWaves: waves, rules: Object.assign({}, others) };
    const write = p => send('save', JSON.stringify({ name: p.name, levels: p.levels, values: p.values, extraWaves: p.extraWaves === null ? undefined : p.extraWaves, rules: p.rules }));

    yours[i] = preset;
    write(preset);
    toast(fill(T.updated, { name: old.name }), () => {
      const at = yours.findIndex(p => p.id === id);

      if (at >= 0) yours[at] = old;

      write(old);
    });
    changed();
  }

  function deletePreset(id) {
    const i = yours.findIndex(p => p.id === id);

    if (i < 0) return;

    const gone = yours.splice(i, 1)[0];
    send('delete', gone.name);
    toast(fill(T.deleted, { name: gone.name }), () => {
      yours.splice(i, 0, gone);
      send('save', JSON.stringify({ name: gone.name, levels: gone.levels, values: gone.values, extraWaves: gone.extraWaves === null ? undefined : gone.extraWaves, rules: gone.rules }));
    });
    changed();
  }

  // The plugin puts the code on the clipboard and says how it went in a note.
  function copyCode(id) {
    const p = yours.find(x => x.id === id);

    if (p) send('copy', p.name);
  }

  // A note from the plugin is shown once: the data that carries it is sent again with every redraw.
  function takeNote(note, first) {
    if (!note || note.id === lastNoteId) return;

    lastNoteId = note.id;

    if (first) return;
    if (note.kind === 'copy') return toast(note.text, null);

    view.pasteNote = { cls: note.ok ? 'note' : 'warn', text: note.text };

    if (!note.ok) return;

    view.pasteText = '';
    view.railToTop = true;
  }

  // ---- notches ----

  // The notch of this slider within a few px of the pointer, on screen, if there is one.
  function notchNear(input, x) {
    let best = null;
    let gap = 9;

    input.parentNode.querySelectorAll('.notch').forEach(n => {
      const r = n.getBoundingClientRect();
      const d = Math.abs(r.left + r.width / 2 - x);

      if (d < gap) {
        gap = d;
        best = n;
      }
    });

    return best;
  }

  function onPointerDown(e) {
    press = e.target.dataset && e.target.dataset.act === 'slide' ? { key: e.target.dataset.key, x: e.clientX } : null;
  }

  // A click (not a drag) near a notch snaps the value to it. The notches let every press through to the slider, so
  // the handle can always be dragged off one.
  function onPointerUp(e) {
    const p = press;
    press = null;

    const input = e.target.dataset && e.target.dataset.act === 'slide' ? e.target : null;

    if (!p || !input || input.dataset.key !== p.key || Math.abs(e.clientX - p.x) > 3) return;

    const n = notchNear(input, e.clientX);

    // After the slider has sent its own change: redrawing now would pull the slider out while the browser still uses it.
    if (n) setTimeout(() => setKnob(knobs.find(k => k.key === p.key), Number(n.dataset.v)), 0);
  }

  // The notch under the pointer shows its level and value, as a tooltip would.
  function onPointerMove(e) {
    const input = e.target.dataset && e.target.dataset.act === 'slide' ? e.target : null;
    const n = input && !press ? notchNear(input, e.clientX) : null;

    ui.root.querySelectorAll('.notch.near').forEach(x => { if (x !== n) x.classList.remove('near'); });

    if (n) n.classList.add('near');
  }

  // A slider redraws only its own row while it moves, and the whole panel once it is let go.
  function onInput(e) {
    const el = e.target;

    if (el.dataset.act === 'paste-text') {
      view.pasteText = el.value;
      view.pasteNote = null;
      const note = ui.root.querySelector('.paste-note');

      if (note) note.remove();

      return;
    }

    if (el.dataset.act === 'save-name') {
      view.saveName = el.value;
      const s = saveState();
      const note = ui.root.querySelector('.save-note');
      note.className = 'save-note ' + s.cls;
      note.textContent = s.text;
      ui.root.querySelector('[data-act=save]').classList.toggle('dim', !s.ok);
      return;
    }

    if (el.dataset.act === 'rule-slide') {
      const rule = rules.find(r => r.id === el.dataset.id);
      const v = ruleValueAt(rule, Number(el.value));
      const row = el.closest('.row');
      row.querySelector('.num').value = trim(v);
      row.querySelector('.fill').style.width = at(ruleAt(rule, v));
      return;
    }

    if (el.dataset.act !== 'slide') return;

    const knob = knobs.find(k => k.key === el.dataset.key);
    const v = Math.round(fromShown(knob, Number(el.value)) * 10000) / 10000;
    const row = el.closest('.row');
    const said = sayValue(knob, v);
    row.querySelector('.num').value = fmt(knob, v);
    row.querySelector('.fill').setAttribute('style', fillStyle(knob, v));
    row.querySelector('.say').textContent = said.text;
    row.querySelector('.say').classList.toggle('warn', !!said.warn);
    row.classList.toggle('chg', !same(v, base(knob)));
  }

  function onChange(e) {
    const el = e.target;
    const act = el.dataset.act;

    if (act === 'slide') {
      const knob = knobs.find(k => k.key === el.dataset.key);
      return setKnob(knob, Math.round(fromShown(knob, Number(el.value)) * 10000) / 10000);
    }

    if (act === 'num') {
      const knob = knobs.find(k => k.key === el.dataset.key);
      const v = parseShown(knob, el.value);

      if (v === null) {
        view.bad[knob.key] = el.value;
        render();
        return;
      }

      return setKnob(knob, v);
    }

    if (act === 'rule-slide') return setRule(el.dataset.id, trim(ruleValueAt(rules.find(r => r.id === el.dataset.id), Number(el.value))));

    if (act === 'rule-num') {
      const rule = rules.find(r => r.id === el.dataset.id);
      const text = el.value.trim();

      if (text === '') return setRule(rule.id, '');
      if (!okNumber(rule, text)) {
        view.bad[rule.id] = text;
        render();
        return;
      }

      setRule(rule.id, text);
    }
  }

  function okNumber(rule, text) {
    const n = Number(text);

    if (text === '' || !isFinite(n)) return false;
    if (rule.kind === 'int' && Math.floor(n) !== n) return false;
    if (rule.min !== null && n < rule.min) return false;
    if (rule.max !== null && n > rule.max) return false;

    return true;
  }

  function onKey(e) {
    if (!view.open) return;
    // In the tab, Esc is the Mods screen's.
    if (e.key === 'Escape' && isWorld) return;
    if (e.key === 'Escape') {
      view.open = false;
      render();
      refreshScreen();
      return;
    }

    if (e.key === 'Tab' && e.target.classList && e.target.classList.contains('num')) {
      e.preventDefault();
      tabTo(e.target, e.shiftKey ? -1 : 1);
      return;
    }

    if (e.key === 'Enter' && e.target.dataset && e.target.dataset.act === 'save-name') savePreset();
    else if (e.key === 'Enter' && e.target.classList && e.target.classList.contains('num')) e.target.blur();
  }

  // Tab and Shift+Tab go to the next or previous number box. Leaving the box commits it first, and that can redraw the
  // panel, so the next box is found again by name afterwards.
  function tabTo(box, step) {
    const boxes = Array.from(ui.root.querySelectorAll('.pane .num'));
    const next = boxes[boxes.indexOf(box) + step];

    if (!next) return;

    const sel = '.num[data-act="' + next.dataset.act + '"]' + (next.dataset.key ? '[data-key="' + next.dataset.key + '"]' : '') + (next.dataset.id ? '[data-id="' + next.dataset.id + '"]' : '');
    box.blur();
    const again = ui.root.querySelector(sel);

    if (!again) return;

    again.focus();
    again.select();
    again.scrollIntoView({ block: 'nearest' });
  }

  // A click into a box selects what is in it, so typing replaces the number. The press is held back so the browser does
  // not drop the selection when the button comes up. A click in a box that already has focus places the cursor as usual.
  function onMouseDown(e) {
    const box = e.target;

    if (!box.classList || !box.classList.contains('num') || doc.activeElement === box) return;

    e.preventDefault();
    box.focus();
    box.select();
  }

  // ---- the screen's own buttons ----

  // Picking one of the game's presets (arrows, dots or Restore Defaults) means that preset as it is, so tuned values go,
  // with an Undo.
  function pickedPresetIndex(target) {
    const custom = (screen.presets || []).length;
    const pages = custom + 1;

    if (!custom) return -1;
    if (target.closest('.ds-corner-btn.right')) return screen.presets.findIndex(p => p.isDefault === 1);

    const arrow = target.closest('.ds-hero-arrow');

    if (arrow) {
      const dir = arrow.parentNode.firstElementChild === arrow ? -1 : 1;
      const next = (screen.focusIdx + dir + pages) % pages;

      return next === custom ? -1 : next;
    }

    const dot = target.closest('.ds-dot');

    if (dot) {
      const i = Array.prototype.indexOf.call(dot.parentNode.children, dot);

      return i === custom ? -1 : i;
    }

    return -1;
  }

  function onScreenClick(e) {
    const target = e.target;

    if (!target || !target.closest || target.closest('#cdx')) return;

    const index = pickedPresetIndex(target);
    const n = countValues();

    if (index < 0 || n === 0) return;

    const before = snapshot();
    set = {};
    waves = null;
    pending = null;
    toast(fill(n === 1 ? T.presetToast1 : T.presetToast, { name: screen.presets[index].name, n }), () => restore(before));
    sendValues();
    refreshScreen();
  }

  // The window, rail, rows and controls copy the Mod Manager's look; the two additions to the game's screen copy the
  // game's buttons.
  const SCREEN_STYLE = `
/* ---- on the game's screen ---- */
.ds-tags { margin-bottom: 64px; }
.cdx-open { display: flex; align-items: center; gap: 12px; margin-bottom: 44px; padding: 10px 26px; cursor: pointer; border: 1px solid rgba(255, 179, 0, 0.35); border-radius: 3px; background: rgba(255, 179, 0, 0.05); color: #cfc9bd; font-size: 16px; letter-spacing: 3px; text-shadow: none; transition: border-color .18s, background .18s, color .18s; opacity: 0; animation: contentRiseIn 0.45s ease-out 0.44s forwards; }
.cdx-open:hover { border-color: var(--accent-light); background: rgba(255, 179, 0, 0.12); color: #fff; }
.cdx-open .gear { color: var(--accent-color); font-size: 18px; }
.cdx-open .n { display: none; padding: 2px 9px; border-radius: 2px; background: var(--accent-color); color: var(--text-on-accent); font-size: 13px; font-weight: 800; letter-spacing: 1px; }
.cdx-open.on { border-color: var(--accent-color); color: var(--accent-light); }
.cdx-open.on .n { display: inline-block; }
.cdx-mark { position: absolute; left: 50%; top: calc(100% + 2px); transform: translateX(-50%); white-space: nowrap; cursor: pointer; padding: 2px 8px; font-size: 12px; letter-spacing: 1px; color: var(--accent-color); border-radius: 2px; text-shadow: 0 0 8px rgba(255, 179, 0, 0.35); }
.cdx-mark:hover { background: rgba(255, 179, 0, 0.14); color: #fff; }
.ds-tag:hover .cdx-mark { opacity: 0; pointer-events: none; }
.cdx-screen-toast { position: fixed; left: 50%; bottom: 112px; transform: translateX(-50%); z-index: 50; display: flex; align-items: center; gap: 16px; max-width: 980px; padding: 10px 12px 10px 18px; background: rgba(10, 12, 16, 0.96); border: 1px solid rgba(255, 179, 0, 0.45); border-radius: 3px; color: #e8e6e0; font-size: 15px; letter-spacing: .5px; text-shadow: none; box-shadow: 0 10px 30px rgba(0, 0, 0, 0.7); animation: cdx-rise .25s both; }
.cdx-screen-toast .undo { cursor: pointer; padding: 5px 14px; border: 1px solid var(--accent-color); border-radius: 2px; color: var(--accent-light); white-space: nowrap; }
.cdx-screen-toast .undo:hover { background: rgba(255, 179, 0, 0.18); color: #fff; }
@keyframes cdx-rise { from { opacity: 0; transform: translate(-50%, 8px); } }
`;

  const PANEL_STYLE = `
/* ---- the panel: the Mod Manager window ---- */
#cdx { --amber: #EBA308; --teal: #8fc7bf; --red: #ff5a5a; --ink: #121214; --line: rgba(255,255,255,0.08); --mono: Consolas, "Cascadia Mono", monospace; --display: Impact, "Arial Black", "Microsoft YaHei", sans-serif; --body: "Microsoft YaHei", "Noto Sans SC", sans-serif;
  position: fixed; inset: 0; z-index: 60; display: none; align-items: center; justify-content: center; background: rgba(0,0,0,0.6); font-family: var(--body); color: #ddd; text-shadow: none; user-select: none; }
#cdx.on { display: flex; }
#cdx * { box-sizing: border-box; }
#cdx input { user-select: text; }
#cdx .win { position: relative; width: min(1640px, 96vw); height: min(940px, 92vh); display: grid; grid-template-rows: 70px 1fr 56px; background: var(--ink); background-image: linear-gradient(rgba(255,255,255,0.02) 1px, transparent 1px), linear-gradient(90deg, rgba(255,255,255,0.02) 1px, transparent 1px); background-size: 20px 20px; border: 1px solid #3a3a3a; box-shadow: 0 30px 80px rgba(0,0,0,0.85), 0 0 0 1px rgba(255,255,255,0.05); }
#cdx.enter .win { animation: cdx-pop .3s cubic-bezier(.2,.8,.2,1); }
@keyframes cdx-pop { from { transform: scale(.96); } }
#cdx .corner { position: absolute; width: 18px; height: 18px; border-color: #777; border-style: solid; pointer-events: none; z-index: 5; }
#cdx .corner.tl { top: -1px; left: -1px; border-width: 2px 0 0 2px; }
#cdx .corner.tr { top: -1px; right: -1px; border-width: 2px 2px 0 0; }
#cdx .corner.bl { bottom: -1px; left: -1px; border-width: 0 0 2px 2px; }
#cdx .corner.br { bottom: -1px; right: -1px; border-width: 0 2px 2px 0; }

#cdx .hd { display: flex; align-items: center; gap: 22px; padding: 0 30px; background: rgba(255,255,255,0.03); border-bottom: 1px solid rgba(255,255,255,0.1); }
#cdx .hd-tabs { display: flex; align-items: center; gap: 28px; }
#cdx .hd-title { font-family: var(--display); font-size: 2.3rem; color: #fff; letter-spacing: 3px; line-height: 1; cursor: pointer; transition: color .2s; display: flex; align-items: center; gap: 10px; }
#cdx .hd-title:not(.on) { color: #555; }
#cdx .hd-title:not(.on):hover { color: #999; }
#cdx .hd-title i { font-style: normal; font-family: var(--mono); font-size: .85rem; letter-spacing: 0; color: #111; background: var(--amber); border-radius: 3px; padding: 2px 7px; }
#cdx .hd-title:not(.on) i { background: #6a5410; color: #ddd; }
#cdx .hd-deco { font-family: var(--mono); font-size: .85rem; color: var(--amber); opacity: .75; letter-spacing: 1px; display: flex; gap: 14px; }
#cdx .hd-deco b { color: #fff; font-weight: 400; opacity: .8; }
#cdx .hd-sp { flex: 1; }
#cdx .hint-k { font-family: var(--mono); font-size: .8rem; color: #666; display: flex; gap: 8px; align-items: center; }
#cdx .kbd { font-family: var(--mono); font-size: .8rem; color: #aaa; border: 1px solid #555; border-bottom-width: 2px; border-radius: 3px; padding: 1px 7px; }
#cdx .close-btn { cursor: pointer; font-size: 1.7rem; color: #888; transition: color .2s; line-height: 1; padding: 4px; }
#cdx .close-btn:hover { color: #fff; }

#cdx .lab .chip { margin-left: 12px; vertical-align: 2px; font-size: .7rem; padding: 2px 7px; letter-spacing: .8px; }
#cdx .chip { font-family: var(--mono); font-size: .78rem; letter-spacing: 1px; padding: 4px 9px; border: 1px solid rgba(255,255,255,0.12); color: #999; border-radius: 2px; cursor: pointer; text-transform: uppercase; display: inline-flex; gap: 6px; align-items: center; white-space: nowrap; }
#cdx .chip:hover { border-color: rgba(235,163,8,0.6); color: #ddd; }
#cdx .chip.on { background: rgba(235,163,8,0.15); border-color: var(--amber); color: var(--amber); }
#cdx .chip i { font-style: normal; color: #fff; opacity: .55; }

#cdx .bd { display: grid; grid-template-columns: 400px 1fr; min-height: 0; }
#cdx .rail { display: flex; flex-direction: column; min-height: 0; border-right: 1px solid var(--line); background: rgba(0,0,0,0.25); }
#cdx .list { overflow-y: auto; flex: 1; padding: 8px 0 20px; }
#cdx .list::-webkit-scrollbar, #cdx .pane::-webkit-scrollbar { width: 6px; }
#cdx .list::-webkit-scrollbar-thumb, #cdx .pane::-webkit-scrollbar-thumb { background: rgba(235,163,8,0.35); border-radius: 3px; }
#cdx .list::-webkit-scrollbar-track, #cdx .pane::-webkit-scrollbar-track { background: rgba(255,255,255,0.03); }
#cdx .grp { font-family: var(--mono); font-size: .75rem; color: var(--amber); opacity: .75; letter-spacing: 3px; text-transform: uppercase; display: flex; align-items: center; gap: 10px; padding: 14px 18px 6px; }
#cdx .grp::after { content: ""; flex: 1; height: 1px; background: linear-gradient(90deg, rgba(235,163,8,0.25), transparent); }

/* Preset cards in the rail: a Mod Manager list row with the six levels drawn as bars. */
#cdx .pc { position: relative; display: grid; grid-template-columns: 52px 1fr auto; gap: 14px; align-items: center; padding: 10px 16px 10px 15px; border-left: 3px solid transparent; cursor: pointer; transition: background .15s; }
#cdx .pc:hover { background: linear-gradient(90deg, rgba(235,163,8,0.07), transparent); }
#cdx .pc.sel { border-left-color: var(--amber); background: linear-gradient(90deg, rgba(235,163,8,0.16), transparent 90%); }
#cdx.rail-in .pc, #cdx.rail-in .mod { animation: cdx-rin .35s both; }
@keyframes cdx-rin { from { opacity: 0; transform: translateX(-10px); } }
#cdx .bars { width: 52px; height: 40px; display: flex; align-items: flex-end; gap: 3px; padding: 5px 5px 4px; border: 1px solid rgba(255,255,255,0.14); border-radius: 3px; background: rgba(0,0,0,0.35); }
#cdx .bars span { flex: 1; border-radius: 1px; }
#cdx .bars .l1 { height: 25%; background: var(--teal); }
#cdx .bars .l2 { height: 50%; background: #8a8a8a; }
#cdx .bars .l3 { height: 75%; background: var(--amber); }
#cdx .bars .l4 { height: 100%; background: var(--red); }
#cdx .pname { font-size: 1.02rem; font-weight: 700; color: #ddd; letter-spacing: .5px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
#cdx .pc.sel .pname { color: #fff; }
#cdx .psub { font-size: .8rem; color: #7d7d7d; line-height: 1.4; margin-top: 2px; }
#cdx .psub.clip { display: -webkit-box; -webkit-line-clamp: 2; -webkit-box-orient: vertical; overflow: hidden; }
#cdx .pmeta { font-family: var(--mono); font-size: .72rem; color: #6f6f6f; letter-spacing: .5px; margin-top: 3px; }
#cdx .pip { font-family: var(--mono); font-size: .7rem; line-height: 1; padding: 3px 5px; border-radius: 2px; letter-spacing: .5px; white-space: nowrap; }
#cdx .pip.bi { color: #aaa; border: 1px solid #666; }
#cdx .pip.chg { color: var(--amber); border: 1px solid rgba(235,163,8,0.45); }
#cdx .pdel { width: 26px; height: 26px; display: grid; place-items: center; border-radius: 2px; color: #777; font-size: .95rem; opacity: 0; transition: opacity .15s, color .15s, background .15s; }
#cdx .pc:hover .pdel { opacity: 1; }
#cdx .pdel:hover { color: #ff6b6b; background: rgba(200,50,50,0.15); }
#cdx .pacts { display: flex; align-items: center; gap: 4px; }
#cdx .pcopy { font-family: var(--mono); font-size: .72rem; letter-spacing: 1px; color: #999; padding: 4px 8px; border: 1px solid rgba(255,255,255,0.12); border-radius: 2px; white-space: nowrap; opacity: 0; transition: opacity .15s, color .15s, border-color .15s; }
#cdx .pc:hover .pcopy { opacity: 1; }
#cdx .pcopy:hover { color: var(--amber); border-color: var(--amber); }
#cdx .paste .save-row { align-items: flex-start; }
#cdx textarea.txt { resize: none; font: 400 .8rem var(--mono); line-height: 1.4; word-break: break-all; }
#cdx .rail-empty { padding: 6px 18px 10px 21px; font-size: .86rem; color: #666; line-height: 1.5; }
#cdx .save { padding: 4px 18px 18px; border-top: 1px solid var(--line); }
#cdx .save-row { display: flex; gap: 8px; margin-top: 4px; }
#cdx .save-row .txt { flex: 1; }
#cdx .save-note { font-size: .8rem; color: #777; line-height: 1.45; margin-top: 8px; }
#cdx .save-note.warn { color: var(--red); opacity: .9; }
#cdx .save-note.note { color: var(--teal); }

/* Mod rows in the Other mods rail. */
#cdx .mod { position: relative; display: grid; grid-template-columns: 40px 1fr auto; gap: 12px; align-items: center; padding: 8px 16px 8px 15px; border-left: 3px solid transparent; cursor: pointer; transition: background .15s; }
#cdx .mod:hover { background: linear-gradient(90deg, rgba(235,163,8,0.07), transparent); }
#cdx .mod.sel { border-left-color: var(--amber); background: linear-gradient(90deg, rgba(235,163,8,0.16), transparent 90%); }
#cdx .mono { width: 40px; height: 40px; display: grid; place-items: center; font-family: var(--display); font-size: 1.05rem; letter-spacing: 1px; color: #fff; border: 1px solid rgba(255,255,255,0.14); border-radius: 3px; text-shadow: 0 1px 2px rgba(0,0,0,0.6); }
#cdx .mname { font-size: 1.02rem; font-weight: 700; color: #ddd; letter-spacing: .5px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
#cdx .mod.sel .mname { color: #fff; }
#cdx .msub { font-family: var(--mono); font-size: .75rem; color: #6f6f6f; letter-spacing: .5px; margin-top: 2px; white-space: nowrap; }

#cdx .pane { overflow-y: auto; min-height: 0; position: relative; }
#cdx.pane-in .pane > * { animation: cdx-pin .3s both; }
@keyframes cdx-pin { from { opacity: 0; transform: translateY(6px); } }
#cdx .sets { padding: 6px 40px 40px; }
#cdx .notice { margin: 22px 40px 0; padding: 14px 18px; border: 1px dashed rgba(255,255,255,0.15); color: #999; font-size: .95rem; line-height: 1.6; display: flex; gap: 14px; align-items: flex-start; }
#cdx .notice b { color: #ddd; font-weight: 700; }
#cdx .notice .ico { font-family: var(--mono); color: var(--amber); font-size: 1.1rem; }
#cdx .empty { padding: 70px 40px; text-align: center; color: #777; }
#cdx .empty .big { font-family: var(--display); font-size: 2rem; color: #555; letter-spacing: 3px; margin-bottom: 10px; }

/* A section per difficulty setting: its title, the game's four levels, the game's line for the level. */
#cdx .sec { margin-top: 26px; scroll-margin-top: 14px; }
#cdx .sec.flash { animation: cdx-flash 1.1s ease-out; }
@keyframes cdx-flash { from { background: rgba(143,199,191,0.14); } to { background: transparent; } }
#cdx .sec-hd { display: flex; align-items: center; gap: 16px; }
#cdx .sec-t { flex: 1; font-family: var(--mono); font-size: .78rem; color: var(--amber); opacity: .75; letter-spacing: 3px; text-transform: uppercase; display: flex; align-items: center; gap: 10px; }
#cdx .sec-t::after { content: ""; flex: 1; height: 1px; background: linear-gradient(90deg, rgba(235,163,8,0.25), transparent); }
#cdx .sec-sub { display: flex; align-items: baseline; gap: 14px; margin: 6px 0 2px; padding-left: 18px; font-size: .86rem; color: var(--teal); }
#cdx .sec-sub .tuned { color: var(--amber); font-family: var(--mono); font-size: .78rem; letter-spacing: 1px; }
#cdx .sec-sub .link { cursor: pointer; color: #888; font-family: var(--mono); font-size: .78rem; letter-spacing: 1px; }
#cdx .sec-sub .link:hover { color: var(--amber); }
#cdx .sec-sub .restart { color: #b9a77a; font-size: .82rem; }
#cdx .seg { display: flex; flex-wrap: wrap; max-width: 100%; border: 1px solid #444; border-radius: 3px; overflow: hidden; }
#cdx .seg span { flex: 1 0 auto; text-align: center; font-family: var(--mono); font-size: .85rem; padding: 5px 12px; color: #888; cursor: pointer; white-space: nowrap; box-shadow: 0 -1px 0 #333; transition: background .15s, color .15s; }
#cdx .seg span + span { border-left: 1px solid #333; }
#cdx .seg span:hover { color: #ddd; background: rgba(255,255,255,0.04); }
#cdx .seg span.on { background: rgba(235,163,8,0.18); color: var(--amber); }
#cdx .seg span.off, #cdx .seg span.off:hover { color: #444; background: none; cursor: default; }
#cdx .seg.lv span { font-family: var(--body); font-size: .86rem; padding: 5px 14px; }

#cdx .row { position: relative; display: grid; grid-template-columns: minmax(0, 1fr) minmax(360px, 42%) 34px; gap: 22px; align-items: center; padding: 14px 10px 14px 18px; border-bottom: 1px solid rgba(255,255,255,0.035); transition: background .15s; }
#cdx .row:hover { background: rgba(255,255,255,0.025); }
#cdx .row.chg::before { content: ""; position: absolute; left: 0; top: 12px; bottom: 12px; width: 3px; background: var(--amber); box-shadow: 0 0 8px rgba(235,163,8,0.6); }
#cdx .lab { font-size: 1.05rem; font-weight: 700; color: #ddd; letter-spacing: .5px; }
#cdx .hint { font-size: .86rem; color: rgba(200,200,200,0.6); letter-spacing: .3px; margin-top: 3px; line-height: 1.45; white-space: pre-line; }
#cdx .hint.say { color: #c8c2b4; font-size: .92rem; }
#cdx .hint.note { color: var(--teal); }
#cdx .hint.warn { color: var(--red); opacity: .9; }
#cdx .hint.dim { color: #777; }
#cdx .ctl { min-width: 0; display: flex; justify-content: flex-end; align-items: center; gap: 14px; }
#cdx .reset { width: 30px; height: 30px; display: grid; place-items: center; border-radius: 2px; color: var(--amber); cursor: pointer; opacity: 0; pointer-events: none; transition: opacity .15s, background .15s; font-size: 1.15rem; }
#cdx .row.chg .reset { opacity: .8; pointer-events: auto; }
#cdx .reset:hover { background: rgba(235,163,8,0.15); opacity: 1; }
#cdx .num { width: 104px; background: #000; border: 1px solid #444; border-radius: 3px; color: var(--amber); font: 700 .98rem var(--mono); text-align: right; padding: 6px 9px; outline: none; }
#cdx .row:not(.chg) .num { color: #ccc; }
#cdx .num:focus, #cdx .txt:focus { border-color: var(--amber); box-shadow: 0 0 10px rgba(235,163,8,0.2); }
#cdx .num::selection, #cdx .txt::selection { background: var(--amber); color: #000; }
#cdx .num.bad { border-color: var(--red); color: var(--red); }
#cdx .txt { width: 100%; background: #000; border: 1px solid #444; border-radius: 3px; color: #eee; font: 700 .95rem var(--body); padding: 7px 10px; outline: none; }
#cdx .txt::placeholder { color: #666; font-weight: 400; }
#cdx .key-btn { font-family: var(--mono); cursor: pointer; padding: 7px 14px; background: rgba(255,255,255,0.05); border: 1px solid rgba(255,255,255,0.15); color: #ccc; font-size: .85rem; letter-spacing: 1px; transition: all .15s; border-radius: 2px; white-space: nowrap; }
#cdx .key-btn:hover { background: rgba(235,163,8,0.15); border-color: var(--amber); color: var(--amber); }
#cdx .key-btn.primary { background: rgba(235,163,8,0.18); border-color: var(--amber); color: var(--amber); }
#cdx .key-btn.primary:hover { background: rgba(235,163,8,0.32); color: #fff; }
#cdx .key-btn.dim { opacity: .4; pointer-events: none; }

/* The slider: the Mod Manager's, with the game's four levels marked on the track. */
#cdx .slider { position: relative; flex: 1; height: 44px; display: flex; align-items: center; }
#cdx .slider input[type=range] { -webkit-appearance: none; appearance: none; width: 100%; height: 20px; margin: 0; border-radius: 4px; cursor: pointer; outline: none; position: relative; z-index: 2; background: transparent; }
#cdx .slider input[type=range]::-webkit-slider-thumb { -webkit-appearance: none; width: 20px; height: 20px; border-radius: 50%; background: #fff; box-shadow: 0 0 8px rgba(0,0,0,0.6); transition: transform .1s; }
#cdx .slider input[type=range]::-webkit-slider-thumb:hover { transform: scale(1.15); }
#cdx .slider input[type=range]::-moz-range-thumb { width: 20px; height: 20px; border: 0; border-radius: 50%; background: #fff; box-shadow: 0 0 8px rgba(0,0,0,0.6); }
#cdx .track { position: absolute; left: 0; right: 0; top: 50%; height: 8px; margin-top: -4px; border-radius: 4px; background: #444; overflow: hidden; z-index: 0; }
#cdx .track .fill { position: absolute; top: 0; bottom: 0; background: var(--amber); }
#cdx .row:not(.chg) .track .fill { background: #9a8a5c; }
#cdx .track .hot { position: absolute; top: 0; bottom: 0; background: repeating-linear-gradient(135deg, rgba(255,90,90,0.55) 0 4px, rgba(255,90,90,0.15) 4px 8px); }
#cdx .notch { position: absolute; top: 50%; z-index: 1; width: 2px; height: 16px; margin: -8px 0 0 -1px; background: #777; pointer-events: none; }
#cdx .notch::after { content: attr(data-cur); position: absolute; top: 19px; left: 50%; transform: translateX(-50%); padding: 0 4px; font-size: .72rem; color: #888; white-space: nowrap; letter-spacing: .3px; opacity: 0; transition: opacity .15s; pointer-events: none; }
#cdx .notch.lo::after { left: -4px; transform: none; }
#cdx .notch.hi::after { left: auto; right: -4px; transform: none; }
#cdx .notch.cur { background: var(--amber); box-shadow: 0 0 6px rgba(235,163,8,0.7); }
#cdx .notch.cur::after { opacity: 1; color: var(--amber); }
#cdx .notch.near { background: #fff; }
#cdx .notch.near::after { content: attr(data-l); opacity: 1; color: #fff; background: #161616; }
#cdx .ends { position: absolute; left: 0; right: 0; top: -2px; display: flex; justify-content: space-between; font-size: .7rem; color: #666; letter-spacing: 1px; pointer-events: none; }

#cdx .ft { display: flex; align-items: center; gap: 16px; padding: 0 24px 0 26px; background: rgba(0,0,0,0.35); border-top: 1px solid rgba(255,255,255,0.06); }
#cdx .status-dot { flex-shrink: 0; width: 7px; height: 7px; background: var(--teal); border-radius: 50%; box-shadow: 0 0 5px var(--teal); }
#cdx .status-dot.warn { background: var(--amber); box-shadow: 0 0 5px var(--amber); }
#cdx .ft-t { flex: 1; min-width: 0; font-family: var(--mono); font-size: .85rem; color: #999; letter-spacing: .5px; display: flex; gap: 18px; align-items: center; }
#cdx .ft-t b { color: #fff; font-weight: 400; }
#cdx .ft-t em { color: var(--amber); font-style: normal; }
#cdx .ft-acts { display: flex; gap: 10px; }
#cdx .ft .key-btn { padding: 6px 14px; font-size: .82rem; }

#cdx .toast { position: absolute; left: 50%; bottom: 74px; transform: translateX(-50%); display: flex; align-items: center; gap: 16px; max-width: 1100px; background: #0d1716; border: 1px solid var(--teal); color: #cfe; padding: 9px 10px 9px 18px; font-size: .95rem; z-index: 40; box-shadow: 0 10px 30px rgba(0,0,0,0.7); }
#cdx .toast.new { animation: cdx-pin .25s both; }
#cdx .toast .key-btn { padding: 4px 12px; font-size: .8rem; border-color: var(--teal); color: var(--teal); }
`;

  // In the tab the panel sits inside the Mod Manager's window, whose own rules (on #slmm) reach the panel's classes,
  // so each panel rule is made stronger than theirs, and TAB_STYLE undoes what still gets through.
  const TAB_STYLE = `
#slmm #cdx.in-mm { position: relative; inset: auto; z-index: auto; display: block; background: none; }
#slmm #cdx.in-mm .win { width: 100%; height: 628px; box-shadow: none; animation: none; }
#slmm #cdx.in-mm .bd { grid-template-columns: 320px 1fr; }
#slmm #cdx.in-mm .slider { gap: 0; }
#slmm #cdx.in-mm .lab { display: block; }
#slmm #cdx.in-mm:not(.pane-in) .pane > *, #slmm #cdx.in-mm:not(.rail-in) .mod { animation: none; }
`;

  function build() {
    const styleId = isWorld ? 'cdx-tab-style' : 'cdx-style';

    if (!doc.getElementById(styleId)) {
      const style = doc.createElement('style');
      style.id = styleId;
      style.textContent = isWorld ? PANEL_STYLE.replace(/#cdx/g, '#slmm #cdx') + TAB_STYLE : SCREEN_STYLE + PANEL_STYLE;
      doc.head.appendChild(style);
    }

    // The tab is built once: the Mod Manager holds on to it between redraws.
    if (isWorld && ui) return;

    if (ui) {
      ui.root.remove();
      ui.open.remove();
    }

    ui = {};

    if (!isWorld) {
      ui.open = doc.createElement('div');
      ui.open.className = 'cdx-open';
      ui.open.innerHTML = '<span class="gear">&#x2699;</span><span class="t"></span><span class="n"></span>';
      ui.open.addEventListener('click', () => { view.open = true; render(); refreshScreen(); });
    }

    ui.root = doc.createElement('div');
    ui.root.id = 'cdx';

    if (isWorld) ui.root.className = 'in-mm';

    ui.root.addEventListener('click', e => {
      if (e.target === ui.root && !isWorld) {
        view.open = false;
        render();
        refreshScreen();
        return;
      }

      onClick(e);
    });
    // Enter in the paste box is a line break, never a key for the panel or the screen behind it.
    ui.root.addEventListener('keydown', e => { if (e.key === 'Enter' && e.target.dataset && e.target.dataset.act === 'paste-text') e.stopPropagation(); });
    ui.root.addEventListener('input', onInput);
    ui.root.addEventListener('change', onChange);
    ui.root.addEventListener('pointerdown', onPointerDown);
    ui.root.addEventListener('mousedown', onMouseDown);
    ui.root.addEventListener('pointerup', onPointerUp);
    ui.root.addEventListener('pointermove', onPointerMove);
    ui.root.addEventListener('pointerleave', onPointerMove);

    // Focus has settled only after the event: in focusout, activeElement is still the box being left.
    const syncLater = () => setTimeout(syncTyping, 0);

    ui.root.addEventListener('focusin', syncLater);
    ui.root.addEventListener('focusout', syncLater);

    if (!isWorld) {
      doc.body.appendChild(ui.root);
      return;
    }

    // The Mod Manager places the tab when it is shown. Keys reach the tab only while it is on the screen.
    ui.root.addEventListener('keydown', onKey);
    ui.root.addEventListener('focusout', () => setTimeout(redrawIfOwed, 0));

    // A click can redraw the panel, which takes the clicked node out of the page before the event reaches the Mod
    // Manager. It then cannot tell the click came from this tab and acts on our data-act names as its own (a
    // data-act="tab" click switched its tab). Our events stop here.
    ['click', 'change', 'input', 'mousedown', 'mouseup'].forEach(type => ui.root.addEventListener(type, e => e.stopPropagation()));
  }

  if (!isWorld) {
    doc.addEventListener('click', onScreenClick, true);
    doc.addEventListener('keydown', onKey);
    Vue.watch(() => screen.selection.levels, onLevels);
    Vue.watch(() => [screen.focusIdx, (screen.params || []).length, (screen.presets || []).length], () => { render(); refreshScreen(); }, { flush: 'post' });
  }

  // ---- the tab on the Mods screen ----

  // A box being typed in is not drawn over: the world's answer is drawn once the player leaves the box.
  function isTypingInTab() {
    const field = doc.activeElement;

    return !!ui && !!field && (field.tagName === 'INPUT' || field.tagName === 'TEXTAREA') && field.type !== 'range' && ui.root.contains(field);
  }

  function redrawIfOwed() {
    if (!isRedrawOwed || isTypingInTab()) return;

    isRedrawOwed = false;
    render();
  }

  function showTab(el, ctx) {
    if (ctx && typeof ctx.footer === 'function') ctx.footer('', false);
    if (!ui || ui.root.parentNode === el) return;

    el.appendChild(ui.root);
    render();
  }

  function listTab() {
    if (isTabListed) return;

    if (!Array.isArray(window.__modmanagerTabs)) window.__modmanagerTabs = [];

    window.__modmanagerTabs.push({ guid: GUID, id: TAB_ID, title: TAB_TITLE, show: showTab, hide() {}, escape() { return false; } });
    isTabListed = true;
    tellModManager();
  }

  // Out of a world (or with the tab's setting off) the tab leaves the Mods screen.
  function unlistTab() {
    if (Array.isArray(window.__modmanagerTabs)) {
      const at = window.__modmanagerTabs.findIndex(t => t && t.guid === GUID && t.id === TAB_ID);

      if (at >= 0) window.__modmanagerTabs.splice(at, 1);
    }

    isTabListed = false;
    // The next world starts its count again, so a change sent to the last one never holds up its answers.
    sentSeq = 0;
    clearTimeout(view.toastTimer);
    view.toast = null;
    isRedrawOwed = false;

    if (ui) ui.root.remove();

    tellModManager();
  }

  function tellModManager() {
    try {
      if (window.__modmanager && typeof window.__modmanager.tabsChanged === 'function') window.__modmanager.tabsChanged();
    } catch (e) {
      // The Mod Manager finds the tab list again the next time it draws.
    }
  }

  // The world as the plugin last stored it. An answer older than the last change sent is not taken, so a quick second
  // change is not undone by the answer to the first.
  function takeWorld(next) {
    const world = next.world;

    if (!world || next.seq < sentSeq) return false;

    const levels = world.levels;
    worldLevels = Array.isArray(levels) && levels.length === TYPES.length && levels.every(n => n >= 1 && n <= 4) ? levels.slice() : null;
    pending = null;

    return true;
  }

  function init(next) {
    if (isWorld && (!next || !next.shown)) return unlistTab();
    if (!next || !next.knobs) throw new Error('no data');

    const first = data === null;
    data = next;
    lang = next.lang === 'zh' ? 'zh' : 'en';
    T = TEXT[lang];
    words = next.words || {};
    knobs = next.knobs;
    rules = next.rules || [];
    builtIn = (next.builtIn || []).map((b, i) => Object.assign({}, b, { id: 'b:' + i, desc: b.desc || '' }));
    yours = (next.presets || []).map(p => Object.assign({ extraWaves: null, rules: null }, p, { id: 'u:' + p.name }));

    if (!view.mod || modNames().indexOf(view.mod) < 0) view.mod = modNames()[0] || null;

    const isAdopted = isWorld && takeWorld(next);

    if (first || isAdopted) {
      lastLevels = currentLevels();
      lastExtra = currentExtraLevels();
    }

    const kept = isAdopted ? next.world.values || {} : set;
    set = {};
    // A world's own value stays its own even when it matches the default, so the next change does not clear it.
    knobs.forEach(k => { if (has(kept, k.key) && (isAdopted || !same(kept[k.key], base(k)))) set[k.key] = kept[k.key]; });
    setWaves(isAdopted ? next.world.extraWaves : waves);
    others = knownRules(isAdopted ? next.world.rules : others);
    takeNote(next.note, first);
    build();

    if (!rules.length) view.tab = 'diff';

    if (!isWorld) {
      if (first) restoreHeld(next.held);
      if (first && next.open) view.open = true;

      changed();
      return;
    }

    // Each change the tab sends is answered with init, so the tab only draws here. Sending from here would never stop.
    view.open = true;
    listTab();

    if (isTypingInTab()) isRedrawOwed = true;
    else render();
  }

  // The plugin calls init once the script is in, and again whenever its data changes (a preset saved or deleted, a
  // config value changed, the world stored a change): what the player set here stays.
  if (isWorld) window.__slcdtab = { init };
  else window.__slcdiff = { init };
})();
