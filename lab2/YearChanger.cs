// Исходные данные
// Текстовая строка, содержащая произвольный текст с датами в диапазоне
// 01.01.2015 - 01.01.2020 (не менее 3) в различных форматах (dd.MM.yyyy,
// yyyy-MM-dd, dd/MM/yyyy) и числа в диапазоне 2015-2020 (не менее 3).
//
// Задание
// Заменить в датах год на 2021, при этом одиночные числа из диапазона должны остаться без изменений.
//
// Пример данных
// abc 01.01.2015 aaa 2020 def 05.08.2017 bbb 2015 11.11.2020 fff 2017 
//
// Пример результата
// abc 01.01.2021 aaa 2020 def 05.08.2021 bbb 2015 11.11.2021 fff 2017

namespace lab2;
using System.Text.RegularExpressions;

public class YearChanger
{
    private ConsoleMenu menu = new ConsoleMenu([
        "с клавиатуры",
        "из файла",
        "назад",
    ]);

    string pattern = @"(?<=(?:\d{2}[\.\/-]){2})20(?:1[5-9]|20)|20(?:1[5-9]|20)(?=(?:[\.\/-]\d{2}){2})";

    public void Run() {
        string text = "";
        menu.Clear();
        bool running = true;
        while (running) {
            menu.Update();
            if (menu.PollKey()) {
                switch (menu.Option) {
                    case 0:
                        text = ReadFromKeyboard();
                        Console.WriteLine(text);
                        Console.WriteLine(Regex.Replace(text, pattern, "2021"));
                        Console.ReadKey();
                        break;
                    case 1:
                        text = ReadFromFile();
                        Console.WriteLine(text);
                        Console.WriteLine(Regex.Replace(text, pattern, "2021"));
                        Console.ReadKey();
                        break;
                    case 2:
                        running = false;
                        break;
                }
            }
            menu.Clear();
        }
    }

    private string ReadFromKeyboard() {
        Console.WriteLine("введите строку");
        Console.Write("> ");
        string? input = Console.ReadLine();
        if (input == null) {
            return "";
        }
        return input;
    }

    private string ReadFromFile() {
        Console.WriteLine("введите путь");
        Console.Write("> ");
        string? path = Console.ReadLine();
        if (path == null) {
            return "";
        }

        string text = "";
        StreamReader file = new StreamReader(path);
        string? line = file.ReadLine();
        while (line != null) {
            text += line + '\n';
            line = file.ReadLine();
        }

        return text;
    }
}
