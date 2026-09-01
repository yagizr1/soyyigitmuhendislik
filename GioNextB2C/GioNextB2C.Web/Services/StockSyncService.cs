using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Services
{
    /// <summary>
    /// Faz 5.D — Sipariş tamamlanmasından sonra stok hareketi (idempotent) oluşturur.
    /// Mevcut sipariş akışına dokunmadan ayrı çalışan bir senkronize servis;
    /// admin "Stok eşitle" butonuyla veya zamanlanmış görevle çalıştırılabilir.
    /// </summary>
    public interface IStockSyncService
    {
        Task<StockSyncResult> SyncRecentOrdersAsync(int hoursBack = 72);
        Task<StockSyncResult> AdjustStockAsync(int productId, decimal newQuantity, string note);
    }

    public class StockSyncResult
    {
        public int OrdersProcessed { get; set; }
        public int MovementsCreated { get; set; }
        public int LowStockProducts { get; set; }
        public List<string> Errors { get; set; } = new();
    }

    public class StockSyncService : IStockSyncService
    {
        private readonly NatraDbContext _db;
        private readonly INotificationDispatcher _notify;
        public StockSyncService(NatraDbContext db, INotificationDispatcher notify) { _db = db; _notify = notify; }

        public async Task<StockSyncResult> SyncRecentOrdersAsync(int hoursBack = 72)
        {
            var result = new StockSyncResult();
            var since = DateTime.Now.AddHours(-hoursBack);

            // Son X saatteki siparişler — her satır için stok hareketi VARSA atla, yoksa oluştur (idempotent).
            var recentOrders = _db.Order.Where(o => o.AddedDate >= since).ToList();
            result.OrdersProcessed = recentOrders.Count;

            var existingMovements = _db.StockMovement
                .Where(m => m.MovementType == 1 && m.OrderId != null)
                .Select(m => m.OrderId.Value)
                .ToHashSet();

            foreach (var o in recentOrders)
            {
                if (existingMovements.Contains(o.OrderId)) continue; // zaten işlendi

                _db.StockMovement.Add(new StockMovement
                {
                    ProductId = o.ProductID,
                    Quantity = -o.Quantiy,
                    MovementType = 1, // Sale
                    OrderId = o.OrderId,
                    Note = $"Sipariş #{o.OrderNumber} satışı",
                    CreatedDate = o.AddedDate
                });
                result.MovementsCreated++;

                // Products.StokBakiye düşür
                var product = _db.Products.FirstOrDefault(p => p.ID == o.ProductID);
                if (product != null)
                {
                    product.StokBakiye = Math.Max(0, product.StokBakiye - o.Quantiy);
                    if (product.StokBakiye < 5)
                        result.LowStockProducts++;
                }
            }

            try { await _db.SaveChangesAsync(); }
            catch (Exception ex) { result.Errors.Add(ex.Message); }

            // Düşük stok varsa admin bildirimi
            if (result.LowStockProducts > 0)
            {
                try { await _notify.NotifyAsync("LowStock", "Düşük stok uyarısı", $"{result.LowStockProducts} ürün stok seviyesi 5'in altına düştü.", "/manager/urunler?page=1", "warn"); } catch { }
            }
            if (result.MovementsCreated > 0)
            {
                try { await _notify.NotifyAsync("NewOrder", "Stok hareketi", $"{result.MovementsCreated} sipariş için stok düşürüldü.", "/manager/dynamic", "info"); } catch { }
            }

            return result;
        }

        public async Task<StockSyncResult> AdjustStockAsync(int productId, decimal newQuantity, string note)
        {
            var result = new StockSyncResult();
            var p = _db.Products.FirstOrDefault(x => x.ID == productId);
            if (p == null) { result.Errors.Add("Ürün bulunamadı."); return result; }
            var diff = newQuantity - p.StokBakiye;
            _db.StockMovement.Add(new StockMovement
            {
                ProductId = productId,
                Quantity = diff,
                MovementType = 2, // Adjustment
                Note = note ?? "Manuel düzeltme",
                CreatedDate = DateTime.Now
            });
            p.StokBakiye = newQuantity;
            await _db.SaveChangesAsync();
            result.MovementsCreated = 1;
            return result;
        }
    }
}
