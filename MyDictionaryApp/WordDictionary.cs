using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Text;
using System.Threading.Tasks;
using Serilog;

namespace MyDictionaryApp
{
    public class WordDictionary
    {
        public string Name { get; set; }

        [JsonInclude] 
        public Dictionary<string, string> Words { get; private set; }

        public WordDictionary(string name)
        {
            this.Name = name;
            this.Words = new Dictionary<string, string>();
        }
        public IReadOnlyDictionary<string, string> GetAllWords()
        {
            return Words;
        }

        public void AddWord(string originalWord, string translationWord)
        {
            if (string.IsNullOrWhiteSpace(originalWord) || string.IsNullOrWhiteSpace(translationWord))
            {
                Log.Warning("Спроба додати порожнє слово.");
                throw new ArgumentException("Слово чи переклад не можуть бути порожніми.");
            }

            try
            {
                Words.Add(originalWord, translationWord);
            }
            catch (ArgumentException)
            {
                Log.Warning("Спроба додати дублікат слова.");
                throw new ArgumentException($"Слово {originalWord} вже існує в цьому словнику.");
            }
        }

        public bool UpdateWord(string originalWord, string newTranslationWord)
        {
            if (string.IsNullOrWhiteSpace(originalWord) || string.IsNullOrWhiteSpace(newTranslationWord))
            {
                Log.Warning("Спроба оновити порожнє слово.");
                throw new ArgumentException("Слово чи переклад не можуть бути порожніми.");
            }

            if (Words.ContainsKey(originalWord))
            {
                Words[originalWord] = newTranslationWord;
                return true;
            }
            else
            {
                Log.Warning($"Слова '{originalWord}' немає у словнику.");
                return false;
            }
        }

        public bool DeleteWord(string originalWord)
        {
            if (string.IsNullOrWhiteSpace(originalWord))
            {
                Log.Warning("Спроба видалити порожнє слово.");
                throw new ArgumentException("Слово не може бути порожнім.");
            }

            if (Words.ContainsKey(originalWord))
            {
                Words.Remove(originalWord);
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool FindTranslation(string originalWord, out string translationWord)
        {
            if (string.IsNullOrWhiteSpace(originalWord))
            {
                Log.Warning("Спроба знайти порожнє слово.");
                throw new ArgumentException("Слово не може бути порожнім.");
            }

            return Words.TryGetValue(originalWord, out translationWord);
        }
    }
}
