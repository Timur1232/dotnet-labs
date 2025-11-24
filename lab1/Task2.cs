// 2)Ввести текст с клавиатуры. Найти самое длинное слово и вывести его
// и количество его букв.

namespace lab1;

public class Task2
{
    public void DoThing() {
        Console.WriteLine("введите текст:");
        string? text = Console.ReadLine();

        if (text == null) {
            return;
        }

        string[] words = text.Split(' ');
        string? longestWord = words.MaxBy(word => word.Length);
        if (longestWord == null) {
            return;
        }

        Console.WriteLine("\nсамое длинное слово в последовательности:");
        Console.WriteLine(longestWord);
        Console.WriteLine("длина: " + longestWord.Length);
    }
}
