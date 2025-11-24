// 1)Вывести в порядке возрастания на экран все целые числа от a до b,
// кратные некоторому числу c.

namespace lab1;

public class Task1
{
    public void DoThing() {
        int a = AskInt32("введите целое число a");
        int b = AskInt32("введите целое число b");
        int c = AskInt32("введите целое число кратности");

        if (a > b) {
            Console.WriteLine("a > b: a и b будут заменены местами");
            (a, b) = (b, a);
        }

        Console.WriteLine("\nчисла от a до b, кратное c:");
        for (int i = a; i <= b; i += 1) {
            if (i % c == 0) {
                Console.Write(i + " ");
            }
        }
        Console.WriteLine();
    }

    private int AskInt32(string message) {
        int ret = 0;
        bool ok = false;
        while (!ok) {
            Console.WriteLine(message);
            Console.Write("> ");
            try {
                string? input = Console.ReadLine();
                ret = Convert.ToInt32(input);
                ok = true;
            } catch (FormatException e) {
                Console.WriteLine("неправильный формат!");
                Console.WriteLine(e);
                ok = false;
            } catch (Exception e) {
                Console.WriteLine("внутренняя ошибка, попробуйте еще раз");
                Console.WriteLine(e);
                ok = false;
            }
        }
        return ret;
    }
}
