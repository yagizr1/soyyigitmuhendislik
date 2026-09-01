using System;
using System.Collections.Generic;
using System.Text;

namespace NatraERP.Db.Entities.Concrete
{
    /// <summary>
    /// Natra Cari tablosu sınıfı
    /// </summary>
    public class CustomerEntity
    {
        /// <summary>
        /// HesapKodu
        /// </summary>
        public string AccountCode { get; set; }

        /// <summary>
        /// HesapAciklamasi
        /// </summary>
        public string AccountDescription { get; set; }

        /// <summary>
        /// EPosta
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Telefon1
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// AcilisTarihi
        /// </summary>
        public DateTime CreateDate { get; set; }

        /// <summary>
        /// EFaturaPostaAdresi
        /// </summary>
        public string EInvoiceMailingAddress { get; set; }

        /// <summary>
        /// Ad
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Soyad
        /// </summary>
        public string Surname { get; set; }

        /// <summary>
        /// Tipi
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Durumu
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Il
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// Ilce
        /// </summary>
        public string District { get; set; }

        /// <summary>
        /// Adres
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// TCKN no
        /// </summary>
        public string IdentificationNumber { get; set; }

        /// <summary>
        /// RecDate
        /// </summary>
        public DateTime RecDate { get; set; }

    }
}
