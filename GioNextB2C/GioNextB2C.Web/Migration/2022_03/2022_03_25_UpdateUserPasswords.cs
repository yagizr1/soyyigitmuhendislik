using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_25_UpdateUserPasswords : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_25_UpdateUserPasswords";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            var users = natraDbContext.User.ToList();
            string query = string.Empty;
            foreach (var user in users)
            {
                query += "\n" +
                    "UPDATE dbo.[User] set UserPassword = '" + Helper.HashHelper.GetSHA1Hash(user.UserPassword) + "' " +
                    "WHERE ID = " + user.ID.ToString();
            }

            return query;
        }
    }
}
