using lab4.Character;
using lab4.ConcreteCharacter;

CharacterBase[] characters = {
    new Warrior("Саня"),
    new Mage("Глеб"),
    new Vampire("Олег"),
};

var rand = new Random();

Console.WriteLine("Саня: warrior");
Console.WriteLine("Глеб: mage");
Console.WriteLine("Олег: vampire");

int turn = 1;
while (EveryoneIsAlive(characters)) {
    Console.WriteLine();
    Console.WriteLine($"{turn}-й ход");
    int attacker = rand.Next(characters.Length);
    int target = rand.Next(characters.Length);
    while (target == attacker) {
        target = rand.Next(characters.Length);
    }
    characters[attacker].Attack(characters[target]);
    turn += 1;
}



bool EveryoneIsAlive(CharacterBase[] characters) {
    foreach (var character in characters) {
        if (!character.IsAlive) {
            return false;
        }
    }
    return true;
}
