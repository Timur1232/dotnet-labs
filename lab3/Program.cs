using lab3;
using Utils;

ConsoleMenu menu = new ConsoleMenu([
    "создать",
    "инфо",
    "очистить",
    "выход",
]);

string[] names = [
    "Артем",
    "Ева",
    "Роман",
    "Полина",
    "Игорь",
    "Вероника",
    "Денис",
    "Алиса",
    "Марк",
    "София",
];

string[] surnames = [
    "Белов",
    "Воронцова",
    "Тимофеев",
    "Ковалева",
    "Орлов",
    "Соколова",
    "Мельников",
    "Захарова",
    "Козлов",
    "Новикова",
];

Random rnd = new Random();
List<Senior> seniors = new List<Senior>();

bool running = true;
while (running) {
    menu.Clear();
    menu.Update();
    Console.WriteLine($"\nэлементов в списке: {seniors.Count}");
    if (menu.PollKey()) {
        switch (menu.Option) {
            case 0:
                seniors.Add(new Senior(
                    names[rnd.Next(names.Length)],
                    surnames[rnd.Next(surnames.Length)],
                    rnd.Next(60, 80),
                    rnd.Next(0, 50)
                ));
                break;
            case 1:
                Console.WriteLine();
                foreach (Senior s in seniors) {
                    s.PrintInformation();
                    Console.WriteLine();
                }
                Console.WriteLine("Нажмите любую кнопку...");
                Console.ReadKey();
                break;
            case 2:
                seniors.Clear();
                break;
            case 3:
                running = false;
                break;
        }
    }
}
menu.Clear();
