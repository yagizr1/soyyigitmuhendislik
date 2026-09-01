// Açık/koyu görünüm anahtarı.
// İlk belirleme layout'un <head>'indeki senkron script'te yapılır (FOUC yok);
// burada yalnızca kullanıcı etkileşimi ve OS değişikliği dinlenir.
(function () {
    'use strict';
    var KEY = 'gio-color-scheme';

    function apply(dark) {
        var root = document.documentElement;
        root.setAttribute('data-color-scheme', dark ? 'dark' : 'light');
        root.style.colorScheme = dark ? 'dark' : 'light';
    }

    function isDark() {
        return document.documentElement.getAttribute('data-color-scheme') === 'dark';
    }

    window.gioToggleColorScheme = function () {
        var dark = !isDark();
        apply(dark);
        try { localStorage.setItem(KEY, dark ? 'dark' : 'light'); } catch (e) { }
        window.__gioColorMode = dark ? 'dark' : 'light';
    };

    // Kullanıcı henüz seçim yapmadıysa işletim sistemi tercihini izlemeye devam et.
    try {
        var mq = window.matchMedia('(prefers-color-scheme: dark)');
        var onChange = function (e) {
            if (window.__gioColorMode && window.__gioColorMode !== 'auto') return;
            apply(e.matches);
        };
        if (mq.addEventListener) mq.addEventListener('change', onChange);
        else if (mq.addListener) mq.addListener(onChange);
    } catch (e) { }
})();
