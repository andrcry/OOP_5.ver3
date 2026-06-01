using Lab5_Version1;
using Lab5_Version2;
using System;

namespace Lab5_Version3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Service service = new Service();
            service.FilePath = "protocol_v3.txt";
            System.IO.File.WriteAllText(service.FilePath, "--- ПОЧАТОК РОБОТИ З МЕНЮ (ВЕРСІЯ 3) ---\n");

            // Підготовка даних
            SetOfAuthor authorSet = new SetOfAuthor(3); // Створили набір на 3 місця
            Paper originalPaper = new Paper("Основи штучного інтелекту", 20, 15, 98.5);

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n=================================================");
                Console.WriteLine(" ГОЛОВНЕ МЕНЮ: ІНДЕКСАТОРИ ТА КОПІЮВАННЯ (ВЕРСІЯ 3)");
                Console.WriteLine("=================================================");
                Console.WriteLine("1. Записати нового Автора в масив (через Індексатор)");
                Console.WriteLine("2. Переглянути всіх Авторів у масиві (через Індексатор)");
                Console.WriteLine("3. Створити копію статті (через Конструктор копії)");
                Console.WriteLine("0. Вихід");
                Console.WriteLine("=================================================");

                string choice = service.ReadFromConsole("Оберіть дію (0-3): ");
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        string indexStr = service.ReadFromConsole("Введіть індекс комірки (від 0 до 2): ");
                        if (int.TryParse(indexStr, out int index) && index >= 0 && index < authorSet.Length)
                        {
                            string name = service.ReadFromConsole("Введіть ПІБ Автора: ");
                            // Використання індексатора для запису (set)
                            authorSet[index] = new Author("A" + index, name, "Активний", DateTime.Now, "Студент", 1000);
                            service.PrintAndLog($"[Успіх] Автора '{name}' записано у комірку [{index}].");
                        }
                        else
                        {
                            Console.WriteLine("Помилка: невірний індекс! Масив має розмір від 0 до 2.");
                        }
                        break;

                    case "2":
                        service.PrintAndLog("--- СПИСОК АВТОРІВ ---");
                        for (int i = 0; i < authorSet.Length; i++)
                        {
                            // Використання індексатора для читання (get)
                            Author current = authorSet[i];
                            if (current != null)
                                service.PrintAndLog($"Комірка [{i}]: {current.Title} ({current.Degree})");
                            else
                                service.PrintAndLog($"Комірка [{i}]: порожньо");
                        }
                        break;

                    case "3":
                        service.PrintAndLog("--- ОРИГІНАЛЬНА СТАТТЯ ---");
                        service.PrintAndLog($"Назва: {originalPaper.Title}, Сторінок: {originalPaper.PagesCount}");
                        service.PrintAndLog($"Посилання: {originalPaper.ReferencesCount}, Унікальність: {originalPaper.UniquenessLevel}%");

                        // Створення копії
                        Paper clonedPaper = new Paper(originalPaper);

                        service.PrintAndLog("\n--- СТВОРЕНА КОПІЯ (за умовою завдання) ---");
                        service.PrintAndLog($"Назва: {clonedPaper.Title}, Сторінок: {clonedPaper.PagesCount}");
                        service.PrintAndLog($"Посилання: {clonedPaper.ReferencesCount}, Унікальність: {clonedPaper.UniquenessLevel}%");
                        break;

                    case "0":
                        exit = true;
                        service.PrintAndLog("Роботу програми завершено.");
                        break;

                    default:
                        Console.WriteLine("Помилка! Оберіть пункт від 0 до 3.");
                        break;
                }
            }
        }
    }
}