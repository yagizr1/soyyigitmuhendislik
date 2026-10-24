using GioNextB2C.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class User : IEntity
    {
        public int ID { get; set; }
        public string UserName { get; set; }
        public string TC { get; set; }
        public string UserPhone { get; set; }
        public string UserEmail { get; set; }
        public int? UserILId { get; set; }
        public int? UserIlceId { get; set; }
        public string UserAddress { get; set; }
        public int? UserPostCode { get; set; }
        public string UserAddressAciklama { get; set; }
        public string UserName2 { get; set; }
        public string TC2 { get; set; }
        public string UserPhone2 { get; set; }
        public string UserEmail2 { get; set; }
        public int? UserILId2 { get; set; }
        public int? UserIlceId2 { get; set; }
        public string UserAddress2 { get; set; }
        public int? UserPostCode2 { get; set; }
        public string UserAddressAciklama2 { get; set; }
        // Fatura adresi — Bireysel/Kurumsal toggle ve şirket bilgileri
        public string BillingType { get; set; }     // "Bireysel" (default) | "Kurumsal"
        public string FirmaAdi { get; set; }
        public string VergiDairesi { get; set; }
        public string VergiNo { get; set; }
        public string UserPassword { get; set; }
        public string UserType { get; set; }
        public string AddedDate { get; set; }
        public string UpdateDate { get; set; }
        public int? UserRole { get; set; }
        public string TeslimatSaati { get; set; }
        public string TeslimatTarihi { get; set; }
        /// <summary>
        /// Kullanıcı profil resmi (örn: /Content/images/users/xxx.jpg)
        /// </summary>
        public string UserProfileImage { get; set; }

        /// <summary>
        /// SHA256 + salt veya bcrypt ile yeni nesil hash. Login akışı önce V2'yi dener,
        /// yoksa V1 (UserPassword/SHA1) ile doğrular ve V2'yi yazıp V1'i temizler.
        /// </summary>
        public string UserPasswordV2 { get; set; }

        /// <summary>
        /// V2 hash için kullanılan salt (her kullanıcıya rastgele 16 byte base64).
        /// </summary>
        public string PasswordSalt { get; set; }

        /// <summary>
        /// Yeni rol/permission sistemi FK (Role.RoleId). Mevcut UserRole int alanı
        /// (1=Admin, 0=Customer geriye uyumlu) korunur; bu yeni FK önceliklidir.
        /// </summary>
        public int? RoleId { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime? LastLoginAt { get; set; }

        // Puan (sadakat) sistemi — bakiye denormalized cache, hareket toplamından sync'lenir
        public decimal PuanBakiyesi { get; set; }
        public DateTime? LastPuanUpdate { get; set; }
    }
}
