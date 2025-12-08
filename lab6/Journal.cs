namespace lab6;

public record GradeRecord(string StudentName, string Subject, int Mark);
public record PresenceRecord(DateTime Date, string StudentName, string Subject, bool Presence);

public delegate void GradeAdded(GradeRecord grade);
public delegate void GradeWithMean(GradeRecord grade, float meanMark);
public delegate void PresenceChecked(PresenceRecord presence);

public class Journal
{
    List<string> students = new List<string>();
    List<string> subjects = new List<string>();
    public List<string> Students { get => students; }
    public List<string> Subjects { get => subjects; }

    List<GradeRecord> grades = new List<GradeRecord>();
    List<PresenceRecord> attendings = new List<PresenceRecord>();
    public List<GradeRecord> Grades { get => grades; }
    public List<PresenceRecord> Attendings { get => attendings; }

    public event GradeAdded? OnGradeAdded;
    public event GradeWithMean? OnLowGrade;

    public event PresenceChecked? OnPresence;
    public event PresenceChecked? OnNoPresence;

    public void AddGrade(GradeRecord grade) {
        if (!CheckStudent(grade.StudentName) && !CheckSubject(grade.Subject)) {
            return;
        }

        grades.Add(grade);

        OnGradeAdded?.Invoke(grade);
        float meanMark = 0.0f;
        if (OnLowGrade != null && (meanMark = CalcMeanGrade(grade.StudentName, grade.Subject)) < 60.0f) {
            OnLowGrade.Invoke(grade, meanMark);
        }
    }

    public void CheckPresence(PresenceRecord presence) {
        if (!CheckStudent(presence.StudentName) && !CheckSubject(presence.Subject)) {
            return;
        }

        attendings.Add(presence);

        if (presence.Presence) {
            OnPresence?.Invoke(presence);
        } else {
            OnNoPresence?.Invoke(presence);
        }
    }

    public float CalcMeanGrade(string studentName, string subject) {
        if (!CheckStudent(studentName) && !CheckSubject(subject)) {
            return 0.0f;
        }

        return grades
            .Where(g => g.StudentName == studentName && g.Subject == subject)
            .Sum(g => g.Mark);
    }

    private bool CheckStudent(string studentName) {
        if (!students.Contains(studentName)) {
            Console.WriteLine($"студента {studentName} нет в журнале");
            return false;
        }
        return true;
    }

    private bool CheckSubject(string subject) {
        if (!subjects.Contains(subject)) {
            Console.WriteLine($"студента {subject} нет в журнале");
            return false;
        }
        return true;
    }
}
