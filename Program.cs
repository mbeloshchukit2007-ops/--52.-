using System.Text;
using NotePadLite.Services;

namespace NotePadLite;

internal static class Program
{
    private static readonly DocumentManager Doc = new();

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        bool running = true;
        while (running)
        {
            ShowMenu();
            string? choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    Doc.NewDocument();
                    Console.WriteLine("Створено новий порожній документ.");
                    break;
                case "2":
                    HandleAddOrEdit();
                    break;
                case "3":
                    HandleFindAndReplace();
                    break;
                case "4":
                    ShowDocumentContent();
                    break;
                case "5":
                    ShowStatistics();
                    break;
                case "6":
                    HandleSave();
                    break;
                case "7":
                    HandleOpen();
                    break;
                case "0":
                    running = false;
                    Console.WriteLine("Роботу з редактором завершено.");
                    break;
                default:
                    Console.WriteLine("Помилка: невідомий пункт меню. Оберіть число від 0 до 7.");
                    break;
            }
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine($"\n── Текстовий редактор NotePadLite ({Doc.CurrentFileName}) ──");
        Console.WriteLine("1. Новий документ");
        Console.WriteLine("2. Додати або змінити рядок");
        Console.WriteLine("3. Пошук та заміна тексту");
        Console.WriteLine("4. Переглянути вміст документа");
        Console.WriteLine("5. Статистика тексту (рядки, слова, символи)");
        Console.WriteLine("6. Зберегти у файл (.txt)");
        Console.WriteLine("7. Відкрити файл (.txt)");
        Console.WriteLine("0. Вихід");
        Console.Write("Оберіть дію (0-7): ");
    }

    private static void HandleAddOrEdit()
    {
        Console.Write("Режим (1 — додати в кінець, 2 — змінити рядок за номером): ");
        string? mode = Console.ReadLine()?.Trim();

        if (mode == "1")
        {
            Console.Write("Введіть текст рядка: ");
            Doc.AppendLine(Console.ReadLine() ?? string.Empty);
            Console.WriteLine("Рядок додано до документа.");
        }
        else if (mode == "2")
        {
            Console.Write("Введіть номер рядка: ");
            if (int.TryParse(Console.ReadLine(), out int lineNo))
            {
                Console.Write("Введіть новий текст: ");
                string text = Console.ReadLine() ?? string.Empty;
                Console.WriteLine(Doc.ReplaceLine(lineNo, text)
                    ? $"Рядок №{lineNo} оновлено."
                    : $"Помилка: рядок №{lineNo} не існує.");
            }
            else
            {
                Console.WriteLine("Помилка: номер рядка має бути цілим числом.");
            }
        }
        else
        {
            Console.WriteLine("Помилка: оберіть 1 або 2.");
        }
    }

    private static void HandleFindAndReplace()
    {
        Console.Write("Знайти слово або фразу: ");
        string find = Console.ReadLine() ?? string.Empty;
        Console.Write("Замінити на: ");
        string replace = Console.ReadLine() ?? string.Empty;

        int count = Doc.FindAndReplace(find, replace);
        Console.WriteLine(count > 0
            ? $"Виконано заміну в {count} рядках."
            : "Збігів не знайдено.");
    }

    private static void ShowDocumentContent()
    {
        if (Doc.Lines.Count == 0)
        {
            Console.WriteLine("(Документ порожній)");
            return;
        }

        Console.WriteLine($"\nВміст ({Doc.CurrentFileName}):");
        for (int i = 0; i < Doc.Lines.Count; i++)
        {
            Console.WriteLine($"  {i + 1,2} | {Doc.Lines[i]}");
        }
    }

    private static void ShowStatistics()
    {
        var (lines, words, chars) = Doc.GetStatistics();
        Console.WriteLine($"Статистика: рядків — {lines}, слів — {words}, символів — {chars}.");
    }

    private static void HandleSave()
    {
        Console.Write("Введіть ім'я файла (наприклад, notes.txt): ");
        string? path = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(path))
        {
            Console.WriteLine("Помилка: ім'я файла не може бути порожнім.");
            return;
        }
        Doc.SaveToFile(path);
        Console.WriteLine($"Файл '{path}' успішно збережено.");
    }

    private static void HandleOpen()
    {
        Console.Write("Введіть шлях до файла: ");
        string? path = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(path))
        {
            Console.WriteLine("Помилка: шлях до файла порожній.");
            return;
        }
        Console.WriteLine(Doc.LoadFromFile(path)
            ? $"Файл '{path}' завантажено ({Doc.Lines.Count} рядків)."
            : $"Помилка: файл '{path}' не знайдено.");
    }
}
