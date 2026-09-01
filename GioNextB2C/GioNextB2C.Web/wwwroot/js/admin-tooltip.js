/* Admin Modern Tooltip — tüm title='...' attribute'lerini şık tooltip'e çevirir.
   Blazor SignalR render'larında da DOM mutation observer ile çalışır. */
(function () {
    if (window.__gnTipReady) return;
    window.__gnTipReady = true;

    var css = `
[data-admin-tip] { position: relative; }
/* Default: tooltip ALTTA */
[data-admin-tip]:hover::after {
    content: attr(data-admin-tip);
    position: absolute; top: calc(100% + 10px); left: 50%;
    transform: translateX(-50%);
    background: linear-gradient(135deg, #1f2937, #0f172a);
    color: #fff; padding: 7px 12px; border-radius: 7px;
    font-size: .77rem; font-weight: 600; white-space: nowrap;
    pointer-events: none; z-index: 100000;
    box-shadow: 0 8px 20px rgba(0,0,0,.32);
    animation: gnTipIn .15s ease-out;
}
[data-admin-tip]:hover::before {
    content: ''; position: absolute; top: calc(100% + 4px); left: 50%;
    transform: translateX(-50%);
    border: 6px solid transparent; border-bottom-color: #0f172a;
    z-index: 100000; pointer-events: none;
}
/* Bazı butonlarda manuel üstte göster için data-tip-pos="top" */
[data-admin-tip][data-tip-pos="top"]:hover::after {
    top: auto; bottom: calc(100% + 10px);
}
[data-admin-tip][data-tip-pos="top"]:hover::before {
    top: auto; bottom: calc(100% + 4px);
    border-bottom-color: transparent; border-top-color: #0f172a;
}
@keyframes gnTipIn { from { opacity: 0; transform: translateX(-50%) translateY(-4px); } to { opacity: 1; transform: translateX(-50%) translateY(0); } }
`;
    var style = document.createElement('style');
    style.textContent = css;
    document.head.appendChild(style);

    function process(root) {
        if (!root || !root.querySelectorAll) return;
        var nodes = root.querySelectorAll('button[title], a[title], [title][role]');
        for (var i = 0; i < nodes.length; i++) {
            var el = nodes[i];
            var t = el.getAttribute('title');
            if (t && !el.hasAttribute('data-admin-tip')) {
                el.setAttribute('data-admin-tip', t);
                el.removeAttribute('title');
            }
        }
        // self
        if (root.nodeType === 1 && root.tagName) {
            var rt = root.getAttribute && root.getAttribute('title');
            if (rt && !root.hasAttribute('data-admin-tip') && (root.tagName === 'BUTTON' || root.tagName === 'A')) {
                root.setAttribute('data-admin-tip', rt);
                root.removeAttribute('title');
            }
        }
    }

    // Hover sırasında tooltip alanına yer var mı kontrol et — yoksa üste döndür
    function bindSmartPlacement(root) {
        if (!root || !root.querySelectorAll) return;
        var nodes = root.querySelectorAll('[data-admin-tip]');
        for (var i = 0; i < nodes.length; i++) {
            var el = nodes[i];
            if (el.__gnTipBound) continue;
            el.__gnTipBound = true;
            el.addEventListener('mouseenter', function () {
                try {
                    var r = this.getBoundingClientRect();
                    var spaceBelow = window.innerHeight - r.bottom;
                    var spaceAbove = r.top;
                    // Alt'ta kart içinde kapsayan parent var mı kontrol et
                    var ovParent = this.closest('.bn-card-foot, .col-card-foot, .pv-card-foot, .sm-card-foot, .gw-card-foot, .br-card-foot');
                    // Eğer altta 50px'den az yer varsa veya parent kart-footer'sa → üste
                    if (spaceBelow < 50 || (ovParent && spaceAbove > 30)) {
                        this.setAttribute('data-tip-pos', 'top');
                    } else {
                        this.removeAttribute('data-tip-pos');
                    }
                } catch (e) { /* ignore */ }
            });
        }
    }

    function start() {
        process(document.body);
        bindSmartPlacement(document.body);
        var mo = new MutationObserver(function (mutations) {
            for (var m = 0; m < mutations.length; m++) {
                var added = mutations[m].addedNodes;
                for (var a = 0; a < added.length; a++) {
                    var n = added[a];
                    if (n && n.nodeType === 1) { process(n); bindSmartPlacement(n); }
                }
                // attribute change — Blazor title update
                if (mutations[m].type === 'attributes' && mutations[m].attributeName === 'title') {
                    process(mutations[m].target);
                }
            }
        });
        mo.observe(document.body, { childList: true, subtree: true, attributes: true, attributeFilter: ['title'] });
    }
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', start);
    } else {
        start();
    }
})();
