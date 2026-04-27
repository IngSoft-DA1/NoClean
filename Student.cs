namespace NoClean;

public class Student
{
    public string FirstName { get; }
    public string LastName { get; }
    public int Age { get; }
    public int Id { get; }

    public List<int> Grades { get; } = new();
    public int Absences { get; private set; }
    public bool IsActive { get; private set; } = true;
    public StudentType Type { get; private set; } = StudentType.Regular;

    public Student(string firstName, string lastName, int age, int id)
    {
        FirstName = firstName;
        LastName = lastName;
        Age = age;
        Id = id;
    }

    public double Average =>
        Grades.Count == 0 ? 0 : Grades.Average();

    public void AddGrade(int grade, bool deactivateOnFail)
    {
        Grades.Add(grade);
        UpdateStatus(deactivateOnFail);
    }

    public void RegisterAbsences(int amount)
    {
        Absences += amount;

        if (Absences > 15)
        {
            IsActive = false;
            Type = StudentType.Conditional;
        }
    }

    private void UpdateStatus(bool deactivateOnFail)
    {
        if (Average >= 9)
            Type = StudentType.Graduated;
        else if (Average >= 6)
            Type = StudentType.Regular;
        else
            Type = StudentType.Conditional;

        if (Average < 3 && deactivateOnFail)
            IsActive = false;
    }
}