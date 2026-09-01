// Admin Resim Kırpıcı - Cropper.js + Pano + Upload entegrasyonu
// Kullanım: window.adminImagePicker.open({ folder, aspect, onResult })
(function () {
    let cropperInstance = null;
    let currentOpts = null;
    let elModal = null;
    let elImg = null;

    function createModal() {
        if (elModal) return elModal;
        const html = `
        <div id="ngImgPicker" style="display:none;position:fixed;inset:0;background:rgba(0,0,0,.7);z-index:1100;align-items:center;justify-content:center;">
            <div style="background:#fff;border-radius:12px;width:96%;max-width:780px;max-height:90vh;display:flex;flex-direction:column;overflow:hidden;box-shadow:0 25px 70px rgba(0,0,0,.35);">
                <div style="padding:14px 20px;border-bottom:1px solid #e9ecef;display:flex;align-items:center;gap:8px;">
                    <span class="material-icons" style="color:#c0392b;">crop</span>
                    <h5 style="margin:0;font-weight:700;flex:1;">Resim Kırpıcı</h5>
                    <button id="ngImgPickerClose" type="button" style="background:none;border:none;cursor:pointer;width:32px;height:32px;border-radius:6px;color:#6c757d;display:inline-flex;align-items:center;justify-content:center;"><span class="material-icons">close</span></button>
                </div>
                <div style="padding:14px 20px;border-bottom:1px solid #e9ecef;display:flex;flex-wrap:wrap;gap:8px;align-items:center;">
                    <label style="background:#3498db;color:#fff;padding:8px 14px;border-radius:6px;cursor:pointer;font-weight:600;font-size:.85rem;display:inline-flex;align-items:center;gap:6px;">
                        <span class="material-icons" style="font-size:18px;">file_upload</span> Dosya Seç
                        <input id="ngImgPickerFile" type="file" accept="image/*" style="display:none;" />
                    </label>
                    <button id="ngImgPickerPaste" type="button" style="background:#6c757d;color:#fff;padding:8px 14px;border-radius:6px;border:none;cursor:pointer;font-weight:600;font-size:.85rem;display:inline-flex;align-items:center;gap:6px;">
                        <span class="material-icons" style="font-size:18px;">content_paste</span> Panodan Yapıştır
                    </button>
                    <span style="margin-left:auto;font-size:.75rem;color:#6c757d;">📋 İpucu: Cmd/Ctrl+V tuşu ile pano yapıştır</span>
                </div>
                <div style="padding:14px 20px;border-bottom:1px solid #e9ecef;display:flex;flex-wrap:wrap;gap:6px;align-items:center;">
                    <span style="font-size:.78rem;color:#6c757d;font-weight:600;">Oran:</span>
                    <button class="ngAr" data-ratio="NaN" type="button">Serbest</button>
                    <button class="ngAr" data-ratio="1" type="button">1:1</button>
                    <button class="ngAr" data-ratio="1.3333" type="button">4:3</button>
                    <button class="ngAr" data-ratio="1.7778" type="button">16:9</button>
                    <button class="ngAr" data-ratio="0.5625" type="button">9:16</button>
                    <span style="margin:0 8px;color:#dee2e6;">|</span>
                    <button id="ngImgZoomIn" type="button" title="Yakınlaştır"><span class="material-icons" style="font-size:18px;">zoom_in</span></button>
                    <button id="ngImgZoomOut" type="button" title="Uzaklaştır"><span class="material-icons" style="font-size:18px;">zoom_out</span></button>
                    <button id="ngImgRotL" type="button" title="Sola Döndür"><span class="material-icons" style="font-size:18px;">rotate_left</span></button>
                    <button id="ngImgRotR" type="button" title="Sağa Döndür"><span class="material-icons" style="font-size:18px;">rotate_right</span></button>
                    <button id="ngImgReset" type="button" title="Sıfırla"><span class="material-icons" style="font-size:18px;">refresh</span></button>
                </div>
                <div style="flex:1;overflow:auto;padding:16px;background-color:#fff;background-image:linear-gradient(45deg,#e2e8f0 25%,transparent 25%),linear-gradient(-45deg,#e2e8f0 25%,transparent 25%),linear-gradient(45deg,transparent 75%,#e2e8f0 75%),linear-gradient(-45deg,transparent 75%,#e2e8f0 75%);background-size:20px 20px;background-position:0 0,0 10px,10px -10px,-10px 0;display:flex;align-items:center;justify-content:center;min-height:340px;">
                    <div id="ngImgArea" style="width:100%;text-align:center;">
                        <div style="color:#64748b;opacity:.85;padding:30px;font-weight:600;">📁 Bir görsel seçin veya panodan yapıştırın</div>
                    </div>
                </div>
                <div style="padding:14px 20px;border-top:1px solid #e9ecef;background:#f8f9fa;display:flex;gap:8px;justify-content:flex-end;">
                    <button id="ngImgCancel" type="button" style="padding:9px 16px;border-radius:6px;border:1px solid #ced4da;background:#fff;color:#495057;cursor:pointer;font-weight:600;">İptal</button>
                    <button id="ngImgSave" type="button" style="padding:9px 16px;border-radius:6px;border:none;background:#c0392b;color:#fff;cursor:pointer;font-weight:600;display:inline-flex;align-items:center;gap:6px;">
                        <span class="material-icons" style="font-size:18px;">save</span> Kaydet
                    </button>
                </div>
            </div>
        </div>`;
        const wrap = document.createElement('div');
        wrap.innerHTML = html;
        document.body.appendChild(wrap.firstElementChild);
        elModal = document.getElementById('ngImgPicker');

        // Style aspect-ratio buttons
        const styleBtn = (el) => {
            el.style.cssText = 'padding:6px 10px;border-radius:5px;border:1px solid #ced4da;background:#fff;cursor:pointer;font-size:.78rem;font-weight:600;color:#495057;';
        };
        elModal.querySelectorAll('.ngAr').forEach(styleBtn);
        ['ngImgZoomIn','ngImgZoomOut','ngImgRotL','ngImgRotR','ngImgReset'].forEach(id => {
            const b = document.getElementById(id);
            b.style.cssText = 'width:32px;height:32px;border-radius:5px;border:1px solid #ced4da;background:#fff;cursor:pointer;display:inline-flex;align-items:center;justify-content:center;color:#495057;';
        });

        // Event handlers
        document.getElementById('ngImgPickerClose').onclick = closeModal;
        document.getElementById('ngImgCancel').onclick = closeModal;
        document.getElementById('ngImgSave').onclick = saveCropped;
        document.getElementById('ngImgPickerFile').addEventListener('change', e => {
            if (e.target.files && e.target.files[0]) loadFile(e.target.files[0]);
        });
        document.getElementById('ngImgPickerPaste').onclick = pasteFromClipboard;
        document.getElementById('ngImgZoomIn').onclick = () => cropperInstance && cropperInstance.zoom(0.1);
        document.getElementById('ngImgZoomOut').onclick = () => cropperInstance && cropperInstance.zoom(-0.1);
        document.getElementById('ngImgRotL').onclick = () => cropperInstance && cropperInstance.rotate(-90);
        document.getElementById('ngImgRotR').onclick = () => cropperInstance && cropperInstance.rotate(90);
        document.getElementById('ngImgReset').onclick = () => cropperInstance && cropperInstance.reset();
        elModal.querySelectorAll('.ngAr').forEach(b => {
            b.onclick = () => {
                if (!cropperInstance) return;
                const r = parseFloat(b.dataset.ratio);
                cropperInstance.setAspectRatio(isNaN(r) ? NaN : r);
            };
        });

        // Pano dinleyici (modal açıkken)
        document.addEventListener('paste', e => {
            if (elModal.style.display !== 'flex') return;
            const items = e.clipboardData?.items || [];
            for (const it of items) {
                if (it.type.indexOf('image') === 0) {
                    const blob = it.getAsFile();
                    if (blob) loadFile(blob);
                    e.preventDefault();
                    return;
                }
            }
        });

        // ESC ile kapat
        document.addEventListener('keydown', e => {
            if (e.key === 'Escape' && elModal.style.display === 'flex') closeModal();
        });

        return elModal;
    }

    function closeModal() {
        if (cropperInstance) { cropperInstance.destroy(); cropperInstance = null; }
        const area = document.getElementById('ngImgArea');
        if (area) area.innerHTML = '<div style="color:#fff;opacity:.6;padding:30px;">📁 Bir görsel seçin veya panodan yapıştırın</div>';
        elModal.style.display = 'none';
        currentOpts = null;
    }

    function loadFile(file) {
        const reader = new FileReader();
        reader.onload = (e) => {
            const area = document.getElementById('ngImgArea');
            area.innerHTML = '';
            elImg = document.createElement('img');
            elImg.src = e.target.result;
            elImg.style.cssText = 'max-width:100%;display:block;';
            area.appendChild(elImg);

            if (cropperInstance) cropperInstance.destroy();
            const aspect = (currentOpts && currentOpts.aspect) || NaN;
            cropperInstance = new Cropper(elImg, {
                aspectRatio: aspect,
                viewMode: 1,
                background: false,
                autoCropArea: 1
            });
        };
        reader.readAsDataURL(file);
    }

    async function pasteFromClipboard() {
        try {
            if (navigator.clipboard && navigator.clipboard.read) {
                const items = await navigator.clipboard.read();
                for (const it of items) {
                    for (const t of it.types) {
                        if (t.startsWith('image/')) {
                            const blob = await it.getType(t);
                            loadFile(blob);
                            return;
                        }
                    }
                }
                alert('Pano boş veya görsel içermiyor. Önce bir görsel kopyalayın.');
            } else {
                alert('Tarayıcınız pano API\'sini desteklemiyor. Cmd/Ctrl+V deneyin.');
            }
        } catch (err) {
            alert('Pano erişimi reddedildi. Cmd/Ctrl+V deneyin.\n' + (err.message || ''));
        }
    }

    async function saveCropped() {
        if (!cropperInstance) { alert('Önce bir görsel seçin.'); return; }
        const opts = currentOpts;

        // Orijinal görsel şeffaf mı kontrol et (alpha kanalında 255'ten farklı piksel var mı)
        let hasTransparency = false;
        try {
            const probe = cropperInstance.getCroppedCanvas({ maxWidth: 64, maxHeight: 64 });
            if (probe) {
                const pctx = probe.getContext('2d');
                const data = pctx.getImageData(0, 0, probe.width, probe.height).data;
                for (let i = 3; i < data.length; i += 4) { if (data[i] < 255) { hasTransparency = true; break; } }
            }
        } catch (e) { /* CORS vb. — JPEG fallback */ }

        const canvas = cropperInstance.getCroppedCanvas({
            maxWidth: 2048,
            maxHeight: 2048,
            imageSmoothingQuality: 'high',
            fillColor: hasTransparency ? 'transparent' : '#ffffff'
        });
        // Resize to ≤1024 if larger
        let finalCanvas = canvas;
        if (canvas.width > 1024 || canvas.height > 1024) {
            const scale = 1024 / Math.max(canvas.width, canvas.height);
            const c2 = document.createElement('canvas');
            c2.width = Math.round(canvas.width * scale);
            c2.height = Math.round(canvas.height * scale);
            const ctx = c2.getContext('2d');
            ctx.imageSmoothingQuality = 'high';
            ctx.drawImage(canvas, 0, 0, c2.width, c2.height);
            finalCanvas = c2;
        }
        // Şeffaf görseller PNG, opak görseller JPEG (boyut/kalite optimum)
        const mime = hasTransparency ? 'image/png' : 'image/jpeg';
        const ext  = hasTransparency ? 'png' : 'jpg';
        const quality = hasTransparency ? undefined : 0.88;
        finalCanvas.toBlob(async (blob) => {
            const fd = new FormData();
            fd.append('file', blob, 'crop.' + ext);
            fd.append('folder', (opts && opts.folder) || 'general');
            try {
                const res = await fetch('/api/admin/image-upload', { method: 'POST', body: fd });
                if (!res.ok) { alert('Yükleme başarısız: ' + res.status); return; }
                const json = await res.json();
                if (opts && typeof opts.onResult === 'function') opts.onResult(json.url);
                closeModal();
            } catch (e) { alert('Hata: ' + e.message); }
        }, mime, quality);
    }

    window.adminImagePicker = {
        open(opts) {
            createModal();
            currentOpts = opts || {};
            elModal.style.display = 'flex';
        },
        // Blazor wrapper: id ile DotNet callback'i geri çağırır
        openForBlazor(id, folder, aspectStr) {
            createModal();
            const ratios = { '1:1': 1, '16:9': 16/9, '4:3': 4/3, '9:16': 9/16, '3:2': 3/2 };
            currentOpts = {
                folder: folder || 'general',
                aspect: ratios[aspectStr] || NaN,
                onResult: (url) => {
                    DotNet.invokeMethodAsync('GioNextB2C.Web', 'ImagePickerResult', id, url);
                }
            };
            elModal.style.display = 'flex';
        },
        // Inline pano yapıştır: kullanıcı butonu modal AÇMADAN tıklarsa
        // panodan görsel al, Cropper modal'ı aç + image'ı yükle.
        async pasteForBlazor(id, folder, aspectStr) {
            try {
                if (!navigator.clipboard || !navigator.clipboard.read) {
                    alert('Tarayıcınız pano API\'sini desteklemiyor. "Görsel Seç" butonunu kullanın.');
                    return;
                }
                const items = await navigator.clipboard.read();
                let blob = null;
                for (const it of items) {
                    for (const t of it.types) {
                        if (t.startsWith('image/')) { blob = await it.getType(t); break; }
                    }
                    if (blob) break;
                }
                if (!blob) { alert('Pano boş veya görsel içermiyor. Önce bir görsel kopyalayın.'); return; }
                createModal();
                const ratios = { '1:1': 1, '16:9': 16/9, '4:3': 4/3, '9:16': 9/16, '3:2': 3/2 };
                currentOpts = {
                    folder: folder || 'general',
                    aspect: ratios[aspectStr] || NaN,
                    onResult: (url) => {
                        DotNet.invokeMethodAsync('GioNextB2C.Web', 'ImagePickerResult', id, url);
                    }
                };
                elModal.style.display = 'flex';
                // load file directly (loadFile is module-scoped — aşağıdaki ortak loadFile fonksiyonunu çağırırız)
                setTimeout(() => {
                    const reader = new FileReader();
                    reader.onload = (e) => {
                        const area = document.getElementById('ngImgArea');
                        area.innerHTML = '';
                        const img = document.createElement('img');
                        img.src = e.target.result;
                        img.style.cssText = 'max-width:100%;display:block;';
                        area.appendChild(img);
                        if (cropperInstance) cropperInstance.destroy();
                        cropperInstance = new Cropper(img, {
                            aspectRatio: currentOpts.aspect,
                            viewMode: 1,
                            background: false,
                            autoCropArea: 1
                        });
                    };
                    reader.readAsDataURL(blob);
                }, 50);
            } catch (err) {
                alert('Pano erişimi reddedildi.\n' + (err.message || ''));
            }
        }
    };
})();
