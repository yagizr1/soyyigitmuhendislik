using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Migration._2025_01
{
    public class _2025_03_11_AddMarkaLogoToBranding : MigrationBase
    {
        public override string GetName()
        {
            return "_2025_03_11_AddMarkaLogoToBranding";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
                "IF COL_LENGTH('dbo.Branding', 'MarkaLogo') IS NULL " +
                "ALTER TABLE dbo.Branding ADD MarkaLogo NVARCHAR(500) NULL";
        }
    }
}
