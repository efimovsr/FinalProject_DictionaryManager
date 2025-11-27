using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.IO;
using System.Threading.Tasks;
using Serilog;

namespace MyDictionaryApp
{
    public class JsonStorageStrategy : IStorageStrategy
    {
        public void SaveToFile(Dictionary<string, WordDictionary> AllDictionaries, string filePath)
        {
            string jsonString = JsonSerializer.Serialize(AllDictionaries, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });

            File.WriteAllText(filePath, jsonString);
        }

        public Dictionary<string, WordDictionary> LoadFromFile(string filePath)
        {

            if (!File.Exists(filePath))
            {
                return new Dictionary<string, WordDictionary>();
            }

            string jsonFromFile = File.ReadAllText(filePath);

            try
            {
                var data = JsonSerializer.Deserialize<Dictionary<string, WordDictionary>>(jsonFromFile);

                if (data == null)
                {
                    return new Dictionary<string, WordDictionary>();
                }
                else
                {
                    return data;
                }
            }
            catch (Exception)
            {
                Log.Warning("Не вдалося прочитати dictionary.data. Повертаємо порожній словник.");
                return new Dictionary<string, WordDictionary>();
            }
        }
    }
}
