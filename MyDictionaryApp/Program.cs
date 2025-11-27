using MyDictionaryApp;
using System.Runtime.CompilerServices;
using System.Text;
using System.Transactions;
using Serilog;

namespace MyDictionaryApp
{
    public class Program
    {
        public static void Main()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug() 
                .WriteTo.File("logs/dictionary_log.txt", rollingInterval: RollingInterval.Day) 
                .CreateLogger();

            try
            {
                Log.Information("Програма запущена.");
                Console.OutputEncoding = Encoding.UTF8;
                Console.InputEncoding = Encoding.UTF8;

                UI.Title("ОБЕРИ ФОРМАТ ЗБЕРЕЖЕННЯ");
                UI.MenuOption("1", "JSON");
                UI.MenuOption("2", "XML");
                Console.Write("> ");

                string choice = Console.ReadLine();

                IStorageStrategy strategy;
                string filePath;

                if (choice == "2")
                {
                    strategy = new XmlStorageStrategy();
                    filePath = "dictionary.xml";
                    UI.Info("Формат збереження: XML");
                }
                else
                {
                    strategy = new JsonStorageStrategy();
                    filePath = "dictionary.json";
                    UI.Info("Формат збереження: JSON");
                }

                DictionaryManager manager = new DictionaryManager(strategy, filePath);
                manager.Load();

                var mainMenu = new MainMenu(manager);
                mainMenu.Run();

                manager.Save();
                UI.Success("Вихід успішний.");
            }

            catch (Exception ex)
            {
                Log.Fatal(ex, "Програма аварійно завершена.");
                UI.Error("Програма завершилася з помилкою.");
            }

            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}
