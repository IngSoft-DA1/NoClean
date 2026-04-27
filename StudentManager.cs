namespace NoClean;

public class StudentManager
    {
        private const int MaxGrades = 12;
        public List<Student> Students { get; } = new();

        public Student FindById(int id) =>
            Students.FirstOrDefault(s => s.Id == id);

        public string AddGrade(Student student, int grade, bool strict)
        {
            if (grade < 1 || grade > 12)
                return "Nota inválida";

            if (student.Grades.Count >= MaxGrades)
                return "Máximo de notas alcanzado";

            student.AddGrade(grade, strict);

            return $"Nota agregada. Promedio: {student.Average:F2}";
        }

        public string RegisterAbsences(Student student, int absences)
        {
            student.RegisterAbsences(absences);

            if (!student.IsActive)
                return "Estudiante pierde curso por faltas";

            if (student.Absences > 10)
                return $"ADVERTENCIA: {student.Absences} faltas (máx. 15)";

            return $"Faltas registradas: {student.Absences}";
        }

        public string GetAverageReport(Student student, bool detailed)
        {
            if (!student.Grades.Any())
                return "Sin notas";

            string result =
                $"{student.FirstName} {student.LastName}: Promedio = {student.Average:F2}";

            if (detailed)
            {
                result +=
                    $"\nNotas: {string.Join(", ", student.Grades)}" +
                    $"\nTipo: {student.Type}" +
                    $"\nFaltas: {student.Absences}" +
                    $"\nEstado: {(student.IsActive ? "Activo" : "Inactivo")}";
            }

            return result;
        }

        public string GenerateReport(Student student)
        {
            var report = $"=== REPORTE ===\n" +
                         $"Nombre: {student.FirstName} {student.LastName}\n" +
                         $"Cédula: {student.Id}\n" +
                         $"Edad: {student.Age}\n";

            if (!student.Grades.Any())
                return report + "Sin notas registradas\n================";

            report +=
                $"Promedio: {student.Average:F2}\n" +
                $"Nota más alta: {student.Grades.Max()}\n" +
                $"Nota más baja: {student.Grades.Min()}\n" +
                $"Cantidad de notas: {student.Grades.Count}\n";

            bool passed =
                student.Average >= 6 &&
                student.Absences <= 15 &&
                student.IsActive;

            report += passed
                ? "RESULTADO: APRUEBA\n"
                : "RESULTADO: NO APRUEBA\n";

            return report + "================";
        }

        public void SortByAverageDesc() =>
            Students.Sort((a, b) => b.Average.CompareTo(a.Average));
    }