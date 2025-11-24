namespace lab4.Character;

// Разработать интерфейс игрового персонажа, который должен содержать в себе
// уровень физических данных(здоровье, характеристики) и возможность получения
// урона от других персонажей и нанесения его другим.

public interface INamed
{
    string Name { get; }
}

public interface IDamageable : INamed
{
    int Health { get; set; }
    bool IsAlive { get; set; }

    void TakeDamage(int damage, INamed attacker);
    void Heal(int amount);
}

public interface IAttacker : INamed
{
    void Attack(IDamageable target);
}

public abstract class CharacterBase : IDamageable, IAttacker
{
    public string Name { get; }
    public int Level { get; set; } = 1;
    public int Experience { get; set; } = 0;

    public int Health { get; set; } = 100;
    public int MaxHealth { get; set; } = 100;
    public bool IsAlive { get; set; } = true;

    public CharacterBase(string name = "ноунэйм") {
        Name = name;
    }

    public void Die() {
        IsAlive = false;
        Health = 0;
        Console.WriteLine($"base: персонаж {Name} умер насмерть");
    }

    public virtual void TakeDamage(int damage, INamed attacker) {
        Health -= damage;
        Console.WriteLine($"base: персонаж {Name} получает {damage} урона от {attacker.Name}");
        if (Health <= 0) {
            Die();
        }
    }

    public virtual void Heal(int amount) {
        if (Health == MaxHealth) {
            Console.WriteLine($"base: персонаж {Name} имеет полное здоровье");
            return;
        }
        int healed = MaxHealth - Health >= amount ? amount : MaxHealth - Health;
        Health += healed;
        Console.WriteLine($"base: персонаж {Name} лечит {healed} здоровья");
    }

    public virtual void Attack(IDamageable target) {
        Console.WriteLine($"base: персонаж {Name} атакует {target.Name}");
        target.TakeDamage(10 + (Level / 5), this);
    }
}
