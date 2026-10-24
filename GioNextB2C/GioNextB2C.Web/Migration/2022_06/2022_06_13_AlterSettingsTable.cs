using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Migration._2022_06
{
    public class _2022_06_13_AlterSettingsTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_06_13_AlterSettingsTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
               "ALTER TABLE dbo.Settings " +
               "ADD KartIleOdeme BIT NULL" +
               " " +
               "ALTER TABLE dbo.Settings " +
               "ADD HavaleIleOdeme BIT NULL" +
               " " +
               "ALTER TABLE dbo.Settings " +
               "ADD KapidaOdeme BIT NULL"; 
        }       
    }
}
