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
  // The look every one of our windows shares (look.js in Exiled's Toolkit).
  const L = window.ExiledLook;
  const GUID = 'com.dev.survivallog.customizabledifficulty';
  const TAB_ID = 'difficulty';
  const TYPES = [1, 2, 3, 4, 5, 6];
  // Self-Production, Prices and Power Load. Since 1.2.24510 the screen takes a level for them on any page.
  const EXTRA_TYPES = [8, 9, 10];
  const ALL_TYPES = TYPES.concat(EXTRA_TYPES);
  const STANDARD = 2;
  // Self-Production, Prices and Power Load have no level 1.
  const EXTRA_MIN_LEVEL = 2;
  const FUNDS_TYPE = 1;
  const PREP_TYPE = 2;
  const SIEGE_TYPE = 4;
  const PREP_BASE = 10;
  const PREP_RESTART_BASE = 12;
  const MAX_PRESETS = 50;
  const PREFIX = 'slmod|cdiff|';

  // The picture of each setting, out of the game's files.
  const TYPE_ICONS = {
    1: 'Consumable/UI_Item_Icon_Cons_jintiao.png', 2: 'Consumable/UI_Item_Icon_Cons_shalou.png', 3: 'Food/UI_Item_Icon_Food_M_wucanrouguantou2.png',
    4: 'Achievement/UI_Achievement_2211.png', 5: 'Achievement/UI_Achievement_2621.png', 6: 'Achievement/UI_Achievement_9007.png',
    8: 'Achievement/UI_Achievement_2409.png', 9: 'Consumable/UI_Item_Icon_Cons_yinbi.png', 10: 'Furniture/UI_Item_Icon_Elect_M_930100101.png'
  };
  // Which settings are in the left column and which in the right. One under the other they keep the order of the list.
  const COLUMNS = [[1, 2, 3, 4, 5], [6, 8, 9, 10]];
  // Stands for the extra waves choice among the values of its setting.
  const WAVES = { key: 'waves' };
  const RULE_ROWS = window.IntersectionObserver ? 40 : Infinity;

  const MOD_LOOK = { 'Game Rules': ['GR', '#3c5a2a'], 'Loot Restock': ['LR', '#5a3a1a'], 'Day Length': ['DL', '#30305a'] };

  let data = null;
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
  // A press on a slider, so a click near a notch can snap to it while a drag never does.
  let press = null;
  const view = { open: false, tab: 'diff', onlyChanged: false, mod: null, find: '', at: 0, ruleRows: RULE_ROWS, saveName: '', railToTop: false, pasteText: '', pasteNote: null, bad: {}, toast: null, toastTimer: 0 };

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

  // Self-Production, Prices and Power Load as the screen has them now, or in the tab as the world started with them.
  function currentExtraLevels() {
    const world = isWorld && data && data.world ? data.world.extraLevels : null;
    const parts = isWorld ? (Array.isArray(world) ? world : []) : String(screen.selection.levels || '').split(';');

    return EXTRA_TYPES.map((t, i) => {
      const n = Number(isWorld ? parts[i] : parts[t - 1]);

      return n >= 1 && n <= 4 ? n : STANDARD;
    });
  }

  const has = (o, k) => Object.prototype.hasOwnProperty.call(o, k);
  // Every line the panel shows comes from the mod in the game's language (PanelTexts.cs), by name.
  const hasWord = name => !!window.__slcdWords && has(window.__slcdWords, name);
  const word = name => hasWord(name) ? window.__slcdWords[name] : name;
  // A count's line for n (PanelTexts.Counts), with its slots still in it for fill.
  const countWord = (name, n) => window.ExiledText && window.__slcdWords ? window.ExiledText.countNamedLine(window.__slcdWords, name, Number(n)) : name;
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

  // The screen names Hard as its preset while all ten levels match it.
  function isHard() {
    if (isWorld) return false;

    const id = Number(screen.selection.selectedPresetId);

    return (screen.presets || []).some(p => Number(p.presetId) === id && Number(p.isHard) === 1);
  }

  // Only the screen sets a level for Self-Production, Prices and Power Load. A world keeps the ones it started with.
  const canPickExtra = level => !isWorld && level >= EXTRA_MIN_LEVEL;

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
      TYPES.forEach(t => {
        if (p.levels[t - 1] !== levelOf(t)) gameCore.UnitySendEvent('SET_PARAM', { index: t * 10 + p.levels[t - 1] });
      });

      // Only an undo brings levels for Self-Production, Prices and Power Load.
      if (pending.extraLevels) {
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

    // Self-Production, Prices and Power Load wait for the six.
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
      toast(fill(countWord('levelToast', c.n), { type: typeName(c.type), level: levelName(c.type, levelOf(c.type)), n: c.n }), () => restore(before));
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
    let n = Number(String(text).replace(/[xh%+\s]|[^\x00-\x7f]/gi, ''));

    if (!isFinite(n) || String(text).trim() === '') return null;
    if (knob.key === 'HarsherWeather' || knob.key === 'ClearWeather') n = n / 100;

    const v = fromShown(knob, n);

    if (v < knob.min - 1e-9 || v > knob.max + 1e-9) return null;

    return Math.round(Math.round(v / knob.step) * knob.step * 10000) / 10000;
  }

  // What a value means against Standard. Most read as a percent more or less (<key>.more and .less); Prep Time reads
  // as total hours, and Morale, dish quality and the weather chances as the amount itself.
  function sayValue(knob, v) {
    const key = knob.key;

    if (key === 'PrepHours') return { text: fill(word('PrepHours.total'), { t: trim(prepTotal(v)) }) };
    if (key === 'Morale' || key === 'DishQuality' || key === 'HarsherWeather' || key === 'ClearWeather') {
      if (same(v, 0)) return { text: word(key + '.same') };

      const isChance = key === 'HarsherWeather' || key === 'ClearWeather';
      const p = isChance ? Math.round(Math.abs(v) * 100) : trim(Math.abs(v));

      const line = key + (v > 0 ? '.more' : '.less');

      return { text: fill(isChance ? word(line) : countWord(line, p), { p }) };
    }

    const standard = knob.levels[STANDARD - 1];

    if (same(v, 0) && hasWord(key + '.zero')) return { text: word(key + '.zero'), warn: key.indexOf('Loot') >= 0 };

    const p = Math.round(Math.abs(v / standard - 1) * 100);

    if (p === 0) return { text: word(key + '.same') };

    return { text: fill(word(key + (v > standard ? '.more' : '.less')), { p }) };
  }

  function fineNote(knob) {
    if (hasGlobal(knob)) return fill(word('globalNote'), { v: fmt(knob, base(knob)) });

    return fill(word('fineNote'), { level: levelName(knob.type, levelOf(knob.type)), v: fmt(knob, base(knob)) });
  }

  function notesFor(knob, v) {
    const notes = [];
    const lo = Math.min.apply(null, knob.levels);
    const hi = Math.max.apply(null, knob.levels);

    if (has(set, knob.key)) notes.push({ cls: 'note', text: fineNote(knob) });
    else if (hasGlobal(knob)) notes.push({ cls: 'note', text: fill(word('fromGlobal'), { level: levelName(knob.type, levelOf(knob.type)) }) });
    if (knob.key === 'HordeSize' && v > 2) notes.push({ cls: 'warn', text: word('hordeWarn') });
    if ((v < lo - 1e-6 || v > hi + 1e-6) && !(knob.key === 'HordeSize' && v > 2)) notes.push({ cls: 'dim', text: word('past') });
    if (knob.key === 'PrepHours') notes.push({ cls: 'dim', text: fill(word('prepRestart'), { t: trim(Math.max(0.5, PREP_RESTART_BASE + v)) }) });

    return notes;
  }

  // ---- drawing: small pieces ----

  // Each of these writes only what is different from what the page already shows, so a redraw costs next to nothing.
  const el = (tag, cls, text) => L.el(doc, tag, cls, text);

  function add(parent, ...nodes) {
    nodes.forEach(n => parent.appendChild(n));

    return parent;
  }

  function button(cls, act, text) {
    const node = el('button', cls, text);
    node.type = 'button';
    node.dataset.act = act;

    return node;
  }

  function setStyle(node, name, value) {
    const kept = node.__cdxStyle || (node.__cdxStyle = {});

    if (kept[name] === value) return;

    kept[name] = value;
    node.style[name] = value;
  }

  // A box the player is typing in, or a slider being dragged, is left alone.
  function setBox(box, value) {
    if (box.__cdxBusy || box.__cdxValue === value) return;

    box.__cdxValue = value;
    box.value = value;
  }

  function touched(box) {
    box.__cdxBusy = true;
    box.__cdxValue = null;
  }

  // The tab is in the game's main page, the panel in the difficulty screen's own page, two folders further down.
  const picture = path => (isWorld ? 'Res/' : '../../Res/') + path;

  function seg(cls) {
    return el('div', 'cdx-seg' + (cls ? ' ' + cls : ''));
  }

  // The buttons of one choice: [value, words] each, the one in use lit.
  function fillSeg(box, options, now, make) {
    L.list(box, options, o => o[0], o => make(o), (node, o) => {
      L.text(node, o[1]);
      L.cls(node, 'ex-btn' + (o[0] === now ? ' on' : ''));
    });
  }

  function heading(text) {
    return el('div', 'ex-h cdx-h', text);
  }

  function notesInto(box, notes) {
    L.list(box, notes, (n, i) => i, () => el('div'), (node, n) => {
      L.text(node, n.text);
      L.cls(node, 'cdx-note ' + n.cls);
    });
  }

  // ---- drawing: the panel ----

  function render() {
    if (!ui) return;

    L.show(ui.root, view.open);

    if (!view.open) {
      const field = doc.activeElement;

      if (field && ui.root.contains(field) && field.blur) field.blur();

      syncTyping();
      return;
    }

    const isDiff = view.tab === 'diff';
    const nValues = countValues();
    const nRules = countRules();

    L.text(ui.sub, nValues + nRules ? fill(word('tuned'), { n: nValues + nRules }) : word('emptyBig'));
    L.cls(ui.tabDiff, 'ex-tab' + (isDiff ? ' on' : ''));
    L.cls(ui.tabMods, 'ex-tab' + (isDiff ? '' : ' on'));
    L.show(ui.tabs, rules.length > 0);
    L.text(ui.nDiff, nValues || '');
    L.text(ui.nMods, nRules || '');
    L.cls(ui.only, 'ex-chip' + (view.onlyChanged ? ' on' : ''));

    L.show(ui.sideDiff, isDiff);
    L.show(ui.sideMods, !isDiff);
    L.show(ui.diff, isDiff);
    L.show(ui.mods, !isDiff);

    if (isDiff) {
      drawPresets();
      drawSaveBox();
      drawStrip();
      drawValues();
    } else {
      drawModList();
      drawRules();
    }

    L.text(ui.say, view.toast ? view.toast.text : word('score'));
    L.cls(ui.say, view.toast ? 'ex-say' : 'ex-say cdx-quiet');
    L.show(ui.undo, !!view.toast && !!view.toast.undo);
    L.off(ui.resetAll, !nValues && !nRules);

    syncTyping();
  }

  // ---- drawing: presets ----

  // Six small bars, one for each of the levels, taller and redder as the level gets harder.
  function bars() {
    const box = el('div', 'cdx-bars');

    TYPES.forEach(() => box.appendChild(el('i')));

    return box;
  }

  function drawBars(box, levels) {
    levels.forEach((l, i) => L.cls(box.children[i], 'cdx-l' + l));
  }

  // A preset keeps the six levels only, so Self-Production, Prices and Power Load are at the level they have now.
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

  function makePreset(act) {
    const card = el('div', 'ex-card act cdx-preset');
    const p = { bars: bars(), name: el('div', 'cdx-pname'), sub: el('div', 'cdx-psub'), acts: el('div', 'cdx-pacts') };

    card.dataset.act = act;
    card.__cdx = p;

    return add(card, p.bars, add(el('div', 'cdx-ptext'), p.name, p.sub, p.acts));
  }

  function drawPreset(card, id, preset, isOn, sub) {
    const p = card.__cdx;

    card.dataset.id = id;
    L.cls(card, 'ex-card act cdx-preset' + (isOn ? ' on' : ''));
    drawBars(p.bars, preset.levels);
    L.text(p.name, preset.name);
    L.text(p.sub, sub);
  }

  function savedLine(p) {
    const nr = p.rules ? Object.keys(p.rules).length : 0;
    const nv = changedIn(p);

    if (!nv && !nr) return word('pmetaNone');

    return fill(word('pmeta'), { v: fill(countWord('pmetaValues', nv), { v: nv }), r: fill(countWord('pmetaRules', nr), { r: nr }) });
  }

  // The player's own presets come first: the list scrolls, and the one just saved should be in sight.
  function drawPresets() {
    const games = gamePresets();

    L.show(ui.yoursEmpty, !yours.length);
    L.list(ui.yours, yours, p => p.id, () => {
      const card = makePreset('load');
      const p = card.__cdx;
      p.update = button('ex-btn', 'update', word('update'));
      p.copy = button('ex-btn', 'copy', word('copyCode'));
      p.gone = button('ex-btn danger', 'delete', word('delete'));
      add(p.acts, p.update, p.copy, p.gone);

      return card;
    }, (card, preset) => {
      const p = card.__cdx;
      drawPreset(card, preset.id, preset, matches(preset), savedLine(preset));
      p.update.dataset.id = p.copy.dataset.id = p.gone.dataset.id = preset.id;
      L.show(p.update, !sameAsNow(preset));
      L.show(p.copy, !!data.shareCodes);
    });

    L.show(ui.gameHead, games.length > 0);
    L.list(ui.games, games, g => g.presetId, () => makePreset('game'), (card, g) => {
      drawPreset(card, g.presetId, g, g.levels.every((l, i) => l === lastLevels[i]) && countValues() === 0, g.desc);
    });
    L.list(ui.builtIn, builtIn, b => b.id, () => makePreset('load'), (card, b) => drawPreset(card, b.id, b, matches(b), b.desc));

    if (!view.railToTop) return;

    view.railToTop = false;
    ui.presets.scrollTop = 0;
  }

  function saveState() {
    const name = view.saveName.trim();

    if (!name) return { ok: false, cls: '', text: word('saveNote') };
    if ((data.builtInNames || []).indexOf(name.toLowerCase()) >= 0) return { ok: false, cls: 'warn', text: word('nameTaken') };

    const exists = yours.some(p => p.name.toLowerCase() === name.toLowerCase());

    if (!exists && yours.length >= MAX_PRESETS) return { ok: false, cls: 'warn', text: word('full') };
    if (exists) return { ok: true, cls: 'note', text: word('replaceNote') };

    return { ok: true, cls: '', text: word('saveNote') };
  }

  // A pasted code only goes to Yours; loading it is the player's next click, like any other preset.
  function drawSaveBox() {
    const s = saveState();
    const note = view.pasteNote;

    setBox(ui.saveName, view.saveName);
    L.off(ui.save, !s.ok);
    L.text(ui.saveNote, s.text);
    L.cls(ui.saveNote, 'cdx-note cdx-save-note ' + s.cls);

    L.show(ui.paste, !!data.shareCodes);
    setBox(ui.pasteText, view.pasteText);
    L.show(ui.pasteNote, !!note);
    L.text(ui.pasteNote, note ? note.text : '');
    L.cls(ui.pasteNote, 'cdx-note cdx-paste-note ' + (note ? note.cls : ''));
  }

  // ---- drawing: the values ----

  // In the tab a world can be without levels, and Self-Production, Prices and Power Load keep the level it started with.
  const hasLevels = type => isExtraType(type) || !isWorld || !!worldLevels;
  const canPick = type => isExtraType(type) ? canPickExtra(STANDARD) : hasLevels(type);
  const isFound = text => !view.find || String(text).toLowerCase().indexOf(view.find) >= 0;

  // The values of one setting that are on show, the extra waves choice among them.
  function rowsOf(type) {
    const isNamed = isFound(typeName(type));
    const list = knobs.filter(k => k.type === type && (!view.onlyChanged || has(set, k.key)) && (isNamed || isFound(k.name)));

    if (type === SIEGE_TYPE && (!view.onlyChanged || waves !== null) && (isNamed || isFound(word('extraWaves')))) list.push(WAVES);

    return list;
  }

  // One button for each setting with its level, which brings its values into sight.
  function drawStrip() {
    L.list(ui.strip, ALL_TYPES, t => t, type => {
      const chip = button('cdx-type', 'jump');
      const p = chip.__cdx = { name: el('span', 'cdx-tname'), level: el('span'), n: el('b') };
      const icon = el('img');
      chip.dataset.type = type;
      icon.src = picture(TYPE_ICONS[type]);

      return add(chip, add(el('span', 'cdx-ttop'), icon, p.level, p.n), p.name);
    }, (chip, type) => {
      const p = chip.__cdx;
      const level = levelOf(type);
      const n = tunedIn(type);
      L.cls(chip, 'cdx-type' + (view.at === type ? ' on' : ''));
      L.text(p.name, typeName(type));
      L.text(p.level, hasLevels(type) ? levelName(type, level) : '');
      L.cls(p.level, 'cdx-tlevel cdx-c' + level);
      L.text(p.n, n || '');
    });
  }

  function drawValues() {
    const shown = COLUMNS.map(types => types.map(type => ({ type, rows: rowsOf(type) })).filter(c => c.rows.length));
    const isEmpty = !shown[0].length && !shown[1].length;

    L.show(ui.intro, !view.onlyChanged && !view.find);
    L.text(ui.intro, isWorld ? word('tabIntro') : word('intro'));

    if (isWorld) {
      L.show(ui.levelsNote, !view.onlyChanged && !view.find);
      L.text(ui.levelsNote, worldLevels ? fill(word('levelsNote'), { siege: typeName(SIEGE_TYPE), standard: levelName(SIEGE_TYPE, STANDARD) }) : word('noLevels'));
    }

    ui.diffCols.forEach((col, i) => {
      L.show(col, shown[i].length > 0);
      L.list(col, shown[i], c => c.type, makeCard, drawCard);
    });

    L.show(ui.diffEmpty, isEmpty);
    L.text(ui.diffEmpty, view.find ? word('noMatch') : word('emptyText'));
  }

  function makeCard(item) {
    const card = el('div', 'ex-card cdx-card');
    const p = card.__cdx = { icon: el('img'), name: el('b', 'cdx-cname'), fixed: el('span', 'cdx-fixed'), seg: seg('cdx-levels'), n: el('span', 'ex-pill warn'),
      reset: button('ex-btn', 'reset-type', word('resetSection')), desc: el('div', 'ex-soft'), restart: el('div', 'cdx-note dim'), rows: el('div', 'cdx-rows') };

    card.id = 'cdx-sec-' + item.type;
    p.icon.src = picture(TYPE_ICONS[item.type]);
    p.reset.dataset.type = item.type;

    return add(card, add(el('div', 'cdx-chead'), p.icon, p.name, p.fixed, p.n, p.reset), p.seg, p.desc, p.restart, p.rows);
  }

  function drawCard(card, item) {
    const p = card.__cdx;
    const type = item.type;
    const level = levelOf(type);
    const n = tunedIn(type);
    const isPicked = canPick(type);
    const restart = !isWorld ? '' : type === FUNDS_TYPE ? word('restartFunds') : type === PREP_TYPE ? word('restartPrep') : isExtraType(type) ? word('extraTab') : '';

    L.cls(card, 'ex-card cdx-card' + (view.at === type ? ' on' : ''));
    L.text(p.name, typeName(type));
    L.show(p.fixed, !isPicked && hasLevels(type));
    L.text(p.fixed, levelName(type, level));
    L.show(p.seg, isPicked);

    if (isPicked) {
      fillSeg(p.seg, (isExtraType(type) ? [2, 3, 4] : [1, 2, 3, 4]).map(l => [l, levelName(type, l)]), level, o => {
        const b = button('', 'level');
        b.dataset.type = type;
        b.dataset.level = o[0];

        return b;
      });
    }

    L.show(p.n, n > 0);
    L.text(p.n, fill(word('tuned'), { n }));
    L.show(p.reset, n > 0);
    L.show(p.desc, hasLevels(type));
    L.text(p.desc, String(param(type, level).effectDesc || '').replace(/\n/g, ' '));
    L.show(p.restart, !!restart);
    L.text(p.restart, restart);
    L.list(p.rows, item.rows, k => k.key, k => k === WAVES ? makeWaves() : makeKnob(k), (row, k) => k === WAVES ? drawWaves(row) : drawKnob(row, k));
  }

  // ---- drawing: one value ----

  const pct = (knob, shown) => (shown - shownMin(knob)) / (shownMax(knob) - shownMin(knob));
  // Where a part of the slider's length is: the handle is 20px wide, so its middle never reaches the ends.
  const at = p => 'calc(10px + (100% - 20px) * ' + p.toFixed(4) + ')';

  function makeSlider(act, name, id, min, max, step) {
    const box = el('div', 'cdx-slider');
    const p = box.__cdx = { fill: el('span', 'cdx-fill'), hot: el('span', 'cdx-hot'), input: el('input', 'cdx-range'), marks: el('div', 'cdx-marks') };

    p.input.type = 'range';
    p.input.min = min;
    p.input.max = max;
    p.input.step = step;
    p.input.dataset.act = act;
    p.input.dataset[name] = id;

    return add(box, add(el('div', 'cdx-track'), p.fill, p.hot), p.marks, p.input);
  }

  // A mark on a slider: the name of the one in use always shows, every name and value when the pointer is near.
  function makeNotch() {
    const n = el('span', 'cdx-notch');
    n.__cdx = { name: el('i'), all: el('b') };

    return add(n, n.__cdx.name, n.__cdx.all);
  }

  function drawNotch(n, p, isNow, name, all) {
    n.__cdxClass = 'cdx-notch' + (isNow ? ' cur' : '') + (p < 0.12 ? ' lo' : p > 0.88 ? ' hi' : '');
    L.cls(n, n.__cdxClass + (n === ui.near ? ' near' : ''));
    setStyle(n, 'left', at(p));
    L.text(n.__cdx.name, isNow ? name : '');
    L.text(n.__cdx.all, all);
  }

  // The fill runs from the middle on a value that goes both ways, from the left on any other.
  function drawFill(node, knob, v) {
    const p = pct(knob, toShown(knob, v));
    const from = knob.key === 'HarsherWeather' ? pct(knob, 0) : null;

    setStyle(node, 'left', from === null ? '0' : at(Math.min(p, from)));
    setStyle(node, 'width', from === null ? at(p) : 'calc((100% - 20px) * ' + Math.abs(p - from).toFixed(4) + ')');
  }

  // The part of a slider that comes with a warning.
  function drawHot(node, knob) {
    const isHorde = knob.key === 'HordeSize';
    const isLoot = knob.key === 'ExplorationLoot' || knob.key === 'GroundLoot';

    L.show(node, isHorde || isLoot);

    if (isHorde) setStyle(node, 'left', at(pct(knob, 2)));
    if (isLoot) setStyle(node, 'right', 'calc(100% - ' + at(pct(knob, 0.02)) + ')');
  }

  function notchesOf(knob) {
    const groups = [];

    knob.levels.forEach((lv, i) => {
      // Self-Production, Prices and Power Load have no level 1.
      if (isExtraType(knob.type) && i + 1 < EXTRA_MIN_LEVEL) return;

      const g = groups.find(x => same(x.v, lv));

      if (g) g.levels.push(i + 1);
      else groups.push({ v: lv, levels: [i + 1] });
    });

    return groups;
  }

  function makeKnob(knob) {
    const row = el('div', 'cdx-row');
    const p = row.__cdx = { name: el('b', 'cdx-label'), num: el('input', 'ex-in cdx-num'), reset: button('ex-btn cdx-reset', 'reset-key', '\u21ba'),
      slider: makeSlider('slide', 'key', knob.key, shownMin(knob), shownMax(knob), knob.step), said: el('div', 'cdx-said'), notes: el('div') };
    const line = el('div', 'cdx-line');

    row.dataset.key = knob.key;
    p.num.dataset.act = 'num';
    p.num.dataset.key = p.reset.dataset.key = knob.key;
    drawHot(p.slider.__cdx.hot, knob);

    if (knob.key === 'HarsherWeather') add(line, el('span', 'ex-soft', word('milder')), p.slider, el('span', 'ex-soft', word('harsher')));
    else add(line, p.slider);

    return add(row, add(el('div', 'cdx-top'), p.name, p.reset, p.num), line, p.said, p.notes);
  }

  function drawKnob(row, knob) {
    const p = row.__cdx;
    const s = p.slider.__cdx;
    const v = valueOf(knob);
    const bad = view.bad[knob.key];
    const level = levelOf(knob.type);
    const notes = notesFor(knob, v);

    if (bad) notes.unshift({ cls: 'warn', text: word('badNumber') });

    L.text(p.name, knob.name);
    drawValue(row, knob, v);
    setBox(p.num, bad || fmt(knob, v));
    L.cls(p.num, 'ex-in cdx-num' + (bad ? ' bad' : ''));
    setBox(s.input, String(toShown(knob, v)));
    L.list(s.marks, notchesOf(knob), g => g.v, g => {
      const n = makeNotch();
      n.dataset.v = g.v;

      return n;
    }, (n, g) => drawNotch(n, pct(knob, toShown(knob, g.v)), hasLevels(knob.type) && g.levels.indexOf(level) >= 0, levelName(knob.type, level), g.levels.map(l => levelName(knob.type, l)).join(' \u00b7 ') + ': ' + fmt(knob, g.v)));
    notesInto(p.notes, notes);
  }

  // What changes while a slider moves.
  function drawValue(row, knob, v) {
    const p = row.__cdx;
    const said = sayValue(knob, v);
    const isChanged = has(set, knob.key) || !same(v, base(knob));

    L.cls(row, 'cdx-row' + (isChanged ? ' chg' : ''));
    L.text(p.said, said.text);
    L.cls(p.said, 'cdx-said' + (said.warn ? ' warn' : ''));
    drawFill(p.slider.__cdx.fill, knob, v);
  }

  function makeWaves() {
    const row = el('div', 'cdx-row');
    const p = row.__cdx = { seg: seg(), reset: button('ex-btn cdx-reset', 'waves', '\u21ba'), said: el('div') };

    p.reset.dataset.v = 'null';

    return add(row, add(el('div', 'cdx-top'), el('b', 'cdx-label', word('extraWaves')), p.reset), p.seg, p.said);
  }

  function drawWaves(row) {
    const p = row.__cdx;
    const level = levelOf(SIEGE_TYPE);
    const follow = wavesAt(level) ? word('on') : word('off');
    const isSet = waves !== null;

    L.cls(row, 'cdx-row' + (isSet ? ' chg' : ''));
    fillSeg(p.seg, [['null', fill(word('follow'), { v: follow })], ['true', word('on')], ['false', word('off')]], String(waves), o => {
      const b = button('', 'waves');
      b.dataset.v = o[0];

      return b;
    });
    L.text(p.said, isSet ? fill(word('fineNote'), { level: levelName(SIEGE_TYPE, level), v: follow }) : fill(word('wavesFollow'), { v: follow, level: levelName(SIEGE_TYPE, level) }));
    L.cls(p.said, isSet ? 'cdx-note note' : 'cdx-said');
  }

  // ---- drawing: other mods ----

  function modNames() {
    return rules.map(r => r.mod).filter((m, i, a) => a.indexOf(m) === i);
  }

  function drawModList() {
    L.list(ui.modList, modNames(), m => m, m => {
      const row = el('div', 'ex-card act cdx-mod');
      const look = MOD_LOOK[m] || [m.slice(0, 2).toUpperCase(), '#40372d'];
      const p = row.__cdx = { sub: el('small', 'ex-soft'), n: el('span', 'ex-pill warn') };
      const badge = el('span', 'cdx-badge', look[0]);
      badge.style.background = look[1];
      row.dataset.act = 'mod';
      row.dataset.mod = m;

      return add(row, badge, add(el('div', 'cdx-ptext'), el('div', 'cdx-pname', m), p.sub), p.n);
    }, (row, m) => {
      const p = row.__cdx;
      const list = rules.filter(r => r.mod === m);
      const nSet = list.filter(r => has(others, r.id)).length;
      L.cls(row, 'ex-card act cdx-mod' + (m === view.mod && !view.find ? ' on' : ''));
      L.text(p.sub, fill(countWord('modsSub', list.length), { n: list.length, s: nSet }));
      L.text(p.n, nSet);
      L.show(p.n, nSet > 0);
    });
  }

  const labelOf = key => key.replace(/([a-z])([A-Z])/g, '$1 $2').replace(/ ([A-Z])(?=[a-z])/g, (m, c) => ' ' + c.toLowerCase());

  function globalText(rule) {
    if (rule.kind === 'bool') return rule.global === 'true' ? word('on') : word('off');

    return rule.global;
  }

  // The cfg section the rule's setting is in; the mod keeps its sections together in the list.
  const sectionOf = rule => rule.section || rule.mod;

  // The settings on show in their sections. A search looks through every mod, not only the one picked.
  function ruleSections() {
    const sections = [];

    rules.forEach(r => {
      if (view.find ? !isFound(labelOf(r.key)) && !isFound(r.text || '') && !isFound(sectionOf(r)) && !isFound(r.mod) : r.mod !== view.mod) return;
      if (view.onlyChanged && !has(others, r.id)) return;

      const name = sectionOf(r);
      const last = sections[sections.length - 1];

      if (last && last.name === name && last.mod === r.mod) last.rows.push(r);
      else sections.push({ name, mod: r.mod, rows: [r] });
    });

    return sections;
  }

  // The first half of the settings go left and the rest right, whole sections at a time.
  function inColumns(sections) {
    const total = sections.reduce((n, s) => n + s.rows.length, 0);
    const cols = [[], []];
    let before = 0;

    sections.forEach(s => {
      cols[sections.length > 1 && before + s.rows.length / 2 > total / 2 && cols[0].length ? 1 : 0].push(s);
      before += s.rows.length;
    });

    return cols;
  }

  // Only the first rows of each column until the player scrolls on: a search can find every setting of every mod.
  function firstRows(sections) {
    const out = [];
    let left = view.ruleRows;

    sections.forEach(s => {
      if (left <= 0) return;

      out.push(s.rows.length > left ? { name: s.name, mod: s.mod, rows: s.rows.slice(0, left) } : s);
      left -= s.rows.length;
    });

    return out;
  }

  function drawRules() {
    const cols = inColumns(ruleSections());
    const isEmpty = !cols[0].length;

    ui.moreRules = cols.some(c => c.reduce((n, s) => n + s.rows.length, 0) > view.ruleRows);
    L.show(ui.otherHint, !view.onlyChanged && !view.find);
    ui.modCols.forEach((col, i) => {
      L.show(col, cols[i].length > 0);
      L.list(col, firstRows(cols[i]), s => s.mod + '|' + s.name, () => {
        const card = el('div', 'ex-card cdx-card');
        const p = card.__cdx = { name: el('span'), mod: el('em'), rows: el('div', 'cdx-rows') };

        return add(card, add(heading(), p.name, p.mod), p.rows);
      }, (card, s) => {
        const p = card.__cdx;
        L.text(p.name, s.name);
        L.text(p.mod, view.find && s.mod !== s.name ? s.mod : '');
        L.list(p.rows, s.rows, r => r.id + '|' + r.kind, makeRule, drawRule);
      });
    });
    L.show(ui.modsEmpty, isEmpty);
    L.text(ui.modsEmpty, view.find ? word('noMatch') : word('emptyMods'));
  }

  const isChoice = rule => rule.kind === 'bool' || rule.kind === 'choice';
  const isRanged = rule => rule.min !== null && rule.min !== undefined && rule.max !== null && rule.max !== undefined;

  function makeRule(rule) {
    const row = el('div', 'cdx-row');
    const p = row.__cdx = { name: el('b', 'cdx-label', labelOf(rule.key)), reset: button('ex-btn cdx-reset', 'rule', '\u21ba'), text: el('div', 'cdx-said'), note: el('div') };
    const top = add(el('div', 'cdx-top'), p.name);

    p.reset.dataset.id = rule.id;
    p.reset.dataset.v = '';

    if (isChoice(rule)) {
      p.seg = seg();

      return add(row, add(top, p.reset), p.text, p.seg, p.note);
    }

    p.num = el('input', 'ex-in cdx-num');
    p.num.dataset.act = 'rule-num';
    p.num.dataset.id = rule.id;
    add(row, add(top, p.reset, p.num), p.text);

    if (isRanged(rule)) {
      p.slider = makeSlider('rule-slide', 'id', rule.id, 0, SLIDE, 1);
      L.show(p.slider.__cdx.hot, false);
      add(row, add(el('div', 'cdx-line'), p.slider));
    }

    return add(row, p.note);
  }

  function drawRule(row, rule) {
    const p = row.__cdx;
    const isSet = has(others, rule.id);
    const g = globalText(rule);
    const bad = view.bad[rule.id];

    L.cls(row, 'cdx-row' + (isSet ? ' chg' : ''));
    L.show(p.text, !!rule.text);
    L.text(p.text, rule.text || '');
    L.text(p.note, bad ? word('badNumber') : fill(isSet ? word('worldOnly') : word('usesGlobal'), { g }));
    L.cls(p.note, 'cdx-note ' + (bad ? 'warn' : isSet ? 'note' : 'dim'));

    if (p.seg) {
      const picks = rule.kind === 'bool' ? [['true', word('on')], ['false', word('off')]] : (rule.choices || []).map(c => [c, c]);

      fillSeg(p.seg, [['', word('global') + ' (' + g + ')']].concat(picks), isSet ? String(others[rule.id]) : '', o => {
        const b = button('', 'rule');
        b.dataset.id = rule.id;
        b.dataset.v = o[0];

        return b;
      });
      return;
    }

    L.attr(p.num, 'placeholder', rule.global);
    L.cls(p.num, 'ex-in cdx-num' + (bad ? ' bad' : ''));
    setBox(p.num, bad || (isSet ? String(others[rule.id]) : ''));

    if (p.slider) drawRuleSlider(p.slider.__cdx, rule, isSet ? Number(others[rule.id]) : Number(rule.global));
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
  function drawRuleSlider(s, rule, value) {
    const global = Number(rule.global);
    const marks = isFinite(global) && global >= rule.min && global <= rule.max ? [ruleAt(rule, global)] : [];

    setStyle(s.fill, 'width', at(ruleAt(rule, value)));
    setBox(s.input, String(Math.round(ruleAt(rule, value) * SLIDE)));
    L.list(s.marks, marks, () => 'global', makeNotch, (n, p) => drawNotch(n, p, true, word('global'), word('global') + ': ' + rule.global));
  }

  // ---- drawing: the game's screen ----

  function refreshScreen() {
    if (!ui || isWorld) return;

    keepCustom();

    const n = countValues() + countRules();
    ui.open.classList.toggle('on', n > 0);
    ui.open.querySelector('.t').textContent = word('open');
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
      mark.textContent = fill(word('tuned'), { n });
    });

    drawScreenToast();
  }

  // With the panel closed, its note and the Undo button show at the bottom of the screen instead.
  function drawScreenToast() {
    const old = doc.querySelector('.cdx-screen-toast');

    if (old) old.remove();
    if (!view.toast || view.open) return;

    const box = add(el('div', 'ex-ui cdx-screen-toast'), el('span', '', view.toast.text));

    if (view.toast.undo) add(box, button('ex-btn', 'undo', word('undo')));

    box.addEventListener('click', onClick);
    doc.body.appendChild(box);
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
  // Hard is left alone, as it always was: its page already shows every setting.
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
    clearFind();
    view.at = type;
    render();
    refreshScreen();

    const card = ui.diffCols.reduce((found, col) => found || (col.__exOrder || []).find(c => c.id === 'cdx-sec-' + type), null);

    if (card) ui.pane.scrollTop = card.offsetTop - 4;
  }

  function clearFind() {
    view.find = '';
    ui.find.value = '';
  }

  // ---- input ----

  function onClick(e) {
    const el = e.target.closest('[data-act]');

    if (!el) return;

    const act = el.dataset.act;
    const knob = knobs.find(k => k.key === el.dataset.key);

    // The setting picked from the row of icons stays marked until the player does something else.
    view.at = 0;

    if (act === 'jump') return openAt(Number(el.dataset.type));
    if (act === 'tab') view.tab = el.dataset.tab;
    else if (act === 'only') {
      view.onlyChanged = !view.onlyChanged;
      toTop();
    }
    else if (act === 'close') view.open = false;
    else if (act === 'mod') {
      view.mod = el.dataset.mod;
      view.ruleRows = RULE_ROWS;
      clearFind();
      toTop();
    }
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

  // After a filter changes, the list starts from its top again.
  function toTop() {
    ui.pane.scrollTop = ui.modPane.scrollTop = 0;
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
    if (level === levelOf(type)) return;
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
    toast(fill(word('sectionToast'), { type: typeName(type), level: levelName(type, levelOf(type)) }), () => restore(before));
    changed();
  }

  function resetAll() {
    const before = snapshot();
    set = {};
    waves = null;
    others = {};
    pending = null;
    view.bad = {};
    toast(word('resetToast'), () => restore(before));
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

    toast(fill(word('loaded'), { name: p.name }), () => restore(before));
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
    toast(fill(word('loaded'), { name: g.name }), () => restore(before));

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
    toast(fill(word('saved'), { name }), null);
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
    toast(fill(word('updated'), { name: old.name }), () => {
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
    toast(fill(word('deleted'), { name: gone.name }), () => {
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

    input.parentNode.querySelectorAll('.cdx-notch').forEach(n => {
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

    if (n === ui.near) return;

    const old = ui.near;
    ui.near = n;

    if (old) L.cls(old, old.__cdxClass);
    if (n) L.cls(n, n.__cdxClass + ' near');
  }

  // A slider redraws only its own row while it moves, and the whole panel once it is let go.
  function onInput(e) {
    const box = e.target;
    const act = box.dataset.act;

    if (act === 'find') {
      view.find = box.value.trim().toLowerCase();
      view.ruleRows = RULE_ROWS;
      toTop();

      if (view.tab === 'diff') drawValues();
      else {
        drawModList();
        drawRules();
        ui.more.again();
      }

      return;
    }

    if (act === 'paste-text') {
      view.pasteText = box.value;
      view.pasteNote = null;
      box.__cdxValue = box.value;
      drawSaveBox();
      return;
    }

    if (act === 'save-name') {
      view.saveName = box.value;
      box.__cdxValue = box.value;
      drawSaveBox();
      return;
    }

    touched(box);

    if (act === 'rule-slide') {
      const rule = rules.find(r => r.id === box.dataset.id);
      const v = ruleValueAt(rule, Number(box.value));
      const p = box.closest('.cdx-row').__cdx;
      setBox(p.num, trim(v));
      setStyle(p.slider.__cdx.fill, 'width', at(ruleAt(rule, v)));
      return;
    }

    if (act !== 'slide') return;

    const knob = knobs.find(k => k.key === box.dataset.key);
    const v = Math.round(fromShown(knob, Number(box.value)) * 10000) / 10000;
    const row = box.closest('.cdx-row');
    setBox(row.__cdx.num, fmt(knob, v));
    drawValue(row, knob, v);
  }

  // Leaving a box lets the panel write to it again.
  function onLeave(e) {
    if (e.target.dataset) e.target.__cdxBusy = false;
  }

  function onChange(e) {
    const el = e.target;
    const act = el.dataset.act;

    el.__cdxBusy = false;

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

    if (e.key === 'Tab' && e.target.classList && e.target.classList.contains('cdx-num')) {
      e.preventDefault();
      tabTo(e.target, e.shiftKey ? -1 : 1);
      return;
    }

    if (e.key === 'Enter' && e.target.dataset && e.target.dataset.act === 'save-name') savePreset();
    else if (e.key === 'Enter' && e.target.classList && e.target.classList.contains('cdx-num')) e.target.blur();
  }

  // Tab and Shift+Tab go to the next or previous number box. Leaving the box commits it first, and with "Changed only"
  // on that can take the next box off the panel.
  function tabTo(box, step) {
    const pane = view.tab === 'diff' ? ui.pane : ui.modPane;
    const boxes = Array.from(pane.querySelectorAll('.cdx-num'));
    const next = boxes[boxes.indexOf(box) + step];

    if (!next) return;

    box.blur();

    if (!next.isConnected) return;

    next.focus();
    next.select();
    next.scrollIntoView({ block: 'nearest' });
  }

  // A click into a box selects what is in it, so typing replaces the number. The press is held back so the browser does
  // not drop the selection when the button comes up. A click in a box that already has focus places the cursor as usual.
  function onMouseDown(e) {
    const box = e.target;

    if (!box.classList || !box.classList.contains('cdx-num') || doc.activeElement === box) return;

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
    toast(fill(countWord('presetToast', n), { name: screen.presets[index].name, n }), () => restore(before));
    sendValues();
    refreshScreen();
  }

  // The button under the game's tags, the count on a tag and the note at the bottom. Flat, like the panel.
  const SCREEN_STYLE = `
.ds-tags{margin-bottom:64px}
.cdx-open{display:flex;align-items:center;gap:10px;height:44px;margin-bottom:44px;padding:0 20px;border:1px solid #ffffff1c;border-radius:10px;background:#211b16;color:#f4efe6;font-size:16px;font-weight:700;text-shadow:none;cursor:pointer}
.cdx-open:hover{background:#40372d}
.cdx-open svg{width:20px;height:20px;color:#ffc933}
.cdx-open .n{display:none;min-width:22px;padding:0 7px;border-radius:11px;background:#ffc933;color:#17110a;font-size:13px;line-height:22px;text-align:center}
.cdx-open.on{border-color:#ffc933}
.cdx-open.on .n{display:block}
.cdx-mark{position:absolute;left:50%;top:calc(100% + 2px);transform:translateX(-50%);padding:2px 10px;border-radius:10px;background:#ffc933;color:#17110a;font-size:12px;font-weight:700;line-height:16px;white-space:nowrap;text-shadow:none;cursor:pointer}
.cdx-mark:hover{background:#ffd968}
.ds-tag:hover .cdx-mark{opacity:0;pointer-events:none}
.cdx-screen-toast{position:fixed;left:50%;bottom:112px;transform:translateX(-50%);z-index:50;display:flex;align-items:center;gap:14px;max-width:min(980px,90vw);padding:8px 10px 8px 16px;border:1px solid #ffffff1c;border-radius:10px;background:#17130f;color:#ffc933;font-size:14px;text-shadow:none}
`;

  // Every class here starts with cdx- since the panel also sits in the Mods screen, whose own rules use plain names.
  const PANEL_STYLE = `
#cdx{z-index:60;text-shadow:none;letter-spacing:normal}
#cdx.in-mm{position:relative}
.cdx-win{width:min(1400px,96vw);height:min(860px,92vh)}
.in-mm .cdx-win{width:100%;height:628px}
#cdx .cdx-win button{font-family:inherit}
.cdx-win .ex-tabs{flex:none;gap:4px}
.cdx-win .ex-tab{flex:none;padding:0 14px}
.cdx-win .ex-find{width:200px;margin:0}
.cdx-win .ex-find svg{width:16px;height:16px;flex:none;color:#a9a196}
.cdx-win .ex-side{width:300px}
.cdx-win .ex-cols{min-height:0}
.cdx-presets{display:block}
.cdx-h{margin:10px 0 6px}
.cdx-h:first-child{margin-top:0}
.cdx-h em{margin-left:auto}
.cdx-empty{padding:4px 2px 8px}
.cdx-preset,.cdx-mod{display:flex;align-items:flex-start;gap:10px;margin-bottom:6px;padding:8px}
.cdx-ptext{flex:1;min-width:0}
.cdx-pname{font-weight:700;overflow-wrap:anywhere}
.cdx-psub{color:#a9a196;font-size:12px;line-height:1.35}
.cdx-pacts{display:flex;flex-wrap:wrap;gap:6px;margin-top:6px}
.cdx-pacts:empty{display:none}
.cdx-pacts .ex-btn{height:24px;padding:0 8px;border-radius:7px;font-size:12px}
.cdx-bars{display:flex;align-items:flex-end;gap:2px;flex:none;width:34px;height:24px;margin-top:2px}
.cdx-bars i{flex:1;border-radius:1px}
.cdx-bars .cdx-l1{height:7px;background:#74d162}
.cdx-bars .cdx-l2{height:12px;background:#a9a196}
.cdx-bars .cdx-l3{height:18px;background:#ffb02e}
.cdx-bars .cdx-l4{height:24px;background:#ff6b57}
.cdx-c1{color:#74d162}.cdx-c2{color:#a9a196}.cdx-c3{color:#ffb02e}.cdx-c4{color:#ff8a78}
.cdx-mod{align-items:center}
.cdx-badge{display:flex;align-items:center;justify-content:center;width:36px;height:36px;flex:none;border-radius:8px;font-weight:700}
.cdx-save{display:flex;flex-direction:column;flex:none;gap:6px;margin-right:8px;padding-top:8px;border-top:1px solid #ffffff1c}
.cdx-save .cdx-h{margin:0}
.cdx-save-row{display:flex;gap:6px}
.cdx-save-row .ex-in{flex:1;height:32px}
.cdx-save-row textarea.ex-in{padding:6px 8px;resize:none;line-height:18px;overflow:hidden}
.cdx-save-row .ex-btn{height:32px}
.cdx-save-row .ex-btn.on:hover{background:#ffd968}
.cdx-note{margin-top:2px;color:#a9a196;font-size:12px;line-height:1.35}
.cdx-note.note{color:#ffc933}
.cdx-note.warn,.cdx-said.warn{color:#ff8a78}
.cdx-main{container-type:inline-size}
.cdx-strip{display:grid;grid-template-columns:repeat(9,minmax(0,1fr));gap:6px;flex:none;margin-right:8px}
.cdx-type{display:block;min-width:0;padding:5px 7px;border:2px solid transparent;border-radius:9px;background:#211b16;color:#f4efe6;font:inherit;text-align:left;cursor:pointer}
.cdx-type:hover{background:#352d25}
.cdx-type.on{border-color:#ffc933}
.cdx-ttop{position:relative;display:flex;align-items:center;gap:6px;min-height:26px}
.cdx-type img{width:26px;height:26px;flex:none;object-fit:contain}
.cdx-tname{display:block;overflow-wrap:anywhere;font-size:12px;font-weight:700;line-height:1.2}
.cdx-tlevel{flex:1;min-width:0;overflow-wrap:anywhere;font-size:12px;line-height:1.25}
.cdx-type b{position:absolute;left:-3px;top:-2px;min-width:16px;padding:0 4px;border-radius:8px;background:#ffc933;color:#17110a;font-size:11px;line-height:16px;text-align:center}
.cdx-type b:empty{display:none}
@container (max-width:1010px){.cdx-strip{gap:5px}.cdx-type{padding:5px 4px}.cdx-ttop{gap:4px}.cdx-type img{width:22px;height:22px}}
.cdx-pane{position:relative;padding-bottom:12px}
.cdx-intro{margin:0 0 8px;color:#a9a196;font-size:12px;line-height:1.4}
.cdx-cols{display:flex;align-items:flex-start;gap:10px}
.cdx-col{flex:1 1 0;min-width:0}
.cdx-card{margin-bottom:10px;padding:10px 12px}
.cdx-chead{display:flex;align-items:center;gap:6px 8px;margin-bottom:6px}
.cdx-chead img{width:32px;height:32px;object-fit:contain}
.cdx-cname{font-size:15px;margin-right:auto}
.cdx-fixed{color:#a9a196}
.cdx-chead .ex-btn{height:26px}
.cdx-seg{display:inline-flex;flex-wrap:wrap;gap:2px;max-width:100%;padding:2px;border-radius:9px;background:#0f0c0a}
.cdx-seg .ex-btn{height:auto;min-height:26px;background:transparent;color:#d9cfc0;font-weight:400;white-space:normal}
.cdx-seg .ex-btn:hover{background:#40372d}
.cdx-seg .ex-btn.on{background:#ffc933;color:#17110a;font-weight:700}
.cdx-levels{display:flex;flex-wrap:nowrap;margin-bottom:6px}
.cdx-levels .ex-btn{flex:1 1 0;min-width:0;padding:2px 4px}
.cdx-card>.ex-soft{white-space:pre-line}
.cdx-row,.cdx-preset{content-visibility:auto;contain-intrinsic-height:auto 90px}
.cdx-row{margin-top:8px;padding:8px 10px;border-left:3px solid transparent;border-radius:8px;background:#1b1612;contain:content}
.cdx-row.chg{border-left-color:#ffc933}
.cdx-top{display:flex;align-items:center;gap:8px;min-height:30px}
.cdx-label{flex:1;min-width:0}
.cdx-num{width:76px;text-align:center;font-weight:700;user-select:text}
.cdx-num.bad{border-color:#ff6b57;color:#ff8a78}
.cdx-row.chg .cdx-num:not(.bad){color:#ffc933}
.cdx-reset{padding:0;width:28px;visibility:hidden}
.cdx-row.chg .cdx-reset{visibility:visible}
.cdx-line{display:flex;align-items:flex-start;gap:10px}
.cdx-line>.ex-soft{line-height:22px}
.cdx-slider{position:relative;flex:1;min-width:0;height:38px}
.cdx-track{position:absolute;left:0;right:0;top:8px;height:6px;overflow:hidden;border-radius:3px;background:#40372d}
.cdx-fill,.cdx-hot{position:absolute;top:0;bottom:0}
.cdx-fill{left:0;background:#a98a4c}
.cdx-row.chg .cdx-fill{background:#ffc933}
.cdx-hot{left:0;right:0;background:#ff6b5799}
.cdx-range{position:absolute;left:0;top:0;width:100%;height:22px;margin:0;background:transparent;cursor:pointer;appearance:none;-webkit-appearance:none;outline:none}
.cdx-range::-webkit-slider-runnable-track{height:22px;background:transparent}
.cdx-range::-webkit-slider-thumb{width:20px;height:20px;margin-top:1px;border:3px solid #1b1612;border-radius:10px;background:#f4efe6;appearance:none;-webkit-appearance:none}
.cdx-row.chg .cdx-range::-webkit-slider-thumb{background:#ffc933}
.cdx-range:focus-visible::-webkit-slider-thumb{border-color:#f4efe6}
.cdx-notch{position:absolute;top:4px;width:2px;height:14px;margin-left:-1px;border-radius:1px;background:#a9a196}
.cdx-notch.cur{background:#f4efe6}
.cdx-notch i,.cdx-notch b{position:absolute;left:50%;top:17px;transform:translateX(-50%);font-size:11px;font-style:normal;font-weight:400;line-height:16px;white-space:nowrap;color:#a9a196}
.cdx-notch b{display:none;z-index:1;padding:0 6px;border-radius:5px;background:#40372d;color:#f4efe6}
.cdx-notch.near b{display:block}
.cdx-notch.near{z-index:1}
.cdx-notch.lo i,.cdx-notch.lo b{left:0;transform:none}
.cdx-notch.hi i,.cdx-notch.hi b{left:auto;right:0;transform:none}
.cdx-marks{pointer-events:none}
.cdx-said{color:#d9cfc0;font-size:12px;line-height:1.35}
.cdx-row>.cdx-seg{margin:4px 0}
.cdx-quiet{color:#a9a196;font-size:12px}
.cdx-foot{min-height:46px}
.cdx-foot .ex-go{height:32px}
@container (max-width:900px){.cdx-strip{grid-template-columns:repeat(5,minmax(0,1fr))}}
@container (max-width:760px){.cdx-cols{display:block}}
`;

  const SLIDERS = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round"><path d="M4 7h8M18 7h2M4 17h2M12 17h8"/><circle cx="15" cy="7" r="3"/><circle cx="9" cy="17" r="3"/></svg>';
  const GLASS = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round"><circle cx="10.5" cy="10.5" r="6.5"/><path d="M15.5 15.5L20 20"/></svg>';

  // Every line the panel builds in once. A game switched to another language gets a new panel.
  const wordsNow = () => ['open', 'done', 'tabMods', 'save'].map(word).join('|');

  function buildWindow() {
    const box = (cls, ...nodes) => add(el('div', cls), ...nodes);
    const logo = el('div', 'ex-logo');
    const glass = el('span');

    logo.innerHTML = SLIDERS;
    glass.innerHTML = GLASS;
    glass.style.display = 'flex';

    ui.sub = el('div', 'ex-sub');
    ui.nDiff = el('b');
    ui.nMods = el('b');
    ui.tabDiff = add(button('ex-tab', 'tab', word('tabDiff')), ui.nDiff);
    ui.tabMods = add(button('ex-tab', 'tab', word('tabMods')), ui.nMods);
    ui.tabDiff.dataset.tab = 'diff';
    ui.tabMods.dataset.tab = 'mods';
    ui.tabs = box('ex-tabs', ui.tabDiff, ui.tabMods);
    ui.find = el('input');
    ui.find.dataset.act = 'find';
    ui.find.placeholder = word('search');
    ui.only = button('ex-chip', 'only', word('onlyChanged'));

    const head = box('ex-head');

    if (!isWorld) add(head, logo, box('', el('div', 'ex-title', word('open')), ui.sub));

    add(head, ui.tabs, el('div', 'ex-gap'), box('ex-find', glass, ui.find), ui.only);

    if (!isWorld) add(head, button('ex-x', 'close', '\u2715'));

    // The presets, with the boxes to save one and to paste one's code under them.
    ui.yours = el('div');
    ui.yoursEmpty = el('div', 'ex-soft cdx-empty', word('yoursEmpty'));
    ui.gameHead = heading(word('grpGame'));
    ui.games = el('div');
    ui.builtIn = el('div');
    ui.presets = box('ex-scroll cdx-presets', heading(word('grpYours')), ui.yoursEmpty, ui.yours, ui.gameHead, ui.games, heading(word('grpMod')), ui.builtIn);
    ui.saveName = el('input', 'ex-in');
    ui.saveName.dataset.act = 'save-name';
    ui.saveName.maxLength = 40;
    ui.saveName.placeholder = word('namePlaceholder');
    ui.save = button('ex-btn on', 'save', word('save'));
    ui.saveNote = el('div');
    ui.pasteText = el('textarea', 'ex-in');
    ui.pasteText.dataset.act = 'paste-text';
    ui.pasteText.rows = 2;
    ui.pasteText.spellcheck = false;
    ui.pasteText.placeholder = word('pastePlaceholder');
    ui.pasteNote = el('div');
    ui.paste = box('cdx-save', heading(word('pasteCode')), box('cdx-save-row', ui.pasteText, button('ex-btn', 'paste-add', word('add'))), ui.pasteNote);
    ui.sideDiff = box('ex-side', ui.presets, box('cdx-save', heading(word('grpSave')), box('cdx-save-row', ui.saveName, ui.save), ui.saveNote), ui.paste);
    ui.modList = el('div');
    ui.sideMods = box('ex-side', box('ex-scroll', ui.modList));

    ui.strip = el('div', 'cdx-strip');
    ui.intro = el('div', 'cdx-intro');
    ui.levelsNote = el('div', 'cdx-intro');
    ui.diffCols = [el('div', 'cdx-col'), el('div', 'cdx-col')];
    ui.diffEmpty = el('div', 'ex-note');
    ui.pane = box('ex-scroll cdx-pane', ui.intro, box('cdx-cols', ...ui.diffCols), ui.diffEmpty);

    if (isWorld) ui.pane.insertBefore(ui.levelsNote, ui.intro.nextSibling);

    ui.diff = box('ex-main cdx-main', ui.strip, ui.pane);

    ui.otherHint = el('div', 'cdx-intro', word('otherHint'));
    ui.modCols = [el('div', 'cdx-col'), el('div', 'cdx-col')];
    ui.modsEmpty = el('div', 'ex-note');
    ui.modPane = box('ex-scroll cdx-pane', ui.otherHint, box('cdx-cols', ...ui.modCols), ui.modsEmpty);
    ui.mods = box('ex-main cdx-main', ui.modPane);
    ui.more = L.grow(ui.modPane, () => {
      if (!ui.moreRules || view.tab !== 'mods') return;

      view.ruleRows += RULE_ROWS;
      drawRules();
      ui.more.again();
    });

    ui.say = el('div');
    ui.undo = button('ex-btn', 'undo', word('undo'));
    ui.resetAll = button('ex-btn', 'reset-all', word('resetAll'));

    const foot = box('ex-foot cdx-foot', ui.say, ui.undo, ui.resetAll);

    if (!isWorld) add(foot, button('ex-go', 'close', word('done')));

    ui.win = box('ex-win cdx-win', head, box('ex-cols', ui.sideDiff, ui.diff, ui.sideMods, ui.mods), foot);
    ui.root = add(el('div', isWorld ? 'ex-ui in-mm' : 'ex-ui ex-mask'), ui.win);
    ui.root.id = 'cdx';
  }

  // The UI size the player set in Mod Manager. In the tab the Mods screen is sized as a whole.
  function followUiSize() {
    if (isWorld) return;

    const top = window.top || window;
    const root = ui.root;
    const win = ui.win;

    (top.ExiledToolkitReady = top.ExiledToolkitReady || []).push(etk => { if (etk.size) etk.size(root, { mod: 'Customizable Difficulty', fit: win }); });
  }

  function build() {
    const styleId = isWorld ? 'cdx-tab-style' : 'cdx-style';
    const words = wordsNow();

    if (ui && ui.words === words) return;

    L.dress(doc);

    if (!doc.getElementById(styleId)) {
      const style = doc.createElement('style');
      style.id = styleId;
      style.textContent = isWorld ? PANEL_STYLE : SCREEN_STYLE + PANEL_STYLE;
      doc.head.appendChild(style);
    }

    const old = ui;
    const place = old ? old.root.parentNode : null;

    if (old) {
      old.root.remove();
      old.more.stop();

      if (old.open) old.open.remove();
    }

    ui = { words };

    if (!isWorld) {
      ui.open = el('div', 'cdx-open');
      ui.open.innerHTML = SLIDERS + '<span class="t"></span><span class="n"></span>';
      ui.open.addEventListener('click', () => { view.open = true; render(); refreshScreen(); });
    }

    buildWindow();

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
    ui.root.addEventListener('focusout', onLeave);

    if (!isWorld) {
      doc.body.appendChild(ui.root);
      followUiSize();
      return;
    }

    if (place) place.appendChild(ui.root);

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

    window.__modmanagerTabs.push({ guid: GUID, id: TAB_ID, title: data.title, show: showTab, hide() {}, escape() { return false; } });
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
