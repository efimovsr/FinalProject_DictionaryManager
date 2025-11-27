using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using System.IO;
using System.Threading.Tasks;
using Serilog;

namespace MyDictionaryApp
{
    // Цю частину всю нагуглив і переробив під свій проект, тому що самостійно не вийшло зробити серилізацію XML, коли для словника використовую Dictionary

    [XmlRoot("WordEntry")]
    public class XmlWordEntry
    {
        public string Original { get; set; }
        public string Translation { get; set; }
    }
    
    [XmlRoot("Dictionary")]
    public class XmlDictionaryModel
    {
        public string Name { get; set; }

        [XmlArray("Words")]
        [XmlArrayItem("Word")]
        public List<XmlWordEntry> Words { get; set; } = new List<XmlWordEntry>();
    }

    [XmlRoot("DictionaryCollection")]
    public class XmlDictionaryList
    {
        [XmlElement("Dictionary")]
        public List<XmlDictionaryModel> Dictionaries { get; set; } = new List<XmlDictionaryModel>();
    }

    public class XmlStorageStrategy : IStorageStrategy
    {
        public void SaveToFile(Dictionary<string, WordDictionary> allDictionaries, string filePath)
        {
            try
            {
                XmlDictionaryList exportModel = new XmlDictionaryList();

                foreach (var kvp in allDictionaries)
                {
                    var dict = kvp.Value;

                    XmlDictionaryModel xmlDict = new XmlDictionaryModel
                    {
                        Name = dict.Name
                    };

                    foreach (var word in dict.GetAllWords())
                    {
                        xmlDict.Words.Add(new XmlWordEntry
                        {
                            Original = word.Key,
                            Translation = word.Value
                        });
                    }

                    exportModel.Dictionaries.Add(xmlDict);
                }

                XmlSerializer serializer = new XmlSerializer(typeof(XmlDictionaryList));

                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    serializer.Serialize(fs, exportModel);
                }

                Log.Information("XML дані успішно збережені.");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Помилка під час збереження XML-файлу.");
                throw;
            }
        }

        public Dictionary<string, WordDictionary> LoadFromFile(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    Log.Warning("XML-файл не знайдено. Повертаємо порожній словник.");
                    return new Dictionary<string, WordDictionary>();
                }

                XmlSerializer serializer = new XmlSerializer(typeof(XmlDictionaryList));

                XmlDictionaryList imported;

                using (FileStream fs = new FileStream(filePath, FileMode.Open))
                {
                    imported = (XmlDictionaryList)serializer.Deserialize(fs);
                }

                Dictionary<string, WordDictionary> result = new Dictionary<string, WordDictionary>();

                foreach (var xmlDict in imported.Dictionaries)
                {
                    WordDictionary wd = new WordDictionary(xmlDict.Name);

                    foreach (var entry in xmlDict.Words)
                    {
                        // Використовуємо AddWord, щоб працювала валідація
                        wd.AddWord(entry.Original, entry.Translation);
                    }

                    result.Add(xmlDict.Name, wd);
                }

                Log.Information("XML-файл успішно завантажено.");

                return result;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Помилка під час завантаження XML-файлу.");
                return new Dictionary<string, WordDictionary>();
            }
        }
    }
}
