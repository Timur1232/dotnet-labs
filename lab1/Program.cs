using lab1;

ConsoleMenu menu = new ConsoleMenu([
    "задача 1",
    "задача 2",
    "выход",
]);

bool running = true;
while (running) {
    menu.Clear();
    menu.Update();
    if (menu.PollKey()) {
        switch (menu.Option) {
            case 0: {
                Console.WriteLine();
                Task1 t1 = new Task1();
                t1.DoThing();
                Console.WriteLine("\nнажмите любую клавишу, чтобы продолжить");
                Console.ReadKey();
                break;
            }
            case 1: {
                Console.WriteLine();
                Task2 t2 = new Task2();
                t2.DoThing();
                Console.WriteLine("\nнажмите любую клавишу, чтобы продолжить");
                Console.ReadKey();
                break;
            }
            case 2: {
                running = false;
                break;
            }
            default:
                break;
        }
    }
}
menu.Clear();
