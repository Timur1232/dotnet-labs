namespace lab4.ConcreteCharacter;
using lab4.Character;

public class Warrior : CharacterBase
{
    public int Armor { get; set; } = 5;

    public Warrior(string name) : base(name) {}

    public override void TakeDamage(int damage, INamed attacker) {
        int applyedDamage = damage / Armor;
        Health -= applyedDamage;
        Console.WriteLine($"warrior: персонаж {Name} получает {applyedDamage} урона от {attacker.Name}; танкует {damage - applyedDamage} урона");
    }

    public override void Heal(int amount) {
        Console.Write("warrior: ");
        base.Heal(amount);
    }

    public override void Attack(IDamageable target) {
        Console.Write("warrior: ");
        base.Attack(target);
    }
}

public class Mage : CharacterBase
{
    public int Mana { get; set; } = 100;

    public Mage(string name) : base(name) {}

    public override void Attack(IDamageable target) {
        if (Mana <= 10) {
            Console.WriteLine($"mage: персонаж {Name} имеет недостаточно маны; всего маны: {Mana}");
            return;
        }
        Mana -= 10;
        Console.WriteLine($"mage: персонаж {Name} атакует {target.Name}; осталось маны: {Mana}");
        target.TakeDamage(30 + (Level / 5), this);
    }

    public override void TakeDamage(int damage, INamed attacker) {
        Console.Write("mage: ");
        base.TakeDamage(damage, attacker);
    }

    public override void Heal(int amount) {
        Console.Write("mage: ");
        base.Heal(amount);
    }
}

public class Vampire : CharacterBase
{
    public Vampire(string name) : base(name) {}

    public override void Attack(IDamageable target) {
        Console.WriteLine($"vampire: персонаж {Name} крадет здоровье у {target.Name}");
        target.TakeDamage(25 + (Level / 5), this);
        Heal(10);
    }

    public override void TakeDamage(int damage, INamed attacker) {
        Console.Write("vampire: ");
        base.TakeDamage(damage, attacker);
    }

    public override void Heal(int amount) {
        Console.Write("vampire: ");
        base.Heal(amount);
    }
}
