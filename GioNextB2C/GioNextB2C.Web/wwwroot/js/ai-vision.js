// Faz E — Frontend AI Vision widget (try-on, room placement, recolor)
// Stiller: /css/ai-vision.css
// Kullanım:
//   window.aiVision.openTryOn(garmentImageUrl, garmentDesc)
//   window.aiVision.openRoomPlacement(productImageUrl)
//   window.aiVision.recolorImage(productImageUrl, hexColor) → Promise<{ success, outputUrl, error }>
(function () {
    'use strict';

    var MAX_MB = 8;
    var state = { file: null, objectUrl: null, timer: null, startedAt: 0, retry: null };

    /* ---------------------------------------------------------- iskelet */
    function ensureModal() {
        var m = document.getElementById('aiVisionModal');
        if (m) return m;

        var bd = document.createElement('div');
        bd.id = 'aiVisionModal';
        bd.className = 'aiv-bd';
        bd.setAttribute('role', 'dialog');
        bd.setAttribute('aria-modal', 'true');
        bd.setAttribute('aria-labelledby', 'aivTitle');
        bd.innerHTML =
            '<div class="aiv-modal">' +
                '<div class="aiv-head">' +
                    '<span class="aiv-head-ic"><span class="material-icons" id="aivHeadIcon">auto_awesome</span></span>' +
                    '<div class="aiv-head-txt">' +
                        '<h5 class="aiv-title" id="aivTitle">AI Vision</h5>' +
                        '<p class="aiv-sub" id="aivSub"></p>' +
                    '</div>' +
                    '<button type="button" class="aiv-close" id="aivClose" aria-label="Kapat"><span class="material-icons">close</span></button>' +
                '</div>' +
                '<div class="aiv-body" id="aivBody"></div>' +
                '<div class="aiv-foot" id="aivFooter"></div>' +
            '</div>';
        document.body.appendChild(bd);

        document.getElementById('aivClose').onclick = close;
        // Backdrop tıklaması kapatır, panel içi tıklama kapatmaz
        bd.addEventListener('click', function (e) { if (e.target === bd) close(); });
        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape' && bd.classList.contains('open')) close();
        });
        return bd;
    }

    function show() { ensureModal().classList.add('open'); document.body.style.overflow = 'hidden'; }
    function close() {
        var m = document.getElementById('aiVisionModal');
        if (m) m.classList.remove('open');
        document.body.style.overflow = '';
        stopTimer();
        clearFile();
    }

    function setHead(title, sub, icon) {
        document.getElementById('aivTitle').textContent = title;
        document.getElementById('aivSub').textContent = sub || '';
        if (icon) document.getElementById('aivHeadIcon').textContent = icon;
    }
    function setBody(html) { document.getElementById('aivBody').innerHTML = html; }
    function setFooter(html) { document.getElementById('aivFooter').innerHTML = html; }

    function steps(active) {
        var labels = ['Görsel seç', 'AI işliyor', 'Sonuç'];
        var out = '<div class="aiv-steps">';
        for (var i = 0; i < labels.length; i++) {
            var cls = i < active ? 'done' : (i === active ? 'active' : '');
            out += '<div class="aiv-step ' + cls + '"><span class="aiv-step-num">' +
                   (i < active ? '&#10003;' : (i + 1)) + '</span>' + labels[i] + '</div>';
            if (i < labels.length - 1) out += '<span class="aiv-step-line"></span>';
        }
        return out + '</div>';
    }

    function warn(msg) {
        var w = document.getElementById('aivWarn');
        if (!w) return;
        w.innerHTML = '<span class="material-icons">warning_amber</span><span>' + esc(msg) + '</span>';
        w.classList.add('show');
    }
    function clearWarn() {
        var w = document.getElementById('aivWarn');
        if (w) w.classList.remove('show');
    }

    function esc(s) {
        return String(s == null ? '' : s).replace(/[&<>"']/g, function (c) {
            return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c];
        });
    }

    /* ---------------------------------------------------------- dropzone */
    function dropzoneHtml(id, title, hint) {
        return '<label class="aiv-drop" id="' + id + '">' +
                   '<input type="file" accept="image/*" />' +
                   '<span class="material-icons">add_photo_alternate</span>' +
                   '<span class="aiv-drop-main">' + title + '</span>' +
                   '<span class="aiv-drop-hint">' + hint + '</span>' +
               '</label>';
    }

    function bindDropzone(id) {
        var zone = document.getElementById(id);
        if (!zone) return;
        var input = zone.querySelector('input[type=file]');

        input.addEventListener('change', function () { if (input.files && input.files[0]) takeFile(zone, input.files[0]); });

        ['dragenter', 'dragover'].forEach(function (ev) {
            zone.addEventListener(ev, function (e) { e.preventDefault(); e.stopPropagation(); zone.classList.add('over'); });
        });
        ['dragleave', 'drop'].forEach(function (ev) {
            zone.addEventListener(ev, function (e) { e.preventDefault(); e.stopPropagation(); zone.classList.remove('over'); });
        });
        zone.addEventListener('drop', function (e) {
            var f = e.dataTransfer && e.dataTransfer.files && e.dataTransfer.files[0];
            if (f) takeFile(zone, f);
        });
    }

    function takeFile(zone, file) {
        clearWarn();
        if (!/^image\//.test(file.type)) { warn('Yalnızca görsel dosyası yükleyebilirsiniz.'); return; }
        if (file.size > MAX_MB * 1024 * 1024) { warn('Dosya ' + MAX_MB + ' MB sınırını aşıyor (' + Math.round(file.size / 1048576) + ' MB).'); return; }

        clearFile();
        state.file = file;
        state.objectUrl = URL.createObjectURL(file);

        zone.classList.add('has-file');
        zone.innerHTML =
            '<img class="aiv-drop-preview" src="' + state.objectUrl + '" alt="" />' +
            '<button type="button" class="aiv-drop-clear" aria-label="Görseli kaldır"><span class="material-icons">close</span></button>' +
            '<span class="aiv-drop-name">' + esc(file.name) + ' · ' + Math.round(file.size / 1024) + ' KB</span>';

        zone.querySelector('.aiv-drop-clear').onclick = function (e) {
            e.preventDefault(); e.stopPropagation();
            resetDropzone(zone);
        };
        var start = document.getElementById('aivStart');
        if (start) start.disabled = false;
    }

    function resetDropzone(zone) {
        clearFile();
        var id = zone.id;
        var title = zone.dataset.title || 'Görsel seçin veya sürükleyin';
        var hint = zone.dataset.hint || '';
        zone.classList.remove('has-file');
        zone.outerHTML = dropzoneHtml(id, title, hint);
        var fresh = document.getElementById(id);
        if (fresh) { fresh.dataset.title = title; fresh.dataset.hint = hint; }
        bindDropzone(id);
        var start = document.getElementById('aivStart');
        if (start) start.disabled = true;
    }

    function clearFile() {
        if (state.objectUrl) { try { URL.revokeObjectURL(state.objectUrl); } catch (e) { } }
        state.objectUrl = null;
        state.file = null;
    }

    /* ---------------------------------------------------------- ilerleme */
    function loading(text, sub) {
        setFooter('<button type="button" class="aiv-btn aiv-btn-ghost" id="aivCancel">Kapat</button>');
        var c = document.getElementById('aivCancel');
        if (c) c.onclick = close;
        setBody(
            steps(1) +
            '<div class="aiv-loading">' +
                '<div class="aiv-spin"></div>' +
                '<p class="aiv-loading-txt" id="aivLoadTxt">' + esc(text) + '</p>' +
                '<p class="aiv-loading-sub">' + esc(sub || 'Replicate AI çalışıyor — 5 ile 60 saniye sürebilir.') + '</p>' +
                '<div class="aiv-progress"><div class="aiv-progress-bar" id="aivBar"></div></div>' +
                '<span class="aiv-timer" id="aivTimer">0.0 sn</span>' +
            '</div>');
        startTimer();
    }

    function loadingText(text) {
        var el = document.getElementById('aivLoadTxt');
        if (el) el.textContent = text;
    }

    function startTimer() {
        stopTimer();
        state.startedAt = Date.now();
        state.timer = setInterval(function () {
            var sec = (Date.now() - state.startedAt) / 1000;
            var t = document.getElementById('aivTimer');
            if (t) t.textContent = sec.toFixed(1) + ' sn';
            var bar = document.getElementById('aivBar');
            // 60 sn'de %92'ye yaklaşan yumuşak ilerleme (gerçek yüzde yok — model süresi belirsiz)
            if (bar) bar.style.width = Math.min(92, 12 + sec * 1.4).toFixed(0) + '%';
        }, 100);
    }
    function stopTimer() { if (state.timer) { clearInterval(state.timer); state.timer = null; } }

    /* ---------------------------------------------------------- sonuç */
    function renderResult(out, beforeUrl, beforeLabel) {
        stopTimer();
        if (out && out.success && out.outputUrl) {
            var secs = out.durationMs ? (out.durationMs / 1000).toFixed(1) + ' sn' : ((Date.now() - state.startedAt) / 1000).toFixed(1) + ' sn';
            setBody(
                steps(3) +
                '<div class="aiv-result-head"><span class="material-icons">check_circle</span> Hazır! (' + secs + ')</div>' +
                '<div class="aiv-compare">' +
                    (beforeUrl ? '<figure><figcaption>' + esc(beforeLabel || 'Öncesi') + '</figcaption><img src="' + esc(beforeUrl) + '" alt="" /></figure>' : '') +
                    '<figure class="aiv-after"><figcaption>AI Sonucu</figcaption><img src="' + esc(out.outputUrl) + '" alt="" /></figure>' +
                '</div>');
            setFooter(
                '<button type="button" class="aiv-btn aiv-btn-ghost" id="aivRetry"><span class="material-icons">refresh</span> Tekrar Dene</button>' +
                '<a class="aiv-btn aiv-btn-primary" href="' + esc(out.outputUrl) + '" download target="_blank" rel="noopener"><span class="material-icons">download</span> Görseli İndir</a>');
            var r = document.getElementById('aivRetry');
            if (r) r.onclick = function () { if (state.retry) state.retry(); };
        } else {
            setBody(
                steps(1) +
                '<div class="aiv-error"><span class="material-icons">error_outline</span>' +
                '<div><strong>İşlem tamamlanamadı.</strong><br>' + esc((out && out.error) || 'Bilinmeyen hata.') + '</div></div>');
            setFooter(
                '<button type="button" class="aiv-btn aiv-btn-ghost" id="aivCancel">Kapat</button>' +
                '<button type="button" class="aiv-btn aiv-btn-primary" id="aivRetry"><span class="material-icons">refresh</span> Tekrar Dene</button>');
            var c = document.getElementById('aivCancel'); if (c) c.onclick = close;
            var r2 = document.getElementById('aivRetry'); if (r2) r2.onclick = function () { if (state.retry) state.retry(); };
        }
    }

    /* ---------------------------------------------------------- api */
    async function uploadPhoto(file) {
        var fd = new FormData();
        fd.append('file', file);
        var r = await fetch('/api/ai-vision/upload-photo', { method: 'POST', body: fd });
        var j = await r.json().catch(function () { return {}; });
        if (!r.ok || !j.url) throw new Error(j.error || 'Fotoğraf yüklenemedi.');
        return j.url;
    }

    async function callApi(endpoint, body) {
        try {
            var r = await fetch('/api/ai-vision/' + endpoint, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(body)
            });
            return await r.json();
        } catch (e) {
            return { success: false, error: e.message };
        }
    }

    /* ---------------------------------------------------------- ekranlar */
    function tryOnScreen(garmentUrl, garmentDesc) {
        ensureModal();
        setHead('Sanal Olarak Dene', 'Giysiyi kendi fotoğrafınızda görün', 'checkroom');
        setBody(
            steps(0) +
            '<div class="aiv-cols">' +
                '<div>' +
                    '<p class="aiv-col-label">Ürün</p>' +
                    '<img class="aiv-prod-img" src="' + esc(garmentUrl) + '" alt="" />' +
                '</div>' +
                '<div>' +
                    '<p class="aiv-col-label">Sizin fotoğrafınız</p>' +
                    dropzoneHtml('aivDrop', 'Fotoğraf seçin veya sürükleyin', 'Tüm vücudunuzun göründüğü, düz arka planlı bir kare en iyi sonucu verir. Maks. ' + MAX_MB + ' MB.') +
                '</div>' +
            '</div>' +
            '<div class="aiv-warn" id="aivWarn"></div>' +
            '<button type="button" class="aiv-btn aiv-btn-primary aiv-btn-block" id="aivStart" disabled>' +
                '<span class="material-icons">auto_awesome</span> Sanal Denemeyi Başlat</button>');
        setFooter('<button type="button" class="aiv-btn aiv-btn-ghost" id="aivCancel">Kapat</button>');
        document.getElementById('aivCancel').onclick = close;
        var z = document.getElementById('aivDrop');
        z.dataset.title = 'Fotoğraf seçin veya sürükleyin';
        z.dataset.hint = 'Tüm vücudunuzun göründüğü, düz arka planlı bir kare en iyi sonucu verir. Maks. ' + MAX_MB + ' MB.';
        bindDropzone('aivDrop');
        show();

        document.getElementById('aivStart').onclick = async function () {
            if (!state.file) { warn('Önce bir fotoğraf seçin.'); return; }
            var localPreview = state.objectUrl;
            loading('Fotoğrafınız yükleniyor...');
            try {
                var humanUrl = await uploadPhoto(state.file);
                loadingText('Giysi sizin üzerinizde deneniyor...');
                var out = await callApi('try-on', { humanImageUrl: humanUrl, garmentImageUrl: garmentUrl, description: garmentDesc });
                renderResult(out, humanUrl || localPreview, 'Sizin fotoğrafınız');
            } catch (e) {
                renderResult({ success: false, error: e.message });
            }
        };
    }

    function roomScreen(productUrl) {
        ensureModal();
        setHead('Ürünü Odanızda Görün', 'Mobilyayı kendi odanıza yerleştirin', 'chair');
        setBody(
            steps(0) +
            '<div class="aiv-cols">' +
                '<div>' +
                    '<p class="aiv-col-label">Ürün</p>' +
                    '<img class="aiv-prod-img" src="' + esc(productUrl) + '" alt="" />' +
                '</div>' +
                '<div>' +
                    '<p class="aiv-col-label">Oda fotoğrafınız</p>' +
                    dropzoneHtml('aivDrop', 'Oda fotoğrafı seçin veya sürükleyin', 'Ürünü yerleştirmek istediğiniz alanın net göründüğü bir kare seçin. Maks. ' + MAX_MB + ' MB.') +
                    '<div class="aiv-field">' +
                        '<label for="aivPos">Konum (opsiyonel)</label>' +
                        '<input type="text" class="aiv-input" id="aivPos" placeholder="örn. pencere önü" />' +
                        '<div class="aiv-chips">' +
                            '<button type="button" class="aiv-chip" data-pos="sol köşe">sol köşe</button>' +
                            '<button type="button" class="aiv-chip" data-pos="sağ köşe">sağ köşe</button>' +
                            '<button type="button" class="aiv-chip" data-pos="pencere önü">pencere önü</button>' +
                            '<button type="button" class="aiv-chip" data-pos="odanın ortası">odanın ortası</button>' +
                        '</div>' +
                    '</div>' +
                '</div>' +
            '</div>' +
            '<div class="aiv-warn" id="aivWarn"></div>' +
            '<button type="button" class="aiv-btn aiv-btn-primary aiv-btn-block" id="aivStart" disabled>' +
                '<span class="material-icons">auto_awesome</span> Yerleştirmeyi Başlat</button>');
        setFooter('<button type="button" class="aiv-btn aiv-btn-ghost" id="aivCancel">Kapat</button>');
        document.getElementById('aivCancel').onclick = close;
        var z = document.getElementById('aivDrop');
        z.dataset.title = 'Oda fotoğrafı seçin veya sürükleyin';
        z.dataset.hint = 'Ürünü yerleştirmek istediğiniz alanın net göründüğü bir kare seçin. Maks. ' + MAX_MB + ' MB.';
        bindDropzone('aivDrop');
        Array.prototype.forEach.call(document.querySelectorAll('.aiv-chip'), function (chip) {
            chip.onclick = function () { document.getElementById('aivPos').value = chip.dataset.pos; };
        });
        show();

        document.getElementById('aivStart').onclick = async function () {
            if (!state.file) { warn('Önce oda fotoğrafını seçin.'); return; }
            var pos = (document.getElementById('aivPos') || {}).value || '';
            loading('Oda fotoğrafı yükleniyor...');
            try {
                var roomUrl = await uploadPhoto(state.file);
                loadingText('Ürün odanıza yerleştiriliyor...');
                var out = await callApi('room-placement', { roomImageUrl: roomUrl, productImageUrl: productUrl, position: pos });
                renderResult(out, roomUrl, 'Odanız');
            } catch (e) {
                renderResult({ success: false, error: e.message });
            }
        };
    }

    window.aiVision = {
        openTryOn: function (garmentUrl, garmentDesc) {
            state.retry = function () { tryOnScreen(garmentUrl, garmentDesc); };
            tryOnScreen(garmentUrl, garmentDesc);
        },
        openRoomPlacement: function (productUrl) {
            state.retry = function () { roomScreen(productUrl); };
            roomScreen(productUrl);
        },
        recolorImage: function (imageUrl, hexColor) {
            return callApi('recolor', { imageUrl: imageUrl, hexColor: hexColor });
        },
        checkStatus: async function () {
            var r = await fetch('/api/ai-vision/status');
            return await r.json();
        },
        close: close
    };
})();
