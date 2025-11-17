using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace REZERVASYON_2._0.Services
{
    public static class JsonStore
    {
        private static readonly JsonSerializerOptions _options = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        private static string GetPath(string fileName)
        {
            // JSON dosyalarını exe’nin yanına yaz
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            return Path.Combine(baseDir, fileName);
        }

        public static List<T> Load<T>(string fileName, List<T> fallback)
        {
            var path = GetPath(fileName);

            if (!File.Exists(path))
                return fallback;

            try
            {
                var json = File.ReadAllText(path, Encoding.UTF8);
                var data = JsonSerializer.Deserialize<List<T>>(json, _options);
                return data ?? fallback;
            }
            catch
            {
                // JSON bozulursa uygulama patlamasın
                return fallback;
            }
        }

        public static void Save<T>(string fileName, List<T> data)
        {
            var path = GetPath(fileName);
            var json = JsonSerializer.Serialize(data, _options);
            File.WriteAllText(path, json, Encoding.UTF8);
        }
    }
}
