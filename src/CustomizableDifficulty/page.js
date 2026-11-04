// Fine-tune panel for the game's difficulty screen (DifficultySelect.html). Run inside that frame by the plugin, so it
// sees the screen's own `state` (the levels picked) and `core` (the screen's line to the game). Every change is sent
// to the plugin at once; the plugin keeps the last one and writes it into the new world when it starts.
(function () {
    'use strict';

    if (window.__slcdiff) return;

    if (typeof state === 'undefined' || typeof core === 'undefined' || typeof Vue === 'undefined') throw new Error('not the difficulty screen');

    var screenState = state;
    var screenCore = core;
    var doc = document;
    var TYPES = 6;
    var STANDARD = 2;
    var PREFIX = 'slmod|cdiff|';

    var data = null;
    var words = {};
    var knobs = [];
    var set = {};
    var waves = null;
    var others = {};
    var loading = null;
    var isOpen = false;
    var lastLevels = currentLevels();
    var rows = {};
    var ui = null;
    var message = '';

    function send(verb, payload) {
        var target = (window.top && window.top.vuplex) || window.vuplex;

        if (target) target.postMessage(PREFIX + verb + '|' + payload);
    }

    function sendValues() {
        send('values', JSON.stringify({ values: set, extraWaves: waves, rules: others }));
    }

    function currentLevels() {
        var parts = String(screenState.selection.levels || '').split(';');
        var levels = [];

        for (var i = 0; i < TYPES; i++) {
            var n = Number(parts[i]);
            levels.push(n >= 1 && n <= 4 ? n : STANDARD);
        }

        return levels;
    }

    function levelOf(type) {
        return lastLevels[type - 1];
    }

    function base(knob) {
        return knob.global !== null && knob.global !== undefined ? knob.global : knob.levels[levelOf(knob.type) - 1];
    }

    function valueOf(knob) {
        return Object.prototype.hasOwnProperty.call(set, knob.key) ? set[knob.key] : base(knob);
    }

    function same(a, b) {
        return Math.abs(a - b) < 1e-6;
    }

    function round(value) {
        return Math.round(value * 10000) / 10000;
    }

    function sign(value, text) {
        return (value > 0 ? '+' : '') + text;
    }

    function show(knob, value) {
        if (knob.unit === 'x') return 'x' + value.toFixed(2);
        if (knob.unit === 'h') return sign(value, String(round(value))) + 'h';
        if (knob.step < 1) return (knob.min < 0 ? sign(value, '') : '') + Math.round(value * 100) + '%';

        return sign(value, String(Math.round(value)));
    }

    function count() {
        var n = waves === null ? 0 : 1;

        for (var key in set) {
            if (Object.prototype.hasOwnProperty.call(set, key)) n++;
        }

        return n;
    }

    function levelName(type) {
        var level = levelOf(type);
        var params = screenState.params || [];

        for (var i = 0; i < params.length; i++) {
            if (params[i].paramType === type && params[i].level === level) return params[i].levelName || '';
        }

        return '';
    }

    function clearType(type) {
        for (var i = 0; i < knobs.length; i++) {
            if (knobs[i].type === type) delete set[knobs[i].key];
        }

        if (type === 4) waves = null;
    }

    // A preset's values for one setting go in once the screen shows that setting at the preset's level.
    function applyLoading() {
        if (!loading) return;

        var waiting = false;

        for (var type = 1; type <= TYPES; type++) {
            if (loading.done[type]) continue;

            if (levelOf(type) !== loading.levels[type - 1]) {
                waiting = true;
                continue;
            }

            loading.done[type] = true;

            for (var i = 0; i < knobs.length; i++) {
                var knob = knobs[i];
                if (knob.type === type && Object.prototype.hasOwnProperty.call(loading.values, knob.key) && !same(loading.values[knob.key], base(knob))) set[knob.key] = loading.values[knob.key];
            }

            if (type === 4) waves = loading.extraWaves === undefined ? null : loading.extraWaves;
        }

        if (!waiting) loading = null;
    }

    function onLevels() {
        var levels = currentLevels();

        for (var type = 1; type <= TYPES; type++) {
            if (levels[type - 1] !== lastLevels[type - 1]) clearType(type);
        }

        lastLevels = levels;
        applyLoading();
        sendValues();
        refresh();
    }

    // The panel's Reset all also drops what it set for other mods; the screen's own reset leaves that alone. A preset the
    // player saved carries its own values for other mods (only those still installed are used); a built-in one has none.
    function resetAll(alsoOthers) {
        set = {};
        waves = null;
        loading = null;

        if (alsoOthers === true) others = {};

        sendValues();
        refresh();
    }

    // ---- drawing ----

    var STYLE =
        '.slcd-open{position:fixed;bottom:42px;left:50%;transform:translateX(-50%);z-index:30;cursor:pointer;color:var(--text-sub);font-size:15px;letter-spacing:1px;padding:10px 6px;transition:color .2s;white-space:nowrap;}' +
        '.slcd-open:hover{color:var(--accent-light);}' +
        '.slcd-open.on{color:var(--accent-color);}' +
        '.slcd-veil{position:fixed;inset:0;z-index:40;background:rgba(0,0,0,.55);display:none;align-items:center;justify-content:center;}' +
        '.slcd-veil.shown{display:flex;}' +
        '.slcd-box{width:980px;max-width:94vw;max-height:88vh;display:flex;flex-direction:column;background:rgba(16,18,24,.97);border:1px solid var(--border-color);border-radius:4px;box-shadow:0 10px 40px rgba(0,0,0,.6);}' +
        '.slcd-head{padding:18px 26px 10px;border-bottom:1px solid var(--border-color);}' +
        '.slcd-title{font-size:20px;letter-spacing:2px;color:var(--text-main);}' +
        '.slcd-hint{font-size:12.5px;color:var(--text-sub);margin-top:6px;}' +
        '.slcd-body{overflow-y:auto;padding:8px 26px 14px;display:grid;grid-template-columns:1fr 1fr;column-gap:34px;}' +
        '.slcd-group{padding:10px 0;}' +
        '.slcd-gname{font-size:13px;letter-spacing:2px;color:#8f8b83;margin-bottom:6px;}' +
        '.slcd-gname b{font-weight:normal;color:#cfc9bd;margin-left:8px;}' +
        '.slcd-gname.changed b{color:var(--accent-color);}' +
        '.slcd-row{display:grid;grid-template-columns:1fr 64px 58px;align-items:center;column-gap:8px;padding:4px 0;}' +
        '.slcd-label{grid-column:1/4;font-size:13px;color:var(--text-main);}' +
        '.slcd-row input[type=range]{width:100%;accent-color:var(--accent-color);cursor:pointer;}' +
        '.slcd-val{font-size:14px;color:#cfc9bd;text-align:right;}' +
        '.slcd-row.changed .slcd-val{color:var(--accent-color);}' +
        '.slcd-def{font-size:12px;color:var(--text-sub);cursor:pointer;text-align:right;visibility:hidden;}' +
        '.slcd-row.changed .slcd-def{visibility:visible;}' +
        '.slcd-def:hover{color:var(--accent-light);}' +
        '.slcd-note{grid-column:1/4;font-size:11.5px;color:var(--text-sub);}' +
        '.slcd-seg{display:flex;gap:6px;grid-column:1/4;}' +
        '.slcd-btn{cursor:pointer;font-size:13px;color:var(--text-sub);padding:5px 12px;border:1px solid var(--border-color);border-radius:3px;background:rgba(255,255,255,.04);white-space:nowrap;}' +
        '.slcd-btn:hover{color:var(--accent-light);border-color:var(--accent-light);}' +
        '.slcd-btn.on{color:var(--text-on-accent);background:var(--accent-color);border-color:var(--accent-dark);}' +
        '.slcd-foot{display:flex;flex-wrap:wrap;align-items:center;gap:8px;padding:12px 26px 16px;border-top:1px solid var(--border-color);}' +
        '.slcd-foot select,.slcd-foot input{font-size:13px;color:var(--text-main);background:rgba(0,0,0,.4);border:1px solid var(--border-color);border-radius:3px;padding:5px 8px;}' +
        '.slcd-foot input{width:170px;user-select:text;}' +
        '.slcd-msg{font-size:12.5px;color:var(--accent-light);min-width:60px;}' +
        '.slcd-gap{flex:1;}' +
        '.slcd-wide{grid-column:1/3;}' +
        '.slcd-orow{display:grid;grid-template-columns:1fr 230px 58px;align-items:center;column-gap:8px;padding:5px 0;}' +
        '.slcd-orow .slcd-label{grid-column:1/2;}' +
        '.slcd-orow .slcd-note{grid-column:1/4;}' +
        '.slcd-orow select,.slcd-orow input{font-size:13px;color:var(--text-main);background:rgba(0,0,0,.4);border:1px solid var(--border-color);border-radius:3px;padding:4px 8px;width:100%;box-sizing:border-box;user-select:text;}' +
        '.slcd-orow.changed select,.slcd-orow.changed input{border-color:var(--accent-color);color:var(--accent-color);}' +
        '.slcd-orow.bad input{border-color:#c0504d;}' +
        '.slcd-orow.changed .slcd-def{visibility:visible;}';

    function el(tag, className, text) {
        var node = doc.createElement(tag);

        if (className) node.className = className;
        if (text !== undefined) node.textContent = text;

        return node;
    }

    function setClass(node, name, on) {
        if (node.classList.contains(name) !== on) node.classList.toggle(name, on);
    }

    function setText(node, text) {
        if (node.textContent !== text) node.textContent = text;
    }

    function build() {
        if (ui) {
            ui.button.remove();
            ui.veil.remove();
        }

        if (!doc.getElementById('slcd-style')) {
            var style = el('style');
            style.id = 'slcd-style';
            style.textContent = STYLE;
            doc.head.appendChild(style);
        }

        ui = { groups: {} };
        rows = {};

        ui.button = el('div', 'slcd-open');
        ui.button.addEventListener('click', function () { setOpen(true); });

        ui.veil = el('div', 'slcd-veil');
        var box = el('div', 'slcd-box');
        var head = el('div', 'slcd-head');
        head.appendChild(el('div', 'slcd-title', words.title));
        head.appendChild(el('div', 'slcd-hint', words.hint));
        box.appendChild(head);

        var body = el('div', 'slcd-body');

        for (var type = 1; type <= TYPES; type++) {
            var group = el('div', 'slcd-group');
            var name = el('div', 'slcd-gname', data.types[type - 1] || '');
            var level = el('b');
            name.appendChild(level);
            group.appendChild(name);
            ui.groups[type] = { name: name, level: level };

            for (var i = 0; i < knobs.length; i++) {
                if (knobs[i].type === type) group.appendChild(buildRow(knobs[i]));
            }

            if (type === 4) group.appendChild(buildWaves());

            body.appendChild(group);
        }

        if (data.rules && data.rules.length) body.appendChild(buildOthers(data.rules));

        box.appendChild(body);
        box.appendChild(buildFoot());
        ui.veil.appendChild(box);

        doc.body.appendChild(ui.button);
        doc.body.appendChild(ui.veil);
    }

    function buildRow(knob) {
        var row = el('div', 'slcd-row');
        row.appendChild(el('div', 'slcd-label', knob.name));

        var slider = el('input');
        slider.type = 'range';
        slider.min = String(knob.min);
        slider.max = String(knob.max);
        slider.step = String(knob.step);
        row.appendChild(slider);

        var value = el('div', 'slcd-val');
        row.appendChild(value);

        var reset = el('div', 'slcd-def', words['default']);
        row.appendChild(reset);

        if (knob.key === 'PrepHours') row.appendChild(el('div', 'slcd-note', words.prepNote));

        slider.addEventListener('input', function () {
            var v = Number(slider.value);
            setText(value, show(knob, v));
            setClass(row, 'changed', !same(v, base(knob)));
        });
        slider.addEventListener('change', function () {
            var v = round(Number(slider.value));

            if (same(v, base(knob))) delete set[knob.key];
            else set[knob.key] = v;

            loading = null;
            sendValues();
            refresh();
        });
        reset.addEventListener('click', function () {
            delete set[knob.key];
            loading = null;
            sendValues();
            refresh();
        });

        rows[knob.key] = { knob: knob, row: row, slider: slider, value: value };

        return row;
    }

    function buildWaves() {
        var row = el('div', 'slcd-row');
        row.appendChild(el('div', 'slcd-label', words.extraWaves));

        var seg = el('div', 'slcd-seg');
        var choices = [[null, words['default']], [true, words.on], [false, words.off]];
        ui.waves = [];

        choices.forEach(function (choice) {
            var button = el('div', 'slcd-btn', choice[1]);
            button.addEventListener('click', function () {
                waves = choice[0];
                loading = null;
                sendValues();
                refresh();
            });
            seg.appendChild(button);
            ui.waves.push({ choice: choice[0], button: button });
        });

        row.appendChild(seg);
        ui.wavesRow = row;

        return row;
    }

    function buildOthers(rules) {
        var group = el('div', 'slcd-group slcd-wide');
        var name = el('div', 'slcd-gname', words.otherMods);
        var changed = el('b');
        name.appendChild(changed);
        group.appendChild(name);
        group.appendChild(el('div', 'slcd-note', words.otherHint));
        ui.others = { name: name, changed: changed, rows: [] };

        for (var i = 0; i < rules.length; i++) group.appendChild(buildOther(rules[i]));

        return group;
    }

    function globalText(rule) {
        if (rule.kind === 'bool') return rule.global === 'true' ? words.on : words.off;

        return rule.global;
    }

    function okNumber(rule, text) {
        var n = Number(text);

        if (text === '' || !isFinite(n)) return false;
        if (rule.kind === 'int' && Math.floor(n) !== n) return false;
        if (rule.min !== null && rule.min !== undefined && n < rule.min) return false;
        if (rule.max !== null && rule.max !== undefined && n > rule.max) return false;

        return true;
    }

    function setOther(rule, text) {
        if (text === null || text === '') delete others[rule.id];
        else others[rule.id] = text;

        sendValues();
        refresh();
    }

    function buildOther(rule) {
        var row = el('div', 'slcd-orow');
        row.appendChild(el('div', 'slcd-label', rule.mod + ': ' + rule.key));

        var control;
        var label = words.global + ' (' + globalText(rule) + ')';

        if (rule.kind === 'bool' || rule.kind === 'choice') {
            control = el('select');
            control.appendChild(new Option(label, ''));

            if (rule.kind === 'bool') {
                control.appendChild(new Option(words.on, 'true'));
                control.appendChild(new Option(words.off, 'false'));
            } else {
                for (var c = 0; c < rule.choices.length; c++) control.appendChild(new Option(rule.choices[c], rule.choices[c]));
            }

            control.addEventListener('change', function () { setOther(rule, control.value); });
        } else {
            control = el('input');
            control.type = 'text';
            control.maxLength = 24;
            control.placeholder = label;
            control.addEventListener('change', function () {
                var text = control.value.trim();

                if (text !== '' && !okNumber(rule, text)) {
                    setClass(row, 'bad', true);
                    control.title = words.badNumber;
                    return;
                }

                setClass(row, 'bad', false);
                control.title = '';
                setOther(rule, text);
            });
        }

        row.appendChild(control);

        var reset = el('div', 'slcd-def', words.global);
        reset.addEventListener('click', function () {
            setClass(row, 'bad', false);
            setOther(rule, null);
        });
        row.appendChild(reset);

        if (rule.text) row.appendChild(el('div', 'slcd-note', rule.text));

        ui.others.rows.push({ rule: rule, row: row, control: control });

        return row;
    }

    function refreshOthers() {
        if (!ui.others) return;

        var n = 0;

        for (var i = 0; i < ui.others.rows.length; i++) {
            var r = ui.others.rows[i];
            var has = Object.prototype.hasOwnProperty.call(others, r.rule.id);
            var value = has ? others[r.rule.id] : '';

            if (has) n++;

            if (r.control.value !== value && !r.row.classList.contains('bad')) r.control.value = value;

            setClass(r.row, 'changed', has);
        }

        setText(ui.others.changed, n > 0 ? n + ' ' + words.changed : '');
        setClass(ui.others.name, 'changed', n > 0);
    }

    function buildFoot() {
        var foot = el('div', 'slcd-foot');

        foot.appendChild(el('div', 'slcd-label', words.presets));
        ui.select = el('select');
        foot.appendChild(ui.select);

        var load = el('div', 'slcd-btn', words.load);
        load.addEventListener('click', loadPreset);
        foot.appendChild(load);

        var remove = el('div', 'slcd-btn', words['delete']);
        remove.addEventListener('click', deletePreset);
        foot.appendChild(remove);

        ui.name = el('input');
        ui.name.type = 'text';
        ui.name.maxLength = 40;
        ui.name.placeholder = words.namePlaceholder;
        foot.appendChild(ui.name);

        var save = el('div', 'slcd-btn', words.save);
        save.addEventListener('click', savePreset);
        foot.appendChild(save);

        ui.message = el('div', 'slcd-msg');
        foot.appendChild(ui.message);
        foot.appendChild(el('div', 'slcd-gap'));

        var resetButton = el('div', 'slcd-btn', words.resetAll);
        resetButton.addEventListener('click', function () { resetAll(true); });
        foot.appendChild(resetButton);

        var done = el('div', 'slcd-btn on', words.done);
        done.addEventListener('click', function () { setOpen(false); });
        foot.appendChild(done);

        return foot;
    }

    // Built-in presets go first as "b:<index>", the player's own as "u:<name>", so a player's preset with the same
    // name as a built-in one still loads and deletes on its own.
    function fillPresets() {
        var chosen = ui.select.value;
        var builtIn = data.builtIn || [];
        var presets = data.presets || [];

        ui.select.textContent = '';
        ui.select.appendChild(new Option(words.none, ''));

        for (var b = 0; b < builtIn.length; b++) ui.select.appendChild(new Option(builtIn[b].name + ' (' + words.builtIn + ')', 'b:' + b));

        for (var i = 0; i < presets.length; i++) ui.select.appendChild(new Option(presets[i].name, 'u:' + presets[i].name));

        ui.select.value = chosen;

        if (ui.select.value !== chosen) ui.select.value = '';
    }

    function findIn(list, name) {
        for (var i = 0; i < list.length; i++) {
            if (list[i].name.toLowerCase() === name.toLowerCase()) return list[i];
        }

        return null;
    }

    function findChosen(value) {
        if (value.indexOf('b:') === 0) return (data.builtIn || [])[Number(value.substring(2))] || null;
        if (value.indexOf('u:') === 0) return findIn(data.presets || [], value.substring(2));

        return null;
    }

    var BUILT_IN_NAMES = ['builder', 'scavenger', 'nightmare', '\u5b89\u5fc3\u5efa\u9020', '\u62fe\u8352\u6c42\u751f', '\u5669\u68a6'];

    function isBuiltInName(name) {
        return BUILT_IN_NAMES.indexOf(name.toLowerCase()) >= 0;
    }

    function say(text) {
        message = text;
        setText(ui.message, text);
    }

    function loadPreset() {
        var value = ui.select.value;
        var preset = findChosen(value);

        if (!preset) return;

        set = {};
        waves = null;
        loading = { levels: preset.levels, values: preset.values || {}, extraWaves: preset.extraWaves, done: {} };

        if (preset.rules) others = knownRules(preset.rules);

        for (var type = 1; type <= TYPES; type++) {
            var level = preset.levels[type - 1];
            if (level !== levelOf(type)) screenCore.UnitySendEvent('SET_PARAM', { index: type * 10 + level });
        }

        applyLoading();
        ui.name.value = value.indexOf('u:') === 0 ? preset.name : '';
        sendValues();
        refresh();
    }

    function knownRules(rules) {
        var kept = {};
        var list = (data && data.rules) || [];

        for (var i = 0; i < list.length; i++) {
            var id = list[i].id;
            if (Object.prototype.hasOwnProperty.call(rules, id) && typeof rules[id] === 'string' && rules[id] !== '') kept[id] = rules[id];
        }

        return kept;
    }

    function savePreset() {
        var name = ui.name.value.trim();

        if (!name) return;

        if (isBuiltInName(name)) {
            say(words.nameTaken);
            return;
        }

        if (!findIn(data.presets || [], name) && (data.presets || []).length >= 50) {
            say(words.full);
            return;
        }

        var preset = { name: name, levels: lastLevels.slice(), values: set, rules: others };

        if (waves !== null) preset.extraWaves = waves;

        send('save', JSON.stringify(preset));
        say(words.saved);
    }

    function deletePreset() {
        var value = ui.select.value;

        if (value.indexOf('u:') !== 0) return;

        send('delete', value.substring(2));
        say(words.deleted);
    }

    function setOpen(open) {
        isOpen = open;
        setClass(ui.veil, 'shown', open);

        if (open) say('');

        refresh();
    }

    // While any value is fine-tuned the screen shows its own Custom page: the world is no longer one of the game's presets.
    function keepCustom() {
        var custom = (screenState.presets || []).length;

        if (custom > 0 && count() > 0 && screenState.focusIdx !== custom) screenState.focusIdx = custom;
    }

    // Picking one of the game's presets with its arrows or dots means that preset as it is, so the values set here go.
    function pickedGamePreset(target) {
        var custom = (screenState.presets || []).length;
        var pages = custom + 1;

        if (custom === 0) return false;

        var arrow = target.closest('.ds-hero-arrow');

        if (arrow) {
            var dir = arrow.parentNode && arrow.parentNode.firstElementChild === arrow ? -1 : 1;

            return (screenState.focusIdx + dir + pages) % pages !== custom;
        }

        var dot = target.closest('.ds-dot');

        if (dot && dot.parentNode) return Array.prototype.indexOf.call(dot.parentNode.children, dot) !== custom;

        return false;
    }

    function refresh() {
        if (!ui) return;

        var n = count() + Object.keys(others).length;
        keepCustom();
        setText(ui.button, words.open + (n > 0 ? ' (' + n + ' ' + words.changed + ')' : ''));
        setClass(ui.button, 'on', n > 0);

        if (!isOpen) return;

        var changedTypes = {};

        for (var key in rows) {
            var r = rows[key];
            var v = valueOf(r.knob);
            var changed = Object.prototype.hasOwnProperty.call(set, key);

            if (Number(r.slider.value) !== v) r.slider.value = String(v);

            setText(r.value, show(r.knob, v));
            setClass(r.row, 'changed', changed);

            if (changed) changedTypes[r.knob.type] = true;
        }

        if (waves !== null) changedTypes[4] = true;

        for (var type = 1; type <= TYPES; type++) {
            setText(ui.groups[type].level, levelName(type));
            setClass(ui.groups[type].name, 'changed', !!changedTypes[type]);
        }

        for (var i = 0; i < ui.waves.length; i++) setClass(ui.waves[i].button, 'on', ui.waves[i].choice === waves);

        setClass(ui.wavesRow, 'changed', waves !== null);
        refreshOthers();
        fillPresets();
    }

    // The screen's own reset goes back to the default preset; the values set here go with it.
    doc.addEventListener('click', function (event) {
        var target = event.target;

        if (!target || !target.closest) return;

        if (target.closest('.ds-corner-btn.right') || pickedGamePreset(target)) resetAll();
    }, true);

    Vue.watch(function () { return screenState.selection.levels; }, onLevels);
    Vue.watch(function () { return screenState.focusIdx; }, keepCustom);

    window.__slcdiff = {
        init: function (next) {
            if (!next || !next.knobs) throw new Error('no data');

            var first = data === null;

            data = next;
            words = next.words || {};
            knobs = next.knobs;
            build();

            if (ui && message) setText(ui.message, message);

            if (first && next.open) isOpen = true;

            setClass(ui.veil, 'shown', isOpen);
            sendValues();
            refresh();
        }
    };
})();
