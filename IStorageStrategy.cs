using System;
using System.Collections.Generic;

namespace MyDictionaryApp
{
    public interface IStorageStrategy
    {
        void SaveToFile(Dictionary<string, WordDictionary> allDictionaries, string filePath);
        Dictionary<string, WordDictionary> LoadFromFile(string filePath);
    }
}