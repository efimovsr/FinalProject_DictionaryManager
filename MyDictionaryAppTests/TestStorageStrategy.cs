using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyDictionaryApp;

namespace MyDictionaryAppTests
{
    public class TestStorageStrategy : IStorageStrategy
    {
        public void SaveToFile(Dictionary<string, WordDictionary> AllDictionaries, string filePath)
        {
        }
        public Dictionary<string, WordDictionary> LoadFromFile(string filePath)
        {
            return new Dictionary<string, WordDictionary>();
        }
    }
}
