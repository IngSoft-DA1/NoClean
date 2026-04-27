// =============================================
// Sistema de Gestion de Estudiantes v2.3
// Autor: jperez
// Fecha: 15/03/2026
// Modificado: 18/03/2026 - se agrego lo de las faltas
// Modificado: 20/03/2026 - arregle un bug
// Modificado: 01/04/2026 - cambié el menu
// =============================================

using System;
using System.Collections.Generic;
using System.Linq;

namespace NoClean
{
    class Program
{
    static readonly StudentManager Manager = new();

    static void Main()
    {
        while (true)
        {
            PrintMenu();
            if (!int.TryParse(Console.ReadLine(), out int option))
                continue;

            if (option == 0) break;

            HandleOption(option);
        }
    }

    static void PrintMenu()
    {
        Console.WriteLine("\n=== SISTEMA DE GESTIÓN ===");
        Console.WriteLine("1. Agregar estudiante");
        Console.WriteLine("2. Agregar nota");
        Console.WriteLine("3. Registrar faltas");
        Console.WriteLine("4. Ver promedio");
        Console.WriteLine("5. Ver reporte");
        Console.WriteLine("6. Ranking");
        Console.WriteLine("0. Salir");
        Console.Write("Opción: ");
    }

    static void HandleOption(int option)
    {
        try
        {
            Console.Write("Cédula: ");
            int id = int.Parse(Console.ReadLine());
            var student = Manager.FindById(id);

            if (option == 1)
            {
                Console.Write("Nombre: ");
                string name = Console.ReadLine();
                Console.Write("Apellido: ");
                string last = Console.ReadLine();
                Console.Write("Edad: ");
                int age = int.Parse(Console.ReadLine());

                Manager.Students.Add(new Student(name, last, age, id));
                Console.WriteLine("Estudiante agregado.");
                return;
            }

            if (student == null)
            {
                Console.WriteLine("Estudiante no encontrado.");
                return;
            }

            switch (option)
            {
                case 2:
                    Console.Write("Nota (1-12): ");
                    Console.WriteLine(
                        Manager.AddGrade(student, int.Parse(Console.ReadLine()), true));
                    break;

                case 3:
                    Console.Write("Faltas: ");
                    Console.WriteLine(
                        Manager.RegisterAbsences(student, int.Parse(Console.ReadLine())));
                    break;

                case 4:
                    Console.Write("Detalle (s/n): ");
                    Console.WriteLine(
                        Manager.GetAverageReport(student, Console.ReadLine() == "s"));
                    break;

                case 5:
                    Console.WriteLine(Manager.GenerateReport(student));
                    break;

                case 6:
                    Manager.SortByAverageDesc();
                    Manager.Students.ForEach(s =>
                        Console.WriteLine($"{s.FirstName} {s.LastName} - {s.Average:F2}"));
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

    }

