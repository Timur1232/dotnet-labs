namespace lab6;

public class Proffesor
{
    private Journal? journal;

    public void SubscribeOnJournal(Journal _journal) {
        if (journal is not null) {
            UnsubscribeFromJournal();
            Console.WriteLine("отписка от прошлого журнала");
        }
        _journal.OnGradeAdded   += OnAddGrade;
        _journal.OnLowGrade     += OnLowGrade;
        _journal.OnNoPresence   += OnNoPresence;
        _journal.OnPresence     += OnPresence;
        journal = _journal;
    }

    public void UnsubscribeFromJournal() {
        if (journal is null) {
            Console.WriteLine("нет журнала оценок");
            return;
        }
        journal.OnGradeAdded   -= OnAddGrade;
        journal.OnLowGrade     -= OnLowGrade;
        journal.OnNoPresence   -= OnNoPresence;
        journal.OnPresence     -= OnPresence;
        journal = null;
    }

    public void AddRandGrades() {
        if (journal is null) {
            Console.WriteLine("нет журнала оценок");
            return;
        }

        var rng = new Random();
        var subject = journal.Subjects[rng.Next(journal.Subjects.Count)];

        Console.WriteLine($"\nПростановка оценок по предмету {subject}\n");
        foreach (var student in journal.Students) {
            int mark = rng.Next(50, 100);
            var grade = new GradeRecord (
                student,
                subject,
                mark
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

        Console.WriteLine($"\nПростановка посещение по предмету {subject}\n");
        foreach (var student in journal.Students) {
            bool isPresent = rng.Next(100) <= 70;
            var presence = new PresenceRecord (
                date,
                student,
                subject,
               isPresent 
            );
            journal.CheckPresence(presence);
        }
    }

    private void OnAddGrade(GradeRecord grade) {
        Console.WriteLine($"{grade.StudentName}: {grade.Mark}");
    }

    private void OnLowGrade(GradeRecord grade, float meanMark) {
        Console.WriteLine($"-- ВНИМАНИЕ --\n  студент {grade.StudentName} имеет слишком низкую среднюю оценку по предмету {grade.Subject}: {meanMark}");
        Console.WriteLine("----");
    }

    private void OnNoPresence(PresenceRecord presence) {
        Console.WriteLine($"{presence.Date}: {presence.StudentName} не присутствовал");
    }

    private void OnPresence(PresenceRecord presence) {
        Console.WriteLine($"{presence.StudentName}: присутствовал");
    }
}
