using System;
using System.IO;
using GioNextB2C.Web.Models;
using Microsoft.AspNetCore.Hosting;
using Newtonsoft.Json;

namespace GioNextB2C.Web.Services
{
    public class AISettingsService
    {
        private readonly IWebHostEnvironment _env;
        private static readonly object _lock = new();

        public AISettingsService(IWebHostEnvironment env)
        {
            _env = env;
        }

        private string AiJsonPath => Path.Combine(_env.ContentRootPath ?? AppDomain.CurrentDomain.BaseDirectory, "ai.json");

        public AISettingsModel Load()
        {
            try
            {
                lock (_lock)
                {
                    if (!File.Exists(AiJsonPath))
                        return new AISettingsModel();

                    var json = File.ReadAllText(AiJsonPath);
                    return JsonConvert.DeserializeObject<AISettingsModel>(json) ?? new AISettingsModel();
                }
            }
            catch
            {
                return new AISettingsModel();
            }
        }

        public void Save(AISettingsModel model)
        {
            lock (_lock)
            {
                var json = JsonConvert.SerializeObject(model, Formatting.Indented);
                File.WriteAllText(AiJsonPath, json);
            }
        }
    }
}
