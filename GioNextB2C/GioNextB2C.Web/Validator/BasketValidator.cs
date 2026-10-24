using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Validator
{
    public static class BasketValidator
    {
        /// <summary>
        ///  Aynı Ürüne ait sepete max eklenebilecek sayı kontrolü yapar
        /// </summary>
        /// <param name="currentItemCount"></param>
        /// <param name="newItemCount"></param>
        /// <param name="maxItemCount"></param>
        /// <returns></returns>
        public static bool ValidateMaxProductCount(decimal currentItemCount, decimal newItemCount, int maxItemCount)
        {
            if (maxItemCount > 0)
            {
                if (currentItemCount + newItemCount > maxItemCount)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Ürünün satılabilir bir fiyatı var mı.
        ///
        /// B2C satış fiyatı 0 olan ürün vitrinde "Fiyat Alınız" olarak gösterilir; bu kontrol
        /// olmadan aynı ürün <c>/basketadd</c> doğrudan çağrılarak 0 TL'ye sepete —
        /// oradan da siparişe — girebiliyordu. Görünüm ve doğrulama aynı kuralı kullansın diye
        /// eşiği tek yerde tutuyoruz (bkz. <c>PriceDisplay.IsPriceOnRequest</c>).
        /// </summary>
        public static bool ValidateSellablePrice(decimal price)
        {
            return price > 0;
        }

        /// <summary>
        /// Sipariş teslim tarihi geçmişe ait mi kontrolü yapar
        /// </summary>
        /// <param name="deliveryTime"></param>
        /// <param name="deliveryHour"></param>
        /// <returns></returns>
        public static bool ValidateDeliveryTime(string deliveryDay, string deliveryHour)
        {
            if(deliveryDay==null || deliveryHour == null)
            {
                return true;
            }

            DateTime deliveryTime = DateTime.Now.AddDays(-1);

            if (deliveryHour == "Farketmez")
            {
                deliveryTime = new DateTime(Convert.ToInt32(deliveryDay.Substring(0, 4)),
                                            Convert.ToInt32(deliveryDay.Substring(5, 2)),
                                            Convert.ToInt32(deliveryDay.Substring(8, 2)),
                                            23,
                                            59,
                                            0);
            }
            else
            {
                deliveryTime = new DateTime(Convert.ToInt32(deliveryDay.Substring(0, 4)),
                                            Convert.ToInt32(deliveryDay.Substring(5, 2)),
                                            Convert.ToInt32(deliveryDay.Substring(8, 2)),
                                            Convert.ToInt32(deliveryHour.Substring(8, 2)),
                                            0,
                                            0);
            }

            return deliveryTime > DateTime.Now;
        }

    }
}
