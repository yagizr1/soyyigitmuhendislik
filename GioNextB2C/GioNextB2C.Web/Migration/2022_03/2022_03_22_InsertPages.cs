using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_22_InsertPages : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_22_InsertPages";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
                  "if not exists(select * from dbo.[Page] where PageName = 'Hakkımızda')" +
                  "BEGIN " +
                  "INSERT INTO dbo.[Page] (PageID, PageName, PageContent) VALUES(1,'Hakkımızda','')" +
                  "END" +
                  " " +
                  "if not exists(select * from dbo.[Page] where PageName = 'Misyon ve Vizyon')" +
                  "BEGIN " +
                  "INSERT INTO dbo.[Page] (PageID, PageName, PageContent) VALUES(5,'Misyon ve Vizyon','')" +
                  "END" +
                  " " +
                  "if not exists(select * from dbo.[Page] where PageName = 'Gizlilik Politikası')" +
                  "BEGIN " +
                  "INSERT INTO dbo.[Page] (PageID, PageName, PageContent) VALUES(2,'Gizlilik Politikası','')" +
                  "END" +
                  " " +
                  "if not exists(select * from dbo.[Page] where PageName = 'Mesafeli Satış Sözleşmesi')" +
                  "BEGIN " +
                  "INSERT INTO dbo.[Page] (PageID, PageName, PageContent) VALUES(3,'Mesafeli Satış Sözleşmesi','')" +
                  "END" +
                  " " +
                  "if not exists(select * from dbo.[Page] where PageName = 'Teslimat ve İade')" +
                  "BEGIN " +
                  "INSERT INTO dbo.[Page] (PageID, PageName, PageContent) VALUES(4,'Teslimat ve İade','')" +
                  "END";
        }
    }
}
