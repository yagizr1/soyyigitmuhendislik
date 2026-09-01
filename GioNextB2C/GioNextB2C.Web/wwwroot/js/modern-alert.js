/* Modern Alert & Confirm — native window.alert/confirm yerine şık popup */
(function () {
    if (window.__gnAlertReady) return;
    window.__gnAlertReady = true;

    var css = `
.gn-alert-bd { position: fixed; inset: 0; background: rgba(15,23,42,.55); backdrop-filter: blur(2px); z-index: 99999; display: flex; align-items: center; justify-content: center; animation: gnFadeIn .15s; }
.gn-alert { background: #fff; border-radius: 14px; box-shadow: 0 25px 70px rgba(0,0,0,.32); width: 92%; max-width: 440px; overflow: hidden; animation: gnSlideUp .2s cubic-bezier(.2,.9,.4,1.2); }
.gn-alert-head { padding: 16px 22px; display: flex; align-items: center; gap: 12px; border-bottom: 1px solid #f1f5f9; }
.gn-alert-head .gn-ic { width: 38px; height: 38px; border-radius: 10px; display: inline-flex; align-items: center; justify-content: center; font-size: 22px; flex-shrink: 0; }
.gn-alert-head.info .gn-ic { background: #dbeafe; color: #1e40af; }
.gn-alert-head.warn .gn-ic { background: #fef3c7; color: #92400e; }
.gn-alert-head.err  .gn-ic { background: #fee2e2; color: #991b1b; }
.gn-alert-head.ok   .gn-ic { background: #d1fae5; color: #065f46; }
.gn-alert-head h5 { margin: 0; font-size: 1.02rem; font-weight: 700; color: #0f172a; }
.gn-alert-body { padding: 18px 22px 8px; color: #334155; font-size: .92rem; line-height: 1.55; }
.gn-alert-foot { padding: 12px 22px 18px; display: flex; gap: 8px; justify-content: flex-end; }
.gn-alert-btn { padding: 9px 18px; border-radius: 8px; border: 1px solid transparent; cursor: pointer; font-weight: 600; font-size: .85rem; display: inline-flex; align-items: center; gap: 6px; transition: all .15s; }
.gn-alert-btn-light { background: #fff; border-color: #cbd5e1; color: #334155; }
.gn-alert-btn-light:hover { background: #f8fafc; }
.gn-alert-btn-primary { background: #2563eb; color: #fff; }
.gn-alert-btn-primary:hover { background: #1d4ed8; }
.gn-alert-btn-danger { background: #dc2626; color: #fff; }
.gn-alert-btn-danger:hover { background: #b91c1c; }
@keyframes gnFadeIn { from { opacity: 0; } to { opacity: 1; } }
@keyframes gnSlideUp { from { transform: translateY(20px); opacity: .6; } to { transform: translateY(0); opacity: 1; } }
`;
    var style = document.createElement('style');
    style.textContent = css;
    document.head.appendChild(style);

    function detectKind(msg) {
        var m = (msg || '').toLowerCase();
        if (/hata|fail|error|başarısız|çökt|patladı/.test(m)) return 'err';
        if (/uyar|dikkat|emin|silinecek|geri al|warn|onay/.test(m)) return 'warn';
        if (/başarı|kaydedildi|tamamland|success/.test(m)) return 'ok';
        return 'info';
    }
    var ICONS = { info: 'info', warn: 'warning', err: 'error', ok: 'check_circle' };
    var TITLES = { info: 'Bilgi', warn: 'Uyarı', err: 'Hata', ok: 'Başarılı' };

    function showDialog(opts) {
        return new Promise(function (resolve) {
            var bd = document.createElement('div');
            bd.className = 'gn-alert-bd';
            var kind = opts.kind || detectKind(opts.message);
            var title = opts.title || TITLES[kind];
            var icon = opts.icon || ICONS[kind];
            var html = '<div class="gn-alert">'
                + '<div class="gn-alert-head ' + kind + '"><div class="gn-ic"><span class="material-icons" style="font-size:22px;">' + icon + '</span></div><h5>' + escapeHtml(title) + '</h5></div>'
                + '<div class="gn-alert-body">' + escapeHtml(opts.message || '').replace(/\n/g, '<br/>') + '</div>'
                + '<div class="gn-alert-foot">';
            if (opts.confirm) {
                html += '<button class="gn-alert-btn gn-alert-btn-light" data-act="cancel">' + (opts.cancelText || 'İptal') + '</button>';
                html += '<button class="gn-alert-btn ' + (kind === 'err' || kind === 'warn' ? 'gn-alert-btn-danger' : 'gn-alert-btn-primary') + '" data-act="ok">' + (opts.okText || 'Tamam') + '</button>';
            } else {
                html += '<button class="gn-alert-btn gn-alert-btn-primary" data-act="ok">' + (opts.okText || 'Tamam') + '</button>';
            }
            html += '</div></div>';
            bd.innerHTML = html;
            document.body.appendChild(bd);
            function close(res) { try { document.body.removeChild(bd); } catch (e) {} resolve(res); }
            bd.addEventListener('click', function (e) {
                if (e.target === bd) { close(opts.confirm ? false : true); return; }
                var b = e.target.closest('[data-act]'); if (!b) return;
                close(b.getAttribute('data-act') === 'ok');
            });
            document.addEventListener('keydown', function esc(e) {
                if (e.key === 'Escape') { document.removeEventListener('keydown', esc); close(false); }
                if (e.key === 'Enter')  { document.removeEventListener('keydown', esc); close(true); }
            });
            var firstBtn = bd.querySelector('.gn-alert-btn-primary, .gn-alert-btn-danger');
            if (firstBtn) firstBtn.focus();
        });
    }
    function escapeHtml(s) { return String(s).replace(/[&<>"']/g, function (c) { return ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[c]; }); }

    // window.alert override
    var nativeAlert = window.alert;
    window.alert = function (msg) {
        showDialog({ message: String(msg == null ? '' : msg) });
        // Native alert async olamaz, ama modern UX async — return undefined ok
    };
    // window.confirm override — async; eski kod await etmiyorsa true döner
    var nativeConfirm = window.confirm;
    window.confirm = function (msg) {
        // Sync confirm gerekirse fallback
        if (window.__forceNativeConfirm) return nativeConfirm.call(window, msg);
        showDialog({ message: String(msg == null ? '' : msg), confirm: true });
        return true;
    };
    // Yeni asenkron API'ler
    window.gnAlert = function (msg, opts) { return showDialog(Object.assign({ message: msg }, opts || {})); };
    window.gnConfirm = function (msg, opts) { return showDialog(Object.assign({ message: msg, confirm: true }, opts || {})); };
})();
