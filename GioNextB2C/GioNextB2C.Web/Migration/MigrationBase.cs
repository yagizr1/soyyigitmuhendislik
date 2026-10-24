using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Migration
{
    /// <summary>
    /// Migration olusturma govde sinifi.
    /// SQL Server icin yazilmis raw SQL'i MySQL'e cevirip dondurmesi icin
    /// GetMySqlQuery() metodunu kullaniniz.
    /// </summary>
    public abstract class MigrationBase
    {
        /// <summary>
        /// Migration adini getirir
        /// yil_ay_gun_isim formatina sahip olmalidir
        /// </summary>
        public abstract string GetName();

        /// <summary>
        /// Calistirilacak SQL Server formatindaki sorguyu geriye doner
        /// (orijinal kodla geriye uyumluluk icin)
        /// </summary>
        public abstract string GetQuery(NatraDbContext natraDbContext);

        /// <summary>
        /// SQL Server SQL'ini MySQL syntax'ina cevirir.
        /// Startup.RunMigrations bunu cagirir.
        /// </summary>
        public string GetMySqlQuery(NatraDbContext natraDbContext)
        {
            var raw = GetQuery(natraDbContext);
            return MySqlSqlTranslator.Translate(raw);
        }

        /// <summary>
        /// Migration calistiktan sonra yapilmasi istenen bir is var ise bu metodda gerceklestirilir
        /// </summary>
        public virtual void DoAction(NatraDbContext natraDbContext)
        {
            ;
        }
    }
}
