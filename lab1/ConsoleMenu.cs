namespace lab1;

public class ConsoleMenu
{
    public int Option { private set; get; }
    public string[] MenuOptions { get; }

    public ConsoleMenu(string[] menuOptions) {
        MenuOptions = menuOptions;
    }

    public void Clear() {
        Console.Clear();
    }

    public void Update() {
        for (int i = 0; i < 3; i += 1) {
            if (i == Option) {
                Console.WriteLine("> " + MenuOptions[i]);
            } else {
                Console.WriteLine("  " + MenuOptions[i]);
            }
        }
    }

    public bool PollKey() {
        var key = Console.ReadKey();
        switch (key.Key) {
            case ConsoleKey.Enter: {
                return true;
            }
            case ConsoleKey.DownArrow:
            case ConsoleKey.J: {
                Option += 1;
                if (Option > 2) {
                    Option = 2;
                }
                break;
            }
            case ConsoleKey.UpArrow:
            case ConsoleKey.K: {
                Option -= 1;
                if (Option < 0) {
                    Option = 0;
                }
                break;
            }
            default:
                break;
        }
        return false;
    }
}
