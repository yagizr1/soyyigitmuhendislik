using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_25_DropN11CategoriesTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_25_DropN11CategoriesTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
                "IF OBJECT_ID('dbo.N11Categories', 'U') IS NOT NULL " +
                "DROP TABLE dbo.N11Categories;";
        }
    }
}
