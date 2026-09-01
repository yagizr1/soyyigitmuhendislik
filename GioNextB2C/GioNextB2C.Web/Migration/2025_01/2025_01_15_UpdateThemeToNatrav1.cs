using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Migration._2025_01
{
    public class _2025_01_15_UpdateThemeToNatrav1 : MigrationBase
    {
        public override string GetName()
        {
            return "_2025_01_15_UpdateThemeToNatrav1";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
                "UPDATE dbo.Settings " +
                "SET Theme = 'natrav1' " +
                "WHERE Theme IS NULL OR Theme = '' OR Theme IN ('marketv1', 'marketv2', 'otov1')";
        }
    }
}

