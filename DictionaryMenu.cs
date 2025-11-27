using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyDictionaryApp
{
    public class DictionaryMenu
    {
        private readonly WordDictionary _dictionary;
        private readonly string _name;

        public DictionaryMenu(WordDictionary dictionary, string name)
        {
            this._dictionary = dictionary;
            this._name = name;
        }

        public void Run()
        {
            bool running = true;
            while (running)
            {
                UI.Title($"МЕНЮ СЛОВНИКА {_name}");
                UI.Separator();
                UI.MenuOption("1", "Додати слово");
                UI.MenuOption("2", "Знайти переклад");
                UI.MenuOption("3", "Видалити слово");
                UI.MenuOption("4", "Редагувати переклад");
                UI.MenuOption("5", "Показати всі слова");
                UI.MenuOption("6", "Експорт словника у .txt");
                UI.MenuOption("0", "Назад у головне меню");
                Console.Write("> ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        try
                        {
                            string originalWord = UI.PromptInput("Введіть оригінал слова: ");

                            string translationWord = UI.PromptInput("Введіть переклад слова: ");

                            _dictionary.AddWord(originalWord, translationWord);
                            UI.Success("Ви успішно додали слово.");
                        }
                        catch (ArgumentException ex)
                        {
                            UI.Error($"{ex.Message}");
                        }
                        UI.Separator();
                        break;

                    case "2":
                        try
                        {
                            string searchWord = UI.PromptInput("Введіть слово для пошуку: ");

                            if (_dictionary.FindTranslation(searchWord, out string translation))
                            {
                                UI.Info($"Твій переклад - {translation}.");
                            }
                            else
                            {
                                UI.Error("Помилка: Слово не знайдено.");
                            }
                        }
                        catch (ArgumentException ex)
                        {
                            UI.Error($"{ex.Message}");
                        }
                        UI.Separator();
                        break;

                    case "3":
                        try
                        {
                            string delWord = UI.PromptInput("Введіть слово для видалення: ");

                            if (_dictionary.DeleteWord(delWord))
                            {
                                UI.Success("Слово успішно видалене.");
                            }
                            else
                            {
                                UI.Error("Помилка: Слово не знайдено.");
                            }
                        }
                        catch (ArgumentException ex)
                        {
                            UI.Error($"{ex.Message}");
                        }
                        UI.Separator();
                        break;

                    case "4":
                        try
                        {
                            string wordToUpdate = UI.PromptInput("Введіть слово, яке хочете змінити: ");
                            string newTranslation = UI.PromptInput("Введіть новий переклад: ");

                            bool updated = _dictionary.UpdateWord(wordToUpdate, newTranslation);

                            if (updated)
                            {
                                UI.Success("Переклад успішно оновлено.");
                            }
                            else
                            {
                                UI.Error("Помилка: Слово не знайдено.");
                            }
                        }
                        catch (ArgumentException ex)
                        {
                            UI.Error(ex.Message);
                        }
                        UI.Separator();
                        break;

                    case "5":
                        UI.Info("Слова у словнику:");

                        if (_dictionary.GetAllWords().Count == 0)
                        {
                            UI.Error($"Помилка: Словник {_name} порожній.");
                        }
                        else
                        {
                            foreach (var entry in _dictionary.GetAllWords())
                            {
                                Console.WriteLine($"{entry.Key} - {entry.Value}");
                            }
                        }
                        UI.Separator();
                        break;

                    case "6":
                        try
                        {
                                string fileNameInput = UI.PromptInput("Введи назву файлу: ");

                                if (!fileNameInput.EndsWith(".txt"))
                                {
                                    fileNameInput += ".txt";
                                }

                                string fileName = fileNameInput;

                                StringBuilder builder = new StringBuilder();

                                foreach (var entry in _dictionary.GetAllWords())
                                {
                                    builder.AppendLine($"{entry.Key}: {entry.Value}");
                                }

                                File.WriteAllText(fileName, builder.ToString());

                                UI.Success($"Словник успішно експортовано у файл {fileName}");
                        }
                        catch (Exception)
                        {
                            UI.Error("Помилка: Не вдалося експортувати словник.");
                        }
                        UI.Separator();
                        break;

                    case "0":
                        UI.CleanScreen();
                        running = false;
                        break;

                    default:
                        UI.Error("Помилка: Невідома команда.");
                        UI.Separator();
                        break;
                }
            }
        }
    }
}
