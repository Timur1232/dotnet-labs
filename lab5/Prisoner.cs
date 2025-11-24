namespace lab5;

public class Prisoner {
    public int Number { get; set; }
    public string FullName { get; set; }
    public string Crime { get; set; }

    public Prisoner(int number, string fullName, string crime) {
        Number = number;
        FullName = fullName;
        Crime = crime;
    }
}
