/* Gömülü bayrak emoji renderer — Windows server'da color emoji yok.
   Sayfadaki 🇹🇷 🇬🇧 🇸🇦 🇩🇪 🇫🇷 🇷🇺 🇪🇸 🇮🇹 🇺🇸 text node'larını
   /img/flags/<cc>.svg ile değiştirir (Twemoji SVG). MutationObserver ile
   Blazor SignalR render'larında da çalışır. */
(function () {
    if (window.__gnFlagReady) return;
    window.__gnFlagReady = true;

    var map = {
        '🇹🇷': 'tr', // TR
        '🇬🇧': 'gb', // GB
        '🇺🇸': 'us', // US
        '🇸🇦': 'sa', // SA
        '🇩🇪': 'de', // DE
        '🇫🇷': 'fr', // FR
        '🇷🇺': 'ru', // RU
        '🇪🇸': 'es', // ES
        '🇮🇹': 'it'  // IT
    };
    var keys = Object.keys(map);
    // Surrogate pair'ler unicode property escapes ile değil, alternation ile match edilir
    var pattern = new RegExp(keys.join('|'), 'g');

    function makeImg(text) {
        var cc = map[text];
        var img = document.createElement('img');
        img.src = '/img/flags/' + cc + '.svg';
        img.alt = text;
        img.setAttribute('data-flag', cc);
        img.style.cssText = 'display:inline-block;width:1em;height:1em;vertical-align:-2px;margin:0 2px;';
        return img;
    }

    function replaceText(node) {
        var t = node.nodeValue;
        if (!t) return;
        pattern.lastIndex = 0;
        if (!pattern.test(t)) return;
        pattern.lastIndex = 0;

        var parent = node.parentNode;
        if (!parent) return;
        var frag = document.createDocumentFragment();
        var last = 0, m;
        while ((m = pattern.exec(t)) !== null) {
            if (m.index > last) frag.appendChild(document.createTextNode(t.slice(last, m.index)));
            frag.appendChild(makeImg(m[0]));
            last = m.index + m[0].length;
        }
        if (last < t.length) frag.appendChild(document.createTextNode(t.slice(last)));
        parent.replaceChild(frag, node);
    }

    function walk(root) {
        if (!root) return;
        if (root.nodeType === 3) { replaceText(root); return; }
        if (root.nodeType !== 1) return;
        var tag = root.tagName;
        if (tag === 'SCRIPT' || tag === 'STYLE' || tag === 'TEXTAREA' || tag === 'INPUT') return;
        // İterasyon sırasında DOM değişir; çocukları snapshot al
        var kids = [];
        for (var i = 0; i < root.childNodes.length; i++) kids.push(root.childNodes[i]);
        for (var j = 0; j < kids.length; j++) walk(kids[j]);
    }

    function start() {
        try { walk(document.body); } catch (e) { /* ignore */ }
        try {
            var mo = new MutationObserver(function (mutations) {
                for (var m = 0; m < mutations.length; m++) {
                    var added = mutations[m].addedNodes;
                    for (var a = 0; a < added.length; a++) {
                        var n = added[a];
                        if (!n) continue;
                        try { walk(n); } catch (e) { /* ignore */ }
                    }
                    if (mutations[m].type === 'characterData') {
                        try { replaceText(mutations[m].target); } catch (e) { /* ignore */ }
                    }
                }
            });
            mo.observe(document.body, { childList: true, subtree: true, characterData: true });
        } catch (e) { /* ignore */ }
    }
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', start);
    } else {
        start();
    }
})();
