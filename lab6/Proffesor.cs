namespace lab6;

public class Proffesor
{
    public string Name { get; set; } = "";
    private Journal? journal;

    public void SubscribeOnJournal(Journal _journal) {
        if (journal is not null) {
            UnsubscribeFromJournal();
            Console.WriteLine("отписка от прошлого журнала");
        }
        _journal.OnGradeAdded += OnGradeAdded;
        _journal.OnLowGrade   += OnLowGrade;
        _journal.OnPresence   += OnPresence;
        _journal.OnNoPresence += OnNoPresence;
        journal = _journal;
    }

    public void UnsubscribeFromJournal() {
        if (journal is null) {
            Console.WriteLine("нет журнала оценок");
            return;
        }
        journal.OnGradeAdded -= OnGradeAdded;
        journal.OnLowGrade   -= OnLowGrade;
        journal.OnPresence   -= OnPresence;
        journal.OnNoPresence -= OnNoPresence;
        journal = null;
    }

    public void AddRandGrades() {
        if (journal is null) {
            Console.WriteLine("нет журнала оценок");
            return;
        }

        var rng = new Random();
        var subject = journal.Subjects[rng.Next(journal.Subjects.Count)];

        foreach (var student in journal.Students) {
            var grade = new GradeRecord (
                student,
                subject,
                rng.Next(50, 100)
            );
            journal.AddGrade(grade);
        }
    }

    public void CheckRandPresence() {
        if (journal is null) {
            Console.WriteLine("нет журнала оценок");
            return;
        }

        var rng = new Random();
        var date = new DateTime(
            2025,
            rng.Next(1, 12),
            rng.Next(1, 30),
            rng.Next(0, 23),
            rng.Next(0, 59),
            rng.Next(0, 59)
        );

        var subject = journal.Subjects[rng.Next(journal.Subjects.Count)];

        foreach (var student in journal.Students) {
            var presence = new PresenceRecord (
                date,
                student,
                subject,
                rng.Next(100) <= 60
            );
            journal.CheckPresence(presence);
        }
    }

    private void OnGradeAdded(GradeRecord grade) {
        Console.WriteLine($"студент {grade.StudentName} получил оценку {grade.Mark} по предмету {grade.Subject}");
    }

    private void OnLowGrade(GradeRecord grade, float meanMark) {
        Console.WriteLine($"-- ВНИМАНИЕ --\n  студент {grade.StudentName} имеет слишком низкую среднюю оценку по предмету {grade.Subject}: {meanMark}");
    }

    private void OnPresence(PresenceRecord presence) {
        Console.WriteLine($"{presence.Date}: студент {presence.StudentName} присутствовал на предмете {presence.Subject}");
    }

    private void OnNoPresence(PresenceRecord presence) {
        Console.WriteLine($"{presence.Date}: студент {presence.StudentName} не присутствовал на предмете {presence.Subject}");
    }
}
