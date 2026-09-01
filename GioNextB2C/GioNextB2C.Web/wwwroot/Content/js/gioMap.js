// GioNextB2C harita yardımcısı — Türkiye SVG choropleth
// Kullanım: gioMap.colorize(svgRootElement, [{plateCode:"34", value:10500}, ...], maxValue);
(function () {
    function lerpColor(t) {
        // t: 0..1 → düşük (mavi açık) → yüksek (yeşil koyu)
        const stops = [
            { t: 0, c: [224, 242, 254] }, // #e0f2fe
            { t: 0.5, c: [56, 249, 215] }, // #38f9d7
            { t: 1, c: [22, 163, 74] }    // #16a34a
        ];
        for (let i = 0; i < stops.length - 1; i++) {
            if (t >= stops[i].t && t <= stops[i + 1].t) {
                const p = (t - stops[i].t) / (stops[i + 1].t - stops[i].t);
                const r = Math.round(stops[i].c[0] + p * (stops[i + 1].c[0] - stops[i].c[0]));
                const g = Math.round(stops[i].c[1] + p * (stops[i + 1].c[1] - stops[i].c[1]));
                const b = Math.round(stops[i].c[2] + p * (stops[i + 1].c[2] - stops[i].c[2]));
                return `rgb(${r},${g},${b})`;
            }
        }
        return '#e0f2fe';
    }

    window.gioMap = {
        colorize: function (svgEl, cityValues, maxValue) {
            if (!svgEl) return;
            const map = {};
            (cityValues || []).forEach(c => { map[(c.plateCode || '').replace(/^0+/, '')] = c.value || 0; });
            const max = maxValue || Math.max(1, ...Object.values(map));
            const paths = svgEl.querySelectorAll('path[data-iladi], path[data-plaka], path[data-il-no]');
            paths.forEach(p => {
                const plate = (p.dataset.plaka || p.dataset.ilNo || '').replace(/^0+/, '');
                const v = map[plate] || 0;
                const t = max > 0 ? Math.min(1, v / max) : 0;
                p.style.fill = v > 0 ? lerpColor(t) : '#f1f5f9';
            });
        },
        attachClickHandler: function (svgEl, callback) {
            if (!svgEl) return;
            const paths = svgEl.querySelectorAll('path[data-iladi], path[data-plaka]');
            paths.forEach(p => {
                p.style.cursor = 'pointer';
                p.addEventListener('click', () => callback?.(p.dataset.plaka || p.dataset.ilNo, p.dataset.iladi));
            });
        }
    };
})();
