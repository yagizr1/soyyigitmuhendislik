using System.Collections.Generic;
using System.Threading.Tasks;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Sevices
{
    public interface IPuanService
    {
        decimal GetBakiye(int userId);
        List<PuanHareket> GetHareketler(int userId, int limit = 100);
        (decimal kazanilan, decimal harcanan) GetOzet(int userId);

        Task<decimal> SiparistenPuanKazandir(int orderHId);

        Task<(bool ok, string msg)> HareketEkle(
            int userId, string tip, decimal puan,
            string aciklama, string kaynakEvrak, string adminUser);

        Task<(bool ok, string msg)> SepetPuanKullan(
            int userId, decimal puanMiktar, decimal sepetTutar, string orderEvrak);

        Task<(bool ok, string msg)> SepetPuanIade(int userId, string orderEvrak);

        List<PuanKatalog> GetKatalog(bool yalnizAktif = true);
        Task<(bool ok, string msg)> KatalogTalepOlustur(int userId, int katalogId);
        List<PuanKatalogTalep> GetTalepler(string durum = null);
        Task<(bool ok, string msg)> TalepDurumGuncelle(int talepId, string yeniDurum, string adminUser);
    }
}
