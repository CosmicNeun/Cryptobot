using System;
using System.IO;
using Newtonsoft.Json;

namespace tpopovska.Core
{
    // Model kako izgleda naš JSON fajl
    public class AppSettings
    {
        public string ApiKey { get; set; }
        public string ApiSecret { get; set; }
    }

    public static class ConfigHelper
    {
        // Putanja gde se kreira appsettings.json (u istom folderu gde je i .exe fajl)
        private static readonly string _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");

        // Čuva ključeve i odmah ih enkriptuje
        public static void SaveEncryptedCredentials(string plainApiKey, string plainApiSecret)
        {
            var settings = new AppSettings
            {
                ApiKey = SecurityHelper.Encrypt(plainApiKey),
                ApiSecret = SecurityHelper.Encrypt(plainApiSecret)
            };

            string json = JsonConvert.SerializeObject(settings, Formatting.Indented);
            File.WriteAllText(_filePath, json);
        }

        public static AppSettings LoadDecryptedCredentials()
        {
            if (!File.Exists(_filePath)) return null;

            string json = File.ReadAllText(_filePath);
            var settings = JsonConvert.DeserializeObject<AppSettings>(json);

            if (settings != null)
            {
                settings.ApiKey = SecurityHelper.Decrypt(settings.ApiKey);
                settings.ApiSecret = SecurityHelper.Decrypt(settings.ApiSecret);
            }
            return settings;
        }
    }
}