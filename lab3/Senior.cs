namespace lab3;

public class Senior
{
    private string name;
    private string surname;
    private int age;
    private int workExperience;

    public Senior(string _name, string _surname, int _age, int _workExperience) {
        name = _name;
        surname = _surname;
        age = _age;
        workExperience = _workExperience;
    }

    private void PrintPension() {
        float pension = workExperience * 0.05f + age * 0.01f;
        Console.WriteLine($"ваша пенсия: {pension} р.");
    }

    public void PrintInformation() {
        Console.WriteLine($"имя: {name}");
        Console.WriteLine($"фамилия: {surname}");
        Console.WriteLine($"возраст: {age}");
        Console.WriteLine($"стаж работы: {workExperience}");
        PrintPension();
    }
}
