using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Serilog;

namespace MyDictionaryApp
{
    public class DictionaryManager
    {
        public Dictionary<string, WordDictionary> AllDictionaries { get; private set; }
        public IReadOnlyDictionary<string, WordDictionary> GetAllDictionaries()
        {
            return AllDictionaries;
        }
        public string FilePath { get; }

        private readonly IStorageStrategy _storageStrategy;
        public DictionaryManager(IStorageStrategy strategy, string filePath)
        {
            if (strategy == null)
            {
                Log.Error("У конструктор DictionaryManager передано null як strategy.");
                throw new ArgumentNullException(nameof(strategy), "Strategy не може бути null.");
            }

            _storageStrategy = strategy;
            FilePath = filePath;
            AllDictionaries = new Dictionary<string, WordDictionary>();
        }

        public void Save()
        {
            try
            {
                _storageStrategy.SaveToFile(AllDictionaries, FilePath);
                Log.Information($"Дані успішно збережені у файл: {FilePath}");
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Помилка збереження даних у файл: {FilePath}");
            }
        }

        public void Load()
        {
            try
            {
                var loadedData = _storageStrategy.LoadFromFile(FilePath);

                if (loadedData != null)
                {
                    this.AllDictionaries = loadedData;
                    Log.Information($"Дані успішно завантажено з файлу: {FilePath}");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Помилка завантаження даних з файлу: {FilePath}");

                AllDictionaries = new Dictionary<string, WordDictionary>();
            }
        }

        public bool CreateDictionary(string dictionaryName)
        {
            if (string.IsNullOrWhiteSpace(dictionaryName))
            {
                Log.Warning("Спроба додати порожній словник.");
                throw new ArgumentException("Назва словника не може бути порожньою.");
            }

            else if (AllDictionaries.ContainsKey(dictionaryName))
            {
                return false;
            }
            else
            {
                WordDictionary newDict = new WordDictionary(dictionaryName);
                AllDictionaries.Add(dictionaryName, newDict);
                return true;
            }
        }
        public bool DeleteDictionary(string dictionaryName)
        {
            if (string.IsNullOrWhiteSpace(dictionaryName))
            {
                Log.Warning("Спроба видалити порожній словник.");
                throw new ArgumentException("Назва словника не може бути порожньою.");
            }

            else if (AllDictionaries.ContainsKey(dictionaryName))
            {
                AllDictionaries.Remove(dictionaryName);
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool RenameDictionary(string dictionaryName, string newName)
        {
            if (string.IsNullOrWhiteSpace(dictionaryName) || string.IsNullOrWhiteSpace(newName))
            {
                Log.Warning("Назва словника не може бути порожньою.");
                throw new ArgumentException("Назва словника не може бути порожньою.");
            }

            else if (!AllDictionaries.ContainsKey(dictionaryName) || AllDictionaries.ContainsKey(newName))
            {
                return false;
            }
            else
            {
                WordDictionary dict = AllDictionaries[dictionaryName];

                AllDictionaries.Remove(dictionaryName);

                dict.Name = newName;

                AllDictionaries.Add(newName, dict);

                return true;
            }
        }

        public bool AddImportedDictionary(WordDictionary dictionary)
        {
            if (dictionary == null)
                throw new ArgumentNullException(nameof(dictionary), "Словник не може бути null");

            string name = dictionary.Name;

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Назва словника не може бути порожньою.");

            if (AllDictionaries.ContainsKey(name))
                return false;

            AllDictionaries.Add(name, dictionary);
            return true;
        }
    }
}
