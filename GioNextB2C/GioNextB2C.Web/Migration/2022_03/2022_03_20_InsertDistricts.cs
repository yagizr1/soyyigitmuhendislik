using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_20_InsertDistricts : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_20_InsertDistricts";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "Migration", "2022_03", "District.json");

            string query = "Delete from dbo.District \n";
            query += System.IO.File.ReadAllText(path);
            return query;
        }
    }
}
