using lab5;
const string ANTI_GOVERNMENT_CRIME = "Антиправительственное";

var fios = File.ReadAllLines("fios.txt");
var crimes = File.ReadAllLines("crimes.txt");

var prisoners = GeneratePrisoners(fios, crimes, 0.2, 20);


PrintPrisoners(prisoners, "Заключенные");

var amnistied = from p in prisoners
                where p.Crime == ANTI_GOVERNMENT_CRIME
                select p;

var stillInPrison = from p in prisoners
                    where p.Crime != ANTI_GOVERNMENT_CRIME
                    select p;

PrintPrisoners(amnistied, "Амнистированные");

PrintPrisoners(stillInPrison, "Остаются в тюрьме");

PrintGloryToArstozka();

List<Prisoner> GeneratePrisoners(string[] fios, string[] crimes, double antigovChance, int count = 100) {
    var prisoners = new List<Prisoner>();
    var r = new Random();
    int number = 1;

    for (int i = 0; i < count; i += 1) {
        string fio = fios[r.Next(fios.Length - 1)];

        string crime;
        double chance = r.NextDouble();
        if (chance <= antigovChance) {
            crime = ANTI_GOVERNMENT_CRIME;
        } else {
            crime = crimes[r.Next(crimes.Length - 1)];
        }

        prisoners.Add(new Prisoner(number, fio, crime));
        number += 1;
    }

    return prisoners;
}

void PrintPrisoners(IEnumerable<Prisoner> prisoners, string title) {
    Console.WriteLine($"\n=================[{title}]=================\n");
    foreach (var p in prisoners) {
        Console.WriteLine($"№{p.Number,-4} ФИО:          {p.FullName}");
        Console.WriteLine($"      Преступление: {p.Crime}\n");
    }
}

void PrintGloryToArstozka() {
    const string text = @"░█▀▀░█░░░█▀█░█▀▄░█░█░░░▀█▀░█▀█░░░█▀█░█▀▄░█▀▀░▀█▀░█▀█░▀█▀░▀▀█░█░█░█▀█
░█░█░█░░░█░█░█▀▄░░█░░░░░█░░█░█░░░█▀█░█▀▄░▀▀█░░█░░█░█░░█░░▄▀░░█▀▄░█▀█
░▀▀▀░▀▀▀░▀▀▀░▀░▀░░▀░░░░░▀░░▀▀▀░░░▀░▀░▀░▀░▀▀▀░░▀░░▀▀▀░░▀░░▀▀▀░▀░▀░▀░▀";

    Console.WriteLine(text);
}
