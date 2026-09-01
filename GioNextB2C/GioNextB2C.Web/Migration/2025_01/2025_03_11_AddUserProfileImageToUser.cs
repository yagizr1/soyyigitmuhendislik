using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Migration._2025_01
{
    public class _2025_03_11_AddUserProfileImageToUser : MigrationBase
    {
        public override string GetName()
        {
            return "_2025_03_11_AddUserProfileImageToUser";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
                "IF COL_LENGTH('dbo.[User]', 'UserProfileImage') IS NULL " +
                "ALTER TABLE dbo.[User] ADD UserProfileImage NVARCHAR(500) NULL";
        }
    }
}
