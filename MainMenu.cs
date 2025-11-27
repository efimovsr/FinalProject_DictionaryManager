using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyDictionaryApp
{
    public class MainMenu
    {
        private readonly DictionaryManager _dictionaryManager;

        public MainMenu(DictionaryManager dictionaryManager)
        {
            this._dictionaryManager = dictionaryManager;
        }

        public void Run()
        {
            bool running = true;
            while (running)
            {
                UI.Title("ГОЛОВНЕ МЕНЮ");
                UI.Separator();
                UI.MenuOption("1", "Створити словник");
                UI.MenuOption("2", "Показати список словників");
                UI.MenuOption("3", "Робота зі словником");
                UI.MenuOption("4", "Видалити словник");
                UI.MenuOption("5", "Перейменувати словник");
                UI.MenuOption("6", "Імпорт словника з файлу");
                UI.MenuOption("0", "Вихід");
                Console.Write("> ");

                string input = Console.ReadLine();

                switch (input)
                {

                    case "1":
                        try
                        {
                            string name = UI.PromptInput("Введіть назву словника: ");

                            if (_dictionaryManager.CreateDictionary(name))
                            {
                                UI.Success($"Успіх. Словник {name} створено.");
                            }
                            else
                            {
                                UI.Error($"Помилка: Словник {name} вже існує");
                            }
                        }
                        catch (ArgumentException ex)
                        {
                            UI.Error($"{ex.Message}");
                        }
                        UI.Separator();
                        break;

                    case "2":
                        UI.Title("ВАШІ СЛОВНИКИ");
                        UI.Separator();

                        if (_dictionaryManager.GetAllDictionaries().Count == 0)
                        {
                            UI.Error("Помилка: Список порожній.");
                        }
                        else
                        {
                            foreach (var names in _dictionaryManager.GetAllDictionaries().Keys)
                            {
                                Console.WriteLine($"- {names}");
                            }
                        }
                        UI.Separator();
                        break;

                    case "3":
                        string inputName = UI.PromptInput("Введіть назву словника: ");

                        if (_dictionaryManager.GetAllDictionaries().ContainsKey(inputName))
                        {
                            UI.CleanScreen();
                            var menu = new DictionaryMenu(_dictionaryManager.GetAllDictionaries()[inputName], inputName);
                            menu.Run();
                        }
                        else
                        {
                            UI.Error("Помилка: Словник не знайдено.");
                        }
                        UI.Separator();
                        break;

                    case "4":
                        try
                        {
                            string delDict = UI.PromptInput("Введіть назву словника, який хочете видалити: ");

                            if (_dictionaryManager.DeleteDictionary(delDict))
                            {
                                UI.Success($"Словник {delDict} успішно видалений.");
                            }
                            else
                            {
                                UI.Error("Помилка: Словник не знайдено.");
                            }
                        }
                        catch (ArgumentException ex)
                        {
                            UI.Error($"{ex.Message}");
                        }
                        UI.Separator();
                        break;

                    case "5":
                        try
                        {
                            string oldNameDict = UI.PromptInput("Введіть назву словника, який хочете перейменувати: ");

                            string newNameDict = UI.PromptInput("Введіть нову назву словника: ");

                            if (_dictionaryManager.RenameDictionary(oldNameDict, newNameDict))
                            {
                                UI.Success("Словник успішно перейменовано.");
                            }
                            else
                            {
                                UI.Error($"Помилка: Словника {oldNameDict} не існує або нова назва зайнята.");
                            }
                        }
                        catch (ArgumentException ex)
                        {
                            UI.Error($"{ex.Message}");
                        }
                        UI.Separator();
                        break;

                    case "6":
                        try
                        {
                            string importFileInput = UI.PromptInput("Введи назву файлу: ");

                            if (!importFileInput.EndsWith(".txt"))
                            {
                                importFileInput += ".txt";
                            }

                            string fileName = importFileInput;

                            if (!File.Exists(fileName))
                            {
                                UI.Error("Файл не знайдено.");
                                UI.Separator();
                                break;
                            }

                            var lines = File.ReadAllLines(fileName);

                            if (lines.Length == 0)
                            {
                                UI.Error("Файл порожній.");
                                UI.Separator();
                                break;
                            }

                            string dictName = Path.GetFileNameWithoutExtension(fileName);

                            if (_dictionaryManager.GetAllDictionaries().ContainsKey(dictName))
                            {
                                UI.Error("Словник вже існує.");
                                UI.Separator();
                                break;
                            }

                            WordDictionary newDict = new WordDictionary(dictName);

                            foreach (var line in lines)
                            {
                                if (string.IsNullOrWhiteSpace(line)) continue;

                                var parts = line.Split(':');

                                if (parts.Length == 2)
                                {
                                    var key = parts[0].Trim();
                                    var value = parts[1].Trim();

                                    newDict.AddWord(key, value);
                                }
                            }

                            if (_dictionaryManager.AddImportedDictionary(newDict))
                            {
                                UI.Success("Словник успішно імпортовано.");
                            }
                        }
                        catch (Exception)
                        {
                            UI.Error("Не вдалося імпортувати словник.");
                        }
                        UI.Separator();
                        break;

                    case "0":
                        running = false;
                        UI.Separator();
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
