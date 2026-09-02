using System;

namespace GioNextB2C.Web.Helpers
{
    /// <summary>
    /// Ücretsiz kargo eşiğine ne kadar kaldığının tek hesap yeri.
    ///
    /// Aynı hesap sepet çekmecesinde ve sepet sayfasında görünüyor; ayrı ayrı yazılırsa
    /// birinde yuvarlama, diğerinde eşik karşılaştırması kayar ve müşteri iki yerde iki farklı
    /// rakam görür. Bu yüzden ikisi de buradan besleniyor.
    /// </summary>
    public readonly struct ShippingProgress
    {
        /// <summary>Ayarlardaki eşik. 0 ise özellik kapalıdır.</summary>
        public decimal Threshold { get; }

        /// <summary>Sepet tutarı (eşik karşılaştırmasına giren).</summary>
        public decimal Total { get; }

        /// <summary>Eşiğe kalan tutar; eşik aşıldıysa 0.</summary>
        public decimal Remaining { get; }

        /// <summary>Çubuğun dolum yüzdesi (0–100).</summary>
        public int Percent { get; }

        /// <summary>Eşik tanımlı mı — değilse hiçbir şey çizilmemeli.</summary>
        public bool Enabled => Threshold > 0;

        /// <summary>Eşik aşıldı mı.</summary>
        public bool Reached => Enabled && Remaining <= 0;

        private ShippingProgress(decimal threshold, decimal total, decimal remaining, int percent)
        {
            Threshold = threshold;
            Total = total;
            Remaining = remaining;
            Percent = percent;
        }

        public static ShippingProgress From(decimal threshold, decimal total)
        {
            if (threshold <= 0) return new ShippingProgress(0, total, 0, 0);

            var remaining = Math.Max(0m, threshold - total);

            // Math.Round DEĞİL: toplam eşiğin %99,6'sındayken yuvarlama %100 dolu bir çubuk
            // çiziyor ama mesaj hâlâ "X TL kaldı" diyordu. Aşağı yuvarlamak ikisini tutarlı tutar
            // ve %100 yalnızca gerçekten eşiğe ulaşıldığında görünür.
            var percent = remaining <= 0
                ? 100
                : (int)Math.Floor(total / threshold * 100m);

            if (percent < 0) percent = 0;
            if (percent > 99 && remaining > 0) percent = 99;

            return new ShippingProgress(threshold, total, remaining, percent);
        }
    }
}
