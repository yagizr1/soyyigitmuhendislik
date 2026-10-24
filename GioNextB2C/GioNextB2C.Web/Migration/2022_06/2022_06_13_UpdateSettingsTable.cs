using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Migration._2022_06
{
    public class _2022_06_13_UpdateSettingsTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_06_13_UpdateSettingsTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return GetUpdateColumnRowQuery() + " " + GetModifyColumnQuery();
        }

        private static string GetUpdateColumnRowQuery()
        {
            return
                "UPDATE dbo.Settings " +
                "SET KartIleOdeme = 0, HavaleIleOdeme = 0, KapidaOdeme = 1";
        }

        private static string GetModifyColumnQuery()
        {
            return
                "ALTER TABLE dbo.Settings " +
                "ALTER COLUMN KartIleOdeme BIT NOT NULL" +
                " " +
                "ALTER TABLE dbo.Settings " +
                "ALTER COLUMN HavaleIleOdeme BIT NOT NULL" +
                " " +
                "ALTER TABLE dbo.Settings " +
                "ALTER COLUMN KapidaOdeme BIT NOT NULL";
        }
    }
}
