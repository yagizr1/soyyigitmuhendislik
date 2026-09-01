using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_19_CreatePageTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_19_CreatePageTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
               "if not exists (select * from sysobjects where name='Page' and xtype='U')" +
               "BEGIN" +
               " " +
               "CREATE TABLE[dbo].[Page](" +
                 "[PageID][int] NULL," +
                 "[PageName] [nchar](50) NULL," +
                 "[PageContent] [varchar](max)NULL" +
             ") ON[PRIMARY] TEXTIMAGE_ON[PRIMARY]" +
               " " +
               "END";
        }
    }
}
