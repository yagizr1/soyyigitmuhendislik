using System.Collections.Generic;

namespace GioNextB2C.Web.Models
{
    public class AISettingsModel
    {
        public string DefaultProvider { get; set; } = "groq";
        public Dictionary<string, AIProviderConfig> Providers { get; set; } = new();
    }

    public class AIProviderConfig
    {
        public bool Active { get; set; }
        public string ApiKey { get; set; } = "";
        public string Model { get; set; } = "";
        public bool AutoFallback { get; set; }
    }
}
