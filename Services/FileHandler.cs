using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeleprompterApp
{
    public static class FileHandler
    {
        public static string LoadFile(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    using (var reader = new StreamReader(path))
                    {
                        return reader.ReadToEnd();
                    }
                }
            }
            catch
            {

            }
            return string.Empty;
        }
    
        public static void SaveFile(string path, string text)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return; 
            }
            
            try
            {
                File.WriteAllText(path, text);
            }
            catch
            {

            }
        }

        public static void DeleteSave(string path)
        {
            if(string.IsNullOrWhiteSpace(path))
            {
                return; 
            }

            try
            {
                if(File.Exists(path))
                {
                    File.Delete(path); 
                }
            }
            catch
            {

            }
        }

        public static bool CheckIfFileExists(string path)
        {
            try
            {
                if (File.Exists(path))
                    return true;
            }
            catch
            {

            }
            return false;
        }
    }
}
