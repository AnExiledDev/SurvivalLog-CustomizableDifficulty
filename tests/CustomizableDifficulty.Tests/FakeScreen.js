// Just enough of the game's difficulty screen (DifficultySelect.html) for page.js to run in Jint: the screen's state,
// its line to the game, Vue.watch, and the tags drawn in their groups the way the screen draws them. Test code only;
// nothing here ships.
var window = this;

window.top = window;
window.vuplex = { sent: [], postMessage: function (message) { window.vuplex.sent.push(message); } };

// Timers never fire: the tests drive the page by hand.
function setTimeout() { return 0; }

function clearTimeout() {}

var FakeElement = class {
    constructor(tagName, className) {
        var element = this;

        this.tagName = String(tagName).toUpperCase();
        this.id = '';
        this.parentNode = null;
        this.children = [];
        this.textContent = '';
        this.dataset = {};
        this.style = {};
        this.listeners = [];
        this.html = '';
        this.drawn = {};
        this.classes = className ? className.split(' ') : [];
        this.classList = {
            contains: function (name) { return element.classes.indexOf(name) >= 0; },
            add: function (name) { if (element.classes.indexOf(name) < 0) element.classes.push(name); },
            remove: function (name) { element.classes = element.classes.filter(function (c) { return c !== name; }); },
            toggle: function (name, force) {
                var isOn = force === undefined ? element.classes.indexOf(name) < 0 : !!force;

                if (isOn) element.classList.add(name);
                else element.classList.remove(name);

                return isOn;
            }
        };
    }

    get className() { return this.classes.join(' '); }

    set className(value) { this.classes = String(value).split(' ').filter(function (c) { return c; }); }

    // A few small pieces are drawn as an HTML string. The fake keeps the string and hands out a stand-in for each class
    // in it that the script looks up.
    get innerHTML() { return this.html; }

    set innerHTML(value) {
        this.html = String(value);
        this.children = [];
        this.drawn = {};
    }

    set outerHTML(value) {
        var classes = /class="([^"]*)"/.exec(value);
        var next = new FakeElement('div', classes ? classes[1] : '');

        next.html = String(value);
        this.after(next);
        this.remove();
    }

    get previousElementSibling() {
        if (!this.parentNode) return null;

        return this.parentNode.children[this.parentNode.children.indexOf(this) - 1] || null;
    }

    get firstElementChild() { return this.children[0] || null; }

    get firstChild() { return this.children[0] || null; }

    get childNodes() { return this.children; }

    get nextSibling() {
        if (!this.parentNode) return null;

        return this.parentNode.children[this.parentNode.children.indexOf(this) + 1] || null;
    }

    get ownerDocument() { return document; }

    get isConnected() { return documentElement.contains(this); }

    setAttribute(name, value) { this[name] = String(value); }

    removeAttribute(name) { delete this[name]; }

    focus() { document.activeElement = this; }

    blur() { if (document.activeElement === this) document.activeElement = null; }

    select() {}

    scrollIntoView() {}

    getClientRects() { return []; }

    insertBefore(child, next) {
        child.remove();
        child.parentNode = this;

        if (next) this.children.splice(this.children.indexOf(next), 0, child);
        else this.children.push(child);

        return child;
    }

    removeChild(child) {
        child.remove();

        return child;
    }

    appendChild(child) {
        child.remove();
        child.parentNode = this;
        this.children.push(child);

        return child;
    }

    remove() {
        if (!this.parentNode) return;

        this.parentNode.children.splice(this.parentNode.children.indexOf(this), 1);
        this.parentNode = null;
    }

    after(node) {
        var parent = this.parentNode;

        if (!parent) return;

        node.remove();
        parent.children.splice(parent.children.indexOf(this) + 1, 0, node);
        node.parentNode = parent;
    }

    contains(node) {
        for (var n = node; n; n = n.parentNode) {
            if (n === this) return true;
        }

        return false;
    }

    addEventListener(type, listener) { this.listeners.push({ type: type, listener: listener }); }

    dispatch(type, event) {
        this.listeners.filter(function (l) { return l.type === type; }).forEach(function (l) { l.listener(event); });
    }

    // An event as the browser hands it to the listeners of the element and of everything around it.
    dispatchUp(type) {
        var event = { type: type, target: this, stopPropagation: function () {}, preventDefault: function () {} };

        for (var n = this; n; n = n.parentNode) n.dispatch(type, event);
    }

    matches(selector) {
        var step = /^(\w*)((?:[.#][\w-]+)*)(?:\[data-([\w-]+)\])?$/.exec(selector);
        var element = this;

        if (!step) throw new Error('the fake screen does not know the selector "' + selector + '"');
        if (step[1] && element.tagName !== step[1].toUpperCase()) return false;
        if (step[3] && !Object.prototype.hasOwnProperty.call(element.dataset, step[3])) return false;

        return (step[2].match(/[.#][\w-]+/g) || []).every(function (part) {
            return part[0] === '#' ? element.id === part.slice(1) : element.classList.contains(part.slice(1));
        });
    }

    closest(selector) {
        for (var n = this; n && n.matches; n = n.parentNode) {
            if (n.matches(selector)) return n;
        }

        return null;
    }

    querySelectorAll(selector) {
        return descendantsOf(this).filter(function (element) { return element.matches(selector); });
    }

    querySelector(selector) {
        return this.querySelectorAll(selector)[0] || drawnIn(this, selector);
    }
};

function descendantsOf(root) {
    var found = [];

    root.children.forEach(function walk(child) {
        found.push(child);
        child.children.forEach(walk);
    });

    return found;
}

// The stand-in for ".name" when the element's HTML has an element with that class, else null.
function drawnIn(element, selector) {
    var single = /^\.([\w-]+)$/.exec(selector);

    if (!single) return null;

    var name = single[1];
    var hasClass = (element.html.match(/class="[^"]*"/g) || []).some(function (attr) {
        return attr.slice(7, -1).split(' ').indexOf(name) >= 0;
    });

    if (!hasClass) return null;
    if (!element.drawn[name]) element.drawn[name] = new FakeElement('div', name);

    return element.drawn[name];
}

var documentElement = new FakeElement('html');

var document = {
    documentElement: documentElement,
    head: documentElement.appendChild(new FakeElement('head')),
    body: documentElement.appendChild(new FakeElement('body')),
    activeElement: null,
    listeners: [],
    createElement: function (tagName) { return new FakeElement(tagName); },
    getElementById: function (id) {
        return descendantsOf(documentElement).filter(function (element) { return element.id === id; })[0] || null;
    },
    querySelector: function (selector) { return documentElement.querySelector(selector); },
    querySelectorAll: function (selector) { return documentElement.querySelectorAll(selector); },
    addEventListener: function (type, listener) { document.listeners.push({ type: type, listener: listener }); }
};

// Vue.watch as the page uses it: a watcher runs only when flush() finds its value changed.
var watchers = [];

var Vue = {
    watch: function (getter, callback) {
        watchers.push({ getter: getter, callback: callback, last: JSON.stringify(getter()) });
    }
};

function flush() {
    watchers.forEach(function (w) {
        var now = JSON.stringify(w.getter());

        if (now === w.last) return;

        w.last = now;
        w.callback();
    });
}

// The screen's line to the game. Every message is kept as "ACTION {json}".
var core = {
    sent: [],
    UnitySendEvent: function (action, data) { core.sent.push(action + ' ' + JSON.stringify(data)); }
};

var PARAM_NAMES = ['Starting Funds', 'Prep Time', 'Survival Consumption', 'Zombie Horde Intensity', 'Extreme Weather',
    'Exploration Resources', 'Day Length', 'Self-Production', 'Prices', 'Power Load'];

// How the screen groups its tags, from DifficultySelect.html in game 1.2.
var PARAM_GROUPS = [[1, 2], [3, 5, 10], [4], [6, 8, 9], [7]];

// The levels each setting has in the game's table: Day Length has 1 to 3, the three Hard settings 2 to 4.
function levelsOf(type) {
    if (type === 7) return [1, 2, 3];
    if (type > 7) return [2, 3, 4];

    return [1, 2, 3, 4];
}

var HARD_LEVELS = '2;3;2;3;3;4;1;4;4;4';

var state = {
    presets: [
        { presetId: 1, name: 'Relaxed', desc: '', isDefault: 0, isHard: 0 },
        { presetId: 2, name: 'Standard', desc: '', isDefault: 1, isHard: 0 },
        { presetId: 3, name: 'Tough', desc: '', isDefault: 0, isHard: 0 },
        { presetId: 4, name: 'Brutal', desc: '', isDefault: 0, isHard: 0 },
        { presetId: 5, name: 'Story', desc: '', isDefault: 0, isHard: 0 },
        { presetId: 6, name: 'Hard', desc: '', isDefault: 0, isHard: 1 }
    ],
    params: [],
    selection: { levels: '', selectedPresetId: 0 },
    localText: {},
    focusIdx: 0
};

PARAM_NAMES.forEach(function (name, i) {
    levelsOf(i + 1).forEach(function (level) {
        state.params.push({ paramType: i + 1, level: level, paramName: name, levelName: 'L' + level, effectDesc: '' });
    });
});

// spec: { hard } puts the screen on Hard with Hard's levels; otherwise it is on Standard with every level at 2.
function buildScreen(spec) {
    var isHard = !!spec.hard;
    var presetId = isHard ? 6 : 2;
    var tags = document.body.appendChild(new FakeElement('div', isHard ? 'ds-tags hard' : 'ds-tags'));

    state.selection.levels = isHard ? HARD_LEVELS : '2;2;2;2;2;2;1;2;2;2';
    state.selection.selectedPresetId = presetId;
    state.focusIdx = state.presets.findIndex(function (p) { return p.presetId === presetId; });

    PARAM_GROUPS.forEach(function (types) {
        var group = tags.appendChild(new FakeElement('div', 'ds-group'));
        var row = new FakeElement('div', 'ds-group-tags');

        group.appendChild(new FakeElement('div', 'ds-group-label'));
        group.appendChild(row);

        types.forEach(function (type) {
            var tag = row.appendChild(new FakeElement('div', type > 7 ? 'ds-tag collapsed' : 'ds-tag'));

            tag.appendChild(new FakeElement('div', 'ds-tag-name')).textContent = PARAM_NAMES[type - 1];
        });
    });
}

function tagNamed(name) {
    return document.querySelectorAll('.ds-tag').filter(function (tag) { return tag.querySelector('.ds-tag-name').textContent === name; })[0];
}

// The setting the tuned mark on a tag points at, or '' for a tag with no mark.
function markOn(name) {
    var mark = tagNamed(name).querySelector('.cdx-mark');

    return mark ? String(mark.dataset.type) : '';
}

// A click on an element of the panel that carries these data- values, as the browser hands it to the panel.
function clickPanel(data) {
    var root = document.getElementById('cdx');
    var target = root.appendChild(new FakeElement('span'));

    Object.keys(data).forEach(function (key) { target.dataset[key] = String(data[key]); });
    root.dispatch('click', { target: target, stopPropagation: function () {}, preventDefault: function () {} });
}

// Types into one of the panel's boxes, found by its data- values, and leaves it when the box only counts then.
function typePanel(data, value, isLeft) {
    var box = shownIn(document.getElementById('cdx')).filter(function (node) {
        return node.tagName === 'INPUT' && Object.keys(data).every(function (key) { return node.dataset[key] === String(data[key]); });
    })[0];

    if (!box) throw new Error('no box for ' + JSON.stringify(data));

    box.value = value;
    box.dispatchUp(isLeft ? 'change' : 'input');
}

// The panel's elements the player can see.
function shownIn(root) {
    var found = [];

    (function walk(node) {
        if (node.style.display === 'none') return;

        found.push(node);
        node.children.forEach(walk);
    })(root);

    return found;
}

// What an element shows, written out as HTML: classes, ids, data- values, what a box holds, and the text.
function htmlOf(node) {
    if (node.style.display === 'none') return '';

    var tag = node.tagName.toLowerCase();
    var out = '<' + tag + (node.id ? ' id="' + node.id + '"' : '') + (node.className ? ' class="' + node.className + '"' : '');

    Object.keys(node.dataset).forEach(function (key) { out += ' data-' + key + '="' + node.dataset[key] + '"'; });

    if (node.value !== undefined) out += ' value="' + node.value + '"';

    return out + '>' + (node.html || node.textContent) + node.children.map(htmlOf).join('') + '</' + tag + '>';
}

// The rows of values the panel shows now, by key.
function rowsShown() {
    return shownIn(document.getElementById('cdx')).filter(function (node) { return node.classList.contains('cdx-row') && node.dataset.key; })
        .map(function (node) { return node.dataset.key; }).join(',');
}

function panelHtml() {
    return htmlOf(document.getElementById('cdx'));
}
