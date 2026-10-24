using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Migration._2022_07
{
    public class _2022_07_16_ProductImagesConvertion : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_07_16_ProductImagesConvertion";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            string query = string.Empty;

            var products = natraDbContext.Products.Where(x => x.resim != null && x.resim.Length > 1 && x.resim.Contains(x.stokKodu)).ToList();
            foreach (var product in products)
            {
                query = query + " INSERT INTO ProductImages(StockCode,ImageUrl,IsActive,SeqNumber,CreateDate) " +
                    "VALUES('" + product.stokKodu + "','" + product.resim + "',1,1,GETDATE()) \n";
            }

            return query;
        }
    }
}
