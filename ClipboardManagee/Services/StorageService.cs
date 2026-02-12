using ClipboardManagee.Models;
using System.IO;
using System.Text.Json;

namespace ClipboardManagee.Services
{
    public class StorageService
    {
        private static readonly string AppDataPath =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ClipboardManager");

        private static readonly string ItemsFilePath = Path.Combine(AppDataPath, "items.json");
        private static readonly string SettingsFilePath = Path.Combine(AppDataPath, "settings.json");

        public StorageService()
        {
            if (!Directory.Exists(AppDataPath))
            {
                Directory.CreateDirectory(AppDataPath);
            }
        }

        public void SaveItems(IEnumerable<ClipboardItem> items)
        {
            var json = JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(ItemsFilePath, json);
        }

        public List<ClipboardItem> LoadItems()
        {
            if (!File.Exists(ItemsFilePath))
                return new List<ClipboardItem>();

            var json = File.ReadAllText(ItemsFilePath);
            return JsonSerializer.Deserialize<List<ClipboardItem>>(json) ?? new List<ClipboardItem>();
        }

        public void SaveSettings(AppSettings settings)
        {
            var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsFilePath, json);
        }

        public AppSettings LoadSettings()
        {
            if (!File.Exists(SettingsFilePath))
                return new AppSettings();

            var json = File.ReadAllText(SettingsFilePath);
            return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
        }
    }
}