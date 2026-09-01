using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_06
{
    /// <summary>
    /// Telegram bot bildirim sistemi + Müşteri sipariş durumu e-posta bildirimleri.
    /// </summary>
    public class _2026_06_17_AddNotificationSystem : MigrationBase
    {
        public override string GetName() => "_2026_06_17_AddNotificationSystem";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
ALTER TABLE `Settings`
  ADD COLUMN IF NOT EXISTS `TelegramBotToken` VARCHAR(255) NULL,
  ADD COLUMN IF NOT EXISTS `TelegramChatId` VARCHAR(64) NULL,
  ADD COLUMN IF NOT EXISTS `TelegramNotifyNewOrder` TINYINT(1) NOT NULL DEFAULT 0,
  ADD COLUMN IF NOT EXISTS `TelegramNotifyNewCustomer` TINYINT(1) NOT NULL DEFAULT 0,
  ADD COLUMN IF NOT EXISTS `TelegramNotifyPayment` TINYINT(1) NOT NULL DEFAULT 0,
  ADD COLUMN IF NOT EXISTS `TelegramNotifyOrderShipped` TINYINT(1) NOT NULL DEFAULT 0,
  ADD COLUMN IF NOT EXISTS `TelegramNotifyOrderDelivered` TINYINT(1) NOT NULL DEFAULT 0,
  ADD COLUMN IF NOT EXISTS `EmailNotifyOrderReceived` TINYINT(1) NOT NULL DEFAULT 1,
  ADD COLUMN IF NOT EXISTS `EmailNotifyOrderPrepared` TINYINT(1) NOT NULL DEFAULT 1,
  ADD COLUMN IF NOT EXISTS `EmailNotifyOrderShipped` TINYINT(1) NOT NULL DEFAULT 1,
  ADD COLUMN IF NOT EXISTS `EmailNotifyOrderDelivered` TINYINT(1) NOT NULL DEFAULT 1,
  ADD COLUMN IF NOT EXISTS `EmailTemplateOrderReceived` TEXT NULL,
  ADD COLUMN IF NOT EXISTS `EmailTemplateOrderPrepared` TEXT NULL,
  ADD COLUMN IF NOT EXISTS `EmailTemplateOrderShipped` TEXT NULL,
  ADD COLUMN IF NOT EXISTS `EmailTemplateOrderDelivered` TEXT NULL;
";
    }
}
