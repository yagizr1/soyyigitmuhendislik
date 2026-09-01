using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_13_CreateNonCluestedInfexForProductTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_13_CreateNonCluestedInfexForProductTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return "CREATE NONCLUSTERED INDEX NonClustered_StokAciklamasiEn ON Products(StokAciklamasiEn ASC)";
        }
    }
}
