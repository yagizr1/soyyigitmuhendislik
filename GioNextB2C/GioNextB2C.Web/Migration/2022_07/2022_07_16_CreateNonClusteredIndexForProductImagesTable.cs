using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Migration._2022_07
{
    public class _2022_07_16_CreateNonClusteredIndexForProductImagesTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_07_16_CreateNonClusteredIndexForProductImagesTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return "CREATE NONCLUSTERED INDEX NonClustered_StockCode ON ProductImages(StockCode ASC)";
        }
    }
}
