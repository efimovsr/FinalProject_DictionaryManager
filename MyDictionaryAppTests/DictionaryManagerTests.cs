using MyDictionaryApp;
using Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyDictionaryAppTests
{
    public class DictionaryManagerTests
    {
        [Fact]
        public void TrueCreateDictionary()
        {
            DictionaryManager manager = new DictionaryManager(new TestStorageStrategy(), "fake.json");

            bool result = manager.CreateDictionary("en-ua");

            Assert.True(result);
            Assert.Contains("en-ua", manager.AllDictionaries.Keys);
        }

        [Fact]
        public void DuplicateCreateDictionary()
        {
            DictionaryManager manager = new DictionaryManager(new TestStorageStrategy(), "fake.json");
            bool result = manager.CreateDictionary("en-ua");

            bool newResult = manager.CreateDictionary("en-ua");

            Assert.False(newResult);
            Assert.Equal(1, manager.AllDictionaries.Count);
        }

        [Fact]
        public void CreateDictionary_WhenNameIsNullOrEmpty()
        {
            DictionaryManager manager = new DictionaryManager(new TestStorageStrategy(), "fake.json");

            Assert.Throws<ArgumentException>(() => manager.CreateDictionary(null));
            Assert.Throws<ArgumentException>(() => manager.CreateDictionary(""));
            Assert.Throws<ArgumentException>(() => manager.CreateDictionary(" "));
        }

        [Fact]
        public void DeleteDictionary()
        {
            DictionaryManager manager = new DictionaryManager(new TestStorageStrategy(), "fake.json");
            manager.CreateDictionary("en-ua");

            bool deleteResult = manager.DeleteDictionary("en-ua");

            Assert.True(deleteResult);
            Assert.False(manager.AllDictionaries.ContainsKey("en-ua"));
        }

        [Fact]
        public void DeleteNotExistingDictionary()
        {
            DictionaryManager manager = new DictionaryManager(new TestStorageStrategy(), "fake.json");

            bool deleteResult = manager.DeleteDictionary("en-ua");

            Assert.False(deleteResult);
        }

        [Fact]
        public void DeleteDictionary_WhenNameIsNullOrEmpty()
        {
            DictionaryManager manager = new DictionaryManager(new TestStorageStrategy(), "fake.json");

            Assert.Throws<ArgumentException>(() => manager.DeleteDictionary(null));
            Assert.Throws<ArgumentException>(() => manager.DeleteDictionary(""));
            Assert.Throws<ArgumentException>(() => manager.DeleteDictionary(" "));
        }

        [Fact]
        public void RenameDictionary()
        { 
            DictionaryManager manager = new DictionaryManager(new TestStorageStrategy(), "fake.json");
            manager.CreateDictionary("en-ua");

            bool result = manager.RenameDictionary("en-ua", "English-Ukrainian");

            Assert.True(result);
            Assert.False(manager.AllDictionaries.ContainsKey("en-ua"));
            Assert.True(manager.AllDictionaries.ContainsKey("English-Ukrainian"));
            Assert.Equal("English-Ukrainian", manager.AllDictionaries["English-Ukrainian"].Name);
        }

        [Fact]
        public void RenameDictionaryNameNotExisting()
        {  
            DictionaryManager manager = new DictionaryManager(new TestStorageStrategy(), "fake.json");

            bool result = manager.RenameDictionary("old name", "new name");
            
            Assert.False(result);
        }

        [Fact]
        public void RenameNewNameIsTaken()
        {
            DictionaryManager manager = new DictionaryManager(new TestStorageStrategy(), "fake.json");
            manager.CreateDictionary("en-ua");
            manager.CreateDictionary("de-ua");

            bool result = manager.RenameDictionary("de-ua", "en-ua");
            
            Assert.False(result);
            Assert.Equal(2, manager.AllDictionaries.Count);
        }

        [Fact]
        public void RenameDictionary_WhenOldOrNewNameIsInvalid()
        {
            DictionaryManager manager = new DictionaryManager(new TestStorageStrategy(), "fake.json");

            Assert.Throws<ArgumentException>(() => manager.RenameDictionary(null, "en-ua"));
            Assert.Throws<ArgumentException>(() => manager.RenameDictionary("en-ua", null));
            Assert.Throws<ArgumentException>(() => manager.RenameDictionary("en-ua", " "));
        }
    }
}
