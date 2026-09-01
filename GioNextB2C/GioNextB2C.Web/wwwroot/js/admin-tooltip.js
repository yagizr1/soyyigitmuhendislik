/* Admin Modern Tooltip — tüm title='...' attribute'lerini şık tooltip'e çevirir.
   Blazor SignalR render'larında da DOM mutation observer ile çalışır.

   Neden pseudo-element değil de body seviyesinde tek bir öğe:
   Tooltip önceden ::after/::before ile tetikleyicinin İÇİNDE çiziliyordu. Kart
   bileşenlerinin çoğunda `overflow: hidden` var (.gw-card, .bn-card, ...), bu yüzden
   kart dibindeki butonların tooltip'i kırpılıyordu — ekranda yarım bir koyu şerit
   olarak kalıyordu. Pseudo-element kapsayıcısının overflow'undan kaçamaz; ne kadar
   z-index verilirse verilsin.

   Ayrıca eski "yer yoksa üste çevir" mantığı `.gw-card-foot` gibi sınıflar arıyordu
   ama gerçek sınıflar `.gw-card-footer` — yani hiç eşleşmiyordu. Sabit sınıf listesi
   yerine artık gerçek görünür alan ölçülüyor.

   Şimdi: <body> altında position:fixed tek bir düğüm. Hiçbir kapsayıcı onu kırpamaz,
   konumu her hover'da viewport'a göre hesaplanır. */
(function () {
    if (window.__gnTipReady) return;
    window.__gnTipReady = true;

    var GAP = 10;        // tetikleyici ile balon arası
    var ARROW = 6;       // ok yarı genişliği
    var MARGIN = 8;      // viewport kenar payı

    var css = `
.gn-tip {
    position: fixed; z-index: 100000; pointer-events: none;
    top: 0; left: 0; opacity: 0; visibility: hidden;
    background: linear-gradient(135deg, #1f2937, #0f172a);
    color: #fff; padding: 7px 12px; border-radius: 7px;
    font-size: .77rem; font-weight: 600; line-height: 1.3;
    max-width: 280px; white-space: nowrap;
    box-shadow: 0 8px 20px rgba(0,0,0,.32);
    transition: opacity .13s ease-out;
}
.gn-tip.is-wrap { white-space: normal; }
.gn-tip.is-on { opacity: 1; visibility: visible; }
.gn-tip::after {
    content: ''; position: absolute; left: var(--x, 50%); margin-left: -6px;
    border: 6px solid transparent;
}
.gn-tip[data-pos="bottom"]::after { top: -12px; border-bottom-color: #1f2937; }
.gn-tip[data-pos="top"]::after { bottom: -12px; border-top-color: #0f172a; }
`;
    var style = document.createElement('style');
    style.textContent = css;
    document.head.appendChild(style);

    var tip = null;
    function bubble() {
        if (!tip) {
            tip = document.createElement('div');
            tip.className = 'gn-tip';
            tip.setAttribute('role', 'tooltip');
            document.body.appendChild(tip);
        }
        return tip;
    }

    var current = null;

    function show(el) {
        var text = el.getAttribute('data-admin-tip');
        if (!text) return;
        current = el;

        var b = bubble();
        b.textContent = text;
        b.classList.toggle('is-wrap', text.length > 42);
        b.classList.add('is-on');

        // Ölçüm için önce görünür yap, sonra konumla.
        var r = el.getBoundingClientRect();
        var w = b.offsetWidth, h = b.offsetHeight;

        // Dikey: altta yer varsa altta, yoksa üstte. Kapsayıcı overflow'u artık
        // önemli değil — balon body'de, yalnızca viewport sınırlıyor.
        var pos = (r.bottom + GAP + h + MARGIN <= window.innerHeight) ? 'bottom'
                : (r.top - GAP - h - MARGIN >= 0) ? 'top'
                : 'bottom';
        b.setAttribute('data-pos', pos);
        var top = pos === 'bottom' ? r.bottom + GAP : r.top - GAP - h;

        // Yatay: tetikleyiciye ortala, viewport dışına taşma varsa içeri çek.
        var centre = r.left + r.width / 2;
        var left = Math.round(centre - w / 2);
        left = Math.max(MARGIN, Math.min(left, window.innerWidth - w - MARGIN));

        b.style.top = Math.round(top) + 'px';
        b.style.left = left + 'px';

        // Ok tetikleyicinin ortasında kalsın: balon viewport kenarına çekilmiş
        // olabilir, o durumda ortası artık butonun ortası değildir.
        var arrow = Math.max(ARROW + 2, Math.min(centre - left, w - ARROW - 2));
        b.style.setProperty('--x', Math.round(arrow) + 'px');
    }

    function hide() {
        current = null;
        if (tip) tip.classList.remove('is-on');
    }

    // ---- title → data-admin-tip (native tooltip ile çakışmasın)
    function process(root) {
        if (!root || !root.querySelectorAll) return;
        var nodes = root.querySelectorAll('button[title], a[title], [title][role]');
        for (var i = 0; i < nodes.length; i++) convert(nodes[i]);
        if (root.nodeType === 1 && (root.tagName === 'BUTTON' || root.tagName === 'A')) convert(root);
    }
    function convert(el) {
        var t = el.getAttribute && el.getAttribute('title');
        if (t && !el.hasAttribute('data-admin-tip')) {
            el.setAttribute('data-admin-tip', t);
            el.removeAttribute('title');
        }
    }

    function start() {
        process(document.body);

        // Olay delegasyonu: her öğeye tek tek dinleyici bağlamaya gerek yok, bu
        // sayede Blazor yeniden render ettiğinde de kendiliğinden çalışır.
        document.addEventListener('mouseover', function (e) {
            var el = e.target.closest && e.target.closest('[data-admin-tip]');
            if (el && el !== current) show(el);
        }, true);
        document.addEventListener('mouseout', function (e) {
            var el = e.target.closest && e.target.closest('[data-admin-tip]');
            if (el && el === current) hide();
        }, true);
        // Klavye erişimi
        document.addEventListener('focusin', function (e) {
            var el = e.target.closest && e.target.closest('[data-admin-tip]');
            if (el) show(el);
        });
        document.addEventListener('focusout', hide);
        // Sayfa kayarsa balon tetikleyiciden kopar
        window.addEventListener('scroll', hide, true);
        window.addEventListener('resize', hide);
        document.addEventListener('click', hide, true);

        var mo = new MutationObserver(function (mutations) {
            for (var m = 0; m < mutations.length; m++) {
                var added = mutations[m].addedNodes;
                for (var a = 0; a < added.length; a++) {
                    var n = added[a];
                    if (n && n.nodeType === 1) process(n);
                }
                if (mutations[m].type === 'attributes' && mutations[m].attributeName === 'title') {
                    process(mutations[m].target);
                }
                // Tooltip'i açık olan öğe DOM'dan kalktıysa balonu kapat.
                if (current && !document.body.contains(current)) hide();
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
