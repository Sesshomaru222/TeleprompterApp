using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.IO;
using System.Windows;

namespace TeleprompterApp.Services
{
    public static class SettingsManager
    {
        public static Settings LoadSettings(string filepath)
        {
            try
            {
                if (File.Exists(filepath))
                {
                    using var reader = new StreamReader(filepath);

                    var json = reader.ReadToEnd();
                    var loaded = JsonSerializer.Deserialize<Settings>(json);
                    if(loaded != null)
                        return loaded;
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An exception occured loading settings: {ex.Message}");
            }
            return Settings.GetDefault();
        }

        public static void SaveSettings(string filepath, Settings settings)
        {
            JsonSerializerOptions options = new JsonSerializerOptions();
            options.WriteIndented = true;

            try
            {
                var serialized = JsonSerializer.Serialize<Settings>(settings, options);
                using var writer = new StreamWriter(filepath);
                writer.Write(serialized);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An exception has occured saving user settings: {ex.Message}");
            }
        }
    }
}
