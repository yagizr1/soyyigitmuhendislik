window.GioWeb = {
    cropper: null,
    initCropper: function (elementId, imageSrc) {
        const image = document.getElementById(elementId);
        if (!image) return;
        image.src = imageSrc;
        if (this.cropper) {
            this.cropper.destroy();
        }
        this.cropper = new Cropper(image, {
            aspectRatio: NaN, // Free crop or set 1 for square
            viewMode: 1,
            autoCropArea: 1
        });
    },
    getCroppedBase64: function () {
        if (!this.cropper) return null;
        return this.cropper.getCroppedCanvas({
            maxWidth: 1920,
            maxHeight: 1080,
            imageSmoothingQuality: 'high'
        }).toDataURL('image/jpeg', 0.85);
    },
    scrollAlt: function (element, distance) {
        if (element) element.scrollBy({ left: distance, behavior: 'smooth' });
    },
    scrollToId: function (id) {
        var el = document.getElementById(id);
        if (el) el.scrollIntoView({ behavior: 'smooth', block: 'start' });
    },
    /* Bir elemanı doğrudan <body>'ye taşır — dönüştürülmüş (transform) üst öğeler
       position:fixed'i bozduğunda modal'ın viewport'a sabitlenmesini sağlar. */
    portalToBody: function (id) {
        var el = document.getElementById(id);
        if (el && el.parentElement !== document.body) {
            document.body.appendChild(el);
        }
    },
    /* ---- Ortak Resim Editörü (Boyutlandır / Kırp / Döndür-Çevir-Parlaklık + Panodan Yapıştır) ---- */
    imgEditor: {
        cropper: null,
        scaleX: 1,
        scaleY: 1,
        _pasteHandler: null,
        init: function (imgId, src) {
            var image = document.getElementById(imgId);
            if (!image) return;
            image.src = src;
            this.destroy();
            this.scaleX = 1;
            this.scaleY = 1;
            // Kaynak görselin formatını sakla — getResult şeffaflığı korumak için PNG dönecek.
            this._sourceFormat = (src && src.indexOf('data:image/png') === 0) ? 'image/png' : null;
            this.cropper = new Cropper(image, {
                viewMode: 1,
                autoCropArea: 1,
                aspectRatio: NaN,
                // PNG'de background:true checkerboard'u canvas'a basıp şeffaflığı bozar; PNG için kapat.
                background: this._sourceFormat !== 'image/png',
                checkCrossOrigin: false
            });
        },
        setAspect: function (ratio) {
            if (this.cropper) this.cropper.setAspectRatio(ratio > 0 ? ratio : NaN);
        },
        rotate: function (deg) {
            if (this.cropper) this.cropper.rotate(deg);
        },
        flipH: function () {
            if (!this.cropper) return;
            this.scaleX = -this.scaleX;
            this.cropper.scaleX(this.scaleX);
        },
        flipV: function () {
            if (!this.cropper) return;
            this.scaleY = -this.scaleY;
            this.cropper.scaleY(this.scaleY);
        },
        reset: function () {
            if (!this.cropper) return;
            this.cropper.reset();
            this.scaleX = 1;
            this.scaleY = 1;
            this.cropper.scaleX(1);
            this.cropper.scaleY(1);
        },
        /* Canlı önizleme — CSS filtresini cropper görüntülerine uygular. */
        setFilter: function (b, c, s) {
            var f = 'brightness(' + b + '%) contrast(' + c + '%) saturate(' + s + '%)';
            document.querySelectorAll('.cropper-container img').forEach(function (im) {
                im.style.filter = f;
            });
        },
        /* Kırpılmış görseli, filtre + boyut sınırı uygulanmış halde base64 döner.
           Kaynak PNG ise şeffaflığı korumak için PNG döner; aksi halde JPG (daha küçük dosya). */
        getResult: function (maxW, maxH, b, c, s, quality) {
            if (!this.cropper) return null;
            var isPng = this._sourceFormat === 'image/png';
            // PNG için Cropper'a şeffaf canvas iste; aksi halde varsayılan (siyah doldurmaz, beyaz default).
            var cropOpts = { imageSmoothingQuality: 'high' };
            if (isPng) { cropOpts.fillColor = 'rgba(0,0,0,0)'; }
            var canvas = this.cropper.getCroppedCanvas(cropOpts);
            if (!canvas) return null;
            var w = canvas.width, h = canvas.height;
            if (maxW > 0 && w > maxW) { h = h * maxW / w; w = maxW; }
            if (maxH > 0 && h > maxH) { w = w * maxH / h; h = maxH; }
            var out = document.createElement('canvas');
            out.width = Math.max(1, Math.round(w));
            out.height = Math.max(1, Math.round(h));
            var ctx = out.getContext('2d');
            ctx.filter = 'brightness(' + b + '%) contrast(' + c + '%) saturate(' + s + '%)';
            ctx.drawImage(canvas, 0, 0, out.width, out.height);
            return isPng ? out.toDataURL('image/png') : out.toDataURL('image/jpeg', quality || 0.9);
        },
        destroy: function () {
            if (this.cropper) {
                this.cropper.destroy();
                this.cropper = null;
            }
        },
        /* Panodan resim yapıştırma — yapıştırılan görseli .NET'e dataURL olarak iletir. */
        bindPaste: function (dotnetRef) {
            this.unbindPaste();
            this._pasteHandler = function (e) {
                var data = e.clipboardData || window.clipboardData;
                if (!data) return;
                var items = data.items || [];
                for (var i = 0; i < items.length; i++) {
                    if (items[i].type && items[i].type.indexOf('image') === 0) {
                        var blob = items[i].getAsFile();
                        if (!blob) continue;
                        var reader = new FileReader();
                        reader.onload = function (ev) {
                            dotnetRef.invokeMethodAsync('OnClipboardImage', ev.target.result);
                        };
                        reader.readAsDataURL(blob);
                        e.preventDefault();
                        return;
                    }
                }
            };
            document.addEventListener('paste', this._pasteHandler);
        },
        unbindPaste: function () {
            if (this._pasteHandler) {
                document.removeEventListener('paste', this._pasteHandler);
                this._pasteHandler = null;
            }
        },
        /* "Panodan Yapıştır" butonu — panodaki görseli okur, dataURL döner (yoksa null). */
        pasteFromClipboard: async function () {
            try {
                if (!navigator.clipboard || !navigator.clipboard.read) return null;
                var items = await navigator.clipboard.read();
                for (var i = 0; i < items.length; i++) {
                    var types = items[i].types || [];
                    for (var t = 0; t < types.length; t++) {
                        if (types[t].indexOf('image') === 0) {
                            var blob = await items[i].getType(types[t]);
                            return await new Promise(function (resolve) {
                                var reader = new FileReader();
                                reader.onload = function (e) { resolve(e.target.result); };
                                reader.onerror = function () { resolve(null); };
                                reader.readAsDataURL(blob);
                            });
                        }
                    }
                }
                return null;
            } catch (e) {
                return null;
            }
        }
    },
    getWindowWidth: function() {
        return window.innerWidth || document.documentElement.clientWidth || document.body.clientWidth;
    },
    setFavicon: function(url) {
        if (!url) return;
        var link = document.querySelector("link[rel*='icon']");
        if (!link) {
            link = document.createElement('link');
            link.rel = 'icon';
            document.head.appendChild(link);
        }
        link.href = url;
    },
    setTitle: function(title) {
        if (title) document.title = title;
    },
    themeMusic: {
        /** Audio elementinin pause/play durumunu toggle'lar ve tercihi localStorage'a yazar. Geriye isPlaying döner. */
        toggle: function(audioEl) {
            if (!audioEl) return false;
            if (audioEl.paused) {
                var p = audioEl.play();
                if (p && typeof p.catch === 'function') p.catch(function(){});
                try { localStorage.setItem('gioweb_theme_music', '1'); } catch (e) {}
                return true;
            }
            audioEl.pause();
            try { localStorage.setItem('gioweb_theme_music', '0'); } catch (e) {}
            return false;
        },
        /** Kullanıcı daha önce müziği aktif ettiyse, sayfa yüklendikten sonra sessizce başlatmayı dener. */
        tryResume: function(audioEl) {
            if (!audioEl) return false;
            try {
                if (localStorage.getItem('gioweb_theme_music') !== '1') return false;
            } catch (e) { return false; }
            var p = audioEl.play();
            if (p && typeof p.catch === 'function') p.catch(function(){});
            return !audioEl.paused;
        },
        /** İlk yüklemede durum sorgusu. */
        shouldAutoPlay: function() {
            try { return localStorage.getItem('gioweb_theme_music') === '1'; }
            catch (e) { return false; }
        }
    },

    /* ---- Ziyaretçi Analitiği ---- */
    analytics: {
        _sid: null,
        _lastUrl: null,
        _tick: null,
        _acc: 0,
        _hbSec: 15,

        sessionId: function () {
            if (this._sid) return this._sid;
            try {
                this._sid = localStorage.getItem('proffice_sid');
                if (!this._sid) {
                    this._sid = 's_' + Math.random().toString(36).slice(2) + Date.now().toString(36);
                    localStorage.setItem('proffice_sid', this._sid);
                }
            } catch (e) {
                this._sid = 's_' + Date.now();
            }
            return this._sid;
        },

        _post: function (path, body) {
            try {
                var payload = JSON.stringify(body);
                if (navigator.sendBeacon) {
                    var blob = new Blob([payload], { type: 'application/json' });
                    if (navigator.sendBeacon(path, blob)) return;
                }
                fetch(path, {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: payload,
                    keepalive: true,
                    credentials: 'same-origin'
                }).catch(function () {});
            } catch (e) {}
        },

        trackPage: function (url, extra) {
            var u = url || (location.pathname + location.search);
            if (this._lastUrl && this._lastUrl !== u) this._flushHeartbeat();
            this._lastUrl = u;
            this._acc = 0;
            var body = {
                url: u,
                referrer: document.referrer || '',
                sessionId: this.sessionId()
            };
            if (extra) {
                if (extra.productId) body.productId = extra.productId;
                if (extra.categoryId) body.categoryId = extra.categoryId;
            }
            this._post('/api/analytics/pageview', body);
            this._ensureHeartbeat();
        },

        trackEvent: function (eventType, opts) {
            opts = opts || {};
            this._post('/api/analytics/event', {
                eventType: eventType,
                url: opts.url || (location.pathname + location.search),
                sessionId: this.sessionId(),
                label: opts.label || null,
                productId: opts.productId || null,
                categoryId: opts.categoryId || null
            });
        },

        _ensureHeartbeat: function () {
            var self = this;
            if (this._tick) return;
            this._tick = setInterval(function () {
                if (document.hidden) return;
                self._acc += self._hbSec;
                if (self._acc >= self._hbSec) {
                    self._post('/api/analytics/heartbeat', {
                        url: self._lastUrl || (location.pathname + location.search),
                        sessionId: self.sessionId(),
                        seconds: self._hbSec
                    });
                    self._acc = 0;
                }
            }, this._hbSec * 1000);
            window.addEventListener('pagehide', function () { self._flushHeartbeat(); });
            document.addEventListener('visibilitychange', function () {
                if (document.hidden) self._flushHeartbeat();
            });
        },

        _flushHeartbeat: function () {
            if (this._acc > 0) {
                this._post('/api/analytics/heartbeat', {
                    url: this._lastUrl || (location.pathname + location.search),
                    sessionId: this.sessionId(),
                    seconds: this._acc
                });
                this._acc = 0;
            }
        }
    },

    share: async function (title, text, url) {
        try {
            if (navigator.share) {
                await navigator.share({ title: title || document.title, text: text || '', url: url || location.href });
                return true;
            }
            if (navigator.clipboard && url) {
                await navigator.clipboard.writeText(url);
                return 'copied';
            }
        } catch (e) { /* kullanıcı iptal */ }
        return false;
    }
};
