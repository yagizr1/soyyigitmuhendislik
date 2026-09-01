using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    /// <summary>
    /// Faz 13 — 7 ödeme sağlayıcısı şablonu (config boş, admin doldurur).
    /// MokaPos + PayTR + 5 büyük banka (3D Secure NestPay/Posnet/GarantiPay).
    /// </summary>
    public class _2026_05_19_SeedPaymentProviders : MigrationBase
    {
        public override string GetName() => "_2026_05_19_SeedPaymentProviders";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
INSERT INTO `PaymentProvider` (`Adi`,`Provider`,`Mode`,`IsActive`,`TestEndpoint`,`LiveEndpoint`,`InstallmentMax`,`ThreeDRequired`,`Notes`)
SELECT 'MokaPos','MokaPos','Stub',0,'https://service.refmoka.com','https://service.moka.com',12,1,'Test merchantId/user/password girilmeli, admin tarafından aktive edilmeli'
FROM dual WHERE NOT EXISTS (SELECT 1 FROM `PaymentProvider` WHERE `Provider`='MokaPos');

INSERT INTO `PaymentProvider` (`Adi`,`Provider`,`Mode`,`IsActive`,`TestEndpoint`,`LiveEndpoint`,`InstallmentMax`,`ThreeDRequired`,`Notes`,`CallbackUrl`)
SELECT 'PayTR iFrame API','PayTR','Stub',0,'https://www.paytr.com/odeme/api/get-token','https://www.paytr.com/odeme/api/get-token',12,1,'Merchant ID + Key + Salt gerekli (https://dev.paytr.com/)','/payment/paytr/callback'
FROM dual WHERE NOT EXISTS (SELECT 1 FROM `PaymentProvider` WHERE `Provider`='PayTR');

INSERT INTO `PaymentProvider` (`Adi`,`Provider`,`Mode`,`IsActive`,`TestEndpoint`,`LiveEndpoint`,`InstallmentMax`,`ThreeDRequired`,`Notes`)
SELECT 'İş Bankası 3D','IsBankasi','Stub',0,'https://entegrasyon.asseco-see.com.tr/fim/api','https://spos.isbank.com.tr/fim/api',12,1,'NestPay (Asseco) — clientId, storeKey, username, password gerekli'
FROM dual WHERE NOT EXISTS (SELECT 1 FROM `PaymentProvider` WHERE `Provider`='IsBankasi');

INSERT INTO `PaymentProvider` (`Adi`,`Provider`,`Mode`,`IsActive`,`TestEndpoint`,`LiveEndpoint`,`InstallmentMax`,`ThreeDRequired`,`Notes`)
SELECT 'Garanti BBVA 3D Pay','Garanti','Stub',0,'https://sanalposprovtest.garantibbva.com.tr/VPServlet','https://sanalposprov.garantibbva.com.tr/VPServlet',9,1,'TerminalId, MerchantId, ProvUser, ProvPass, StoreKey gerekli'
FROM dual WHERE NOT EXISTS (SELECT 1 FROM `PaymentProvider` WHERE `Provider`='Garanti');

INSERT INTO `PaymentProvider` (`Adi`,`Provider`,`Mode`,`IsActive`,`TestEndpoint`,`LiveEndpoint`,`InstallmentMax`,`ThreeDRequired`,`Notes`)
SELECT 'Akbank 3D','Akbank','Stub',0,'https://entegrasyon.asseco-see.com.tr/fim/api','https://www.sanalakpos.com/fim/api',12,1,'NestPay'
FROM dual WHERE NOT EXISTS (SELECT 1 FROM `PaymentProvider` WHERE `Provider`='Akbank');

INSERT INTO `PaymentProvider` (`Adi`,`Provider`,`Mode`,`IsActive`,`TestEndpoint`,`LiveEndpoint`,`InstallmentMax`,`ThreeDRequired`,`Notes`)
SELECT 'Yapı Kredi Posnet','YapiKredi','Stub',0,'https://setmpos.ykb.com/PosnetWebService/XML','https://posnet.ykb.com/PosnetWebService/XML',12,1,'Posnet — terminalId, mid, tid, encKey gerekli'
FROM dual WHERE NOT EXISTS (SELECT 1 FROM `PaymentProvider` WHERE `Provider`='YapiKredi');

INSERT INTO `PaymentProvider` (`Adi`,`Provider`,`Mode`,`IsActive`,`TestEndpoint`,`LiveEndpoint`,`InstallmentMax`,`ThreeDRequired`,`Notes`)
SELECT 'Ziraat Bankası','Ziraat','Stub',0,'https://entegrasyon.asseco-see.com.tr/fim/api','https://sanalpos2.ziraatbank.com.tr/fim/api',12,1,'NestPay'
FROM dual WHERE NOT EXISTS (SELECT 1 FROM `PaymentProvider` WHERE `Provider`='Ziraat');

INSERT INTO `PaymentProvider` (`Adi`,`Provider`,`Mode`,`IsActive`,`TestEndpoint`,`LiveEndpoint`,`InstallmentMax`,`ThreeDRequired`,`Notes`)
SELECT 'iyzico (mevcut)','Iyzico','Stub',0,'https://sandbox-api.iyzipay.com','https://api.iyzipay.com',12,1,'iyzico — Settings.ApiKey ve Settings.SecretKey kullanılır (geri uyumlu)'
FROM dual WHERE NOT EXISTS (SELECT 1 FROM `PaymentProvider` WHERE `Provider`='Iyzico');";
    }
}
