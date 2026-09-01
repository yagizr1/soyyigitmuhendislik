using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using GioNextB2C.Db.Entities.Concrete;
using Newtonsoft.Json;


namespace GioNextB2C.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // SSL/TLS yapılandırması - iyzico API için gerekli
            // iyzico API TLS 1.2 veya üzerini gerektirir
            // .NET Framework varsayılan olarak TLS 1.0 kullanabilir, bu yüzden açıkça TLS 1.2+ belirtiyoruz
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;

            CreateWebHostBuilder(args).Build().Run();
        }

        public static IWebHostBuilder CreateWebHostBuilder(string[] args) =>
            WebHost.CreateDefaultBuilder(args)
                .UseStartup<Startup>();
    }
}
