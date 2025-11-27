using MyDictionaryApp;
using Newtonsoft.Json.Linq;
using System.Text;
using Xunit;

namespace MyDictionaryAppTests
{
    public class WordDictionaryTests
    {
        [Fact]
        public void AddWords()
        {
            WordDictionary dict = new WordDictionary("Test1");

            dict.AddWord("orange", "апельсин");

            Assert.Contains("orange", dict.Words.Keys);
        }

        [Fact]
        public void NullWords()
        {
            WordDictionary dict = new WordDictionary("Test2");

            Assert.Throws<ArgumentException>(() => dict.AddWord(null, "апельсин"));
            Assert.Throws<ArgumentException>(() => dict.AddWord("orange", null));
        }

        [Fact]
        public void NotOverwriteWords()
        {
            WordDictionary dict = new WordDictionary("Test3");

            dict.AddWord("orange", "апельсин");

            Assert.Throws<ArgumentException>(() => dict.AddWord("orange", "апельсин1"));
        }

        [Fact]
        public void UpdateWords_ChangedTranslation()
        { 
            WordDictionary dict = new WordDictionary("Test4");
            dict.AddWord("orange", "апЕльсин");

            dict.UpdateWord("orange", "апельсин");

            Assert.Equal("апельсин", dict.Words["orange"]);
        }

        [Fact]
        public void UpdateNotExisitingWord()
        {
            WordDictionary dict = new WordDictionary("Test5");
            dict.AddWord("apple", "яблуко");

            Assert.False(dict.UpdateWord("orange", "апельсин"));
        }

        [Fact]
        public void UpdateWord_WhenOriginalIsNull()
        {
            WordDictionary dict = new WordDictionary("Test10");
            dict.AddWord("apple", "яблуко");

            Assert.Throws<ArgumentException>(() => dict.UpdateWord(null, "апельсин"));
        }

        [Fact]
        public void UpdateWord_WhenTranslationIsNull()
        {
            WordDictionary dict = new WordDictionary("Test11");
            dict.AddWord("apple", "яблуко");

            Assert.Throws<ArgumentException>(() => dict.UpdateWord("apple", null));
        }

        [Fact]
        public void RemoveWords()
        {
            WordDictionary dict = new WordDictionary("Test6");
            dict.AddWord("apple", "яблуко");

            dict.DeleteWord("apple");

            Assert.False(dict.Words.ContainsKey("apple"));
        }

        [Fact]
        public void RemoveNotExisitingWord()
        {
            WordDictionary dict = new WordDictionary("Test7");

            bool result = dict.DeleteWord("apple");

            Assert.False(result);
        }

        [Fact]
        public void RemoveWord_WhenOriginalIsNull()
        {
            WordDictionary dict = new WordDictionary("Test12");

            Assert.Throws<ArgumentException>(() => dict.DeleteWord(null));

        }

        [Fact]
        public void FindCorrectTranslation()
        {
            WordDictionary dict = new WordDictionary("Test8");
            dict.AddWord("apple", "яблуко");

            bool result = dict.FindTranslation("apple", out string translationResult);

            Assert.True(result);
            Assert.Equal("яблуко", translationResult);
        }

        [Fact]
        public void FindTranslationNotExistingWord()
        {
            WordDictionary dict = new WordDictionary("Test9");

            bool result = dict.FindTranslation("apple", out string translationResult);

            Assert.False(result);
            Assert.Null(translationResult);
        }

        [Fact]
        public void FindTranslation_WhenOriginalIsNull()
        {
            WordDictionary dict = new WordDictionary("Test13");

            Assert.Throws<ArgumentException>(() => dict.FindTranslation(null, out _));

        }
    }
}