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

// Estudiante
public class Datos
{
    public string n; // nombre
    public string a; // apellido
    public int e; // edad
    public int ci; // cedula
    public List<int> nts = new List<int>(); // notas
    public int f = 0; // faltas
    public bool act = true; // activo
    public string t; // tipo: "g" graduado, "r" regular, "c" condicional

    // Constructor por defecto
    public Datos()
    {
    }

    // Constructor con parametros
    public Datos(string n, string a, int e, int ci)
    {
        this.n = n;
        this.a = a;
        this.e = e;
        this.ci = ci;
        this.t = "r";
    }
}

public class Manager
{
    public List<Datos> lst = new List<Datos>();
    public static int MAX = 12; // maximo de notas

    // Este metodo procesa todo
    public string Procesar(Datos d, int op, int val, bool flag)
    {
        string res = "";

        if (d != null)
        {
            if (op == 1) // agregar nota
            {
                if (d.nts.Count < MAX)
                {
                    if (val >= 1 && val <= 12)
                    {
                        d.nts.Add(val);
                        // Actualizar tipo
                        int sum = 0;
                        for (int i = 0; i < d.nts.Count; i++)
                        {
                            sum = sum + d.nts[i];
                        }
                        double prom = (double)sum / d.nts.Count;
                        if (prom >= 9)
                        {
                            d.t = "g";
                        }
                        else if (prom >= 6)
                        {
                            d.t = "r";
                        }
                        else if (prom >= 3)
                        {
                            d.t = "c";
                        }
                        else
                        {
                            d.t = "c";
                            if (flag == true)
                            {
                                d.act = false;
                                res = "ADVERTENCIA: Estudiante desactivado por bajo rendimiento";
                            }
                        }
                        res = "Nota agregada. Promedio: " + prom.ToString("F2");
                    }
                    else
                    {
                        res = "ERROR";
                    }
                }
                else
                {
                    res = "ERROR";
                }
            }
            else if (op == 2) // registrar falta
            {
                d.f = d.f + val;
                // chequear si tiene muchas faltas
                if (d.f > 15)
                {
                    d.act = false;
                    d.t = "c";
                    res = "Estudiante pierde curso por faltas";
                }
                else if (d.f > 10)
                {
                    res = "ADVERTENCIA: " + d.f.ToString() + " faltas. Maximo 15.";
                }
                else
                {
                    res = "Faltas registradas: " + d.f.ToString();
                }
            }
            else if (op == 3) // calcular promedio
            {
                if (d.nts.Count > 0)
                {
                    int sum = 0;
                    for (int i = 0; i < d.nts.Count; i++)
                    {
                        sum = sum + d.nts[i];
                    }
                    double prom = (double)sum / d.nts.Count;
                    res = d.n + " " + d.a + ": Promedio = " + prom.ToString("F2");
                    if (flag)
                    {
                        // agregar detalle
                        res = res + " | Notas: ";
                        for (int j = 0; j < d.nts.Count; j++)
                        {
                            res = res + d.nts[j].ToString();
                            if (j < d.nts.Count - 1) res = res + ", ";
                        }
                        res = res + " | Tipo: " + (d.t == "g" ? "Graduado" : d.t == "r" ? "Regular" : "Condicional");
                        res = res + " | Faltas: " + d.f.ToString();
                        res = res + " | Estado: " + (d.act ? "Activo" : "Inactivo");
                    }
                }
                else
                {
                    res = "Sin notas";
                }
            }
            else if (op == 4) // generar reporte
            {
                res = "=== REPORTE ===\n";
                res = res + "Nombre: " + d.n + " " + d.a + "\n";
                res = res + "Cedula: " + d.ci.ToString() + "\n";
                res = res + "Edad: " + d.e.ToString() + "\n";
                if (d.nts.Count > 0)
                {
                    int sum = 0;
                    for (int i = 0; i < d.nts.Count; i++)
                    {
                        sum = sum + d.nts[i];
                    }
                    double prom = (double)sum / d.nts.Count;
                    int max = d.nts[0];
                    int min = d.nts[0];
                    for (int i = 1; i < d.nts.Count; i++)
                    {
                        if (d.nts[i] > max) max = d.nts[i];
                        if (d.nts[i] < min) min = d.nts[i];
                    }
                    res = res + "Promedio: " + prom.ToString("F2") + "\n";
                    res = res + "Nota mas alta: " + max.ToString() + "\n";
                    res = res + "Nota mas baja: " + min.ToString() + "\n";
                    res = res + "Cantidad de notas: " + d.nts.Count.ToString() + "\n";
                    // ver si aprueba
                    if (prom >= 6 && d.f <= 15 && d.act)
                    {
                        res = res + "RESULTADO: APRUEBA\n";
                    }
                    else
                    {
                        res = res + "RESULTADO: NO APRUEBA\n";
                        if (prom < 6) res = res + "  -> Promedio insuficiente\n";
                        if (d.f > 15) res = res + "  -> Exceso de faltas\n";
                        if (!d.act) res = res + "  -> Estudiante inactivo\n";
                    }
                }
                else
                {
                    res = res + "Sin notas registradas\n";
                }
                res = res + "===============\n";
            }
            // op == 5 estaba aca pero lo saque
            // else if (op == 5) // exportar
            // {
            //     // TODO: implementar exportacion a CSV
            //     res = "No implementado";
            // }
            else
            {
                res = "Operacion no valida";
            }
        }
        else
        {
            res = "Error: datos nulos";
        }

        return res;
    }

    // buscar
    public Datos b(int ci)
    {
        Datos ret = null;
        for (int i = 0; i < lst.Count; i++)
        {
            if (lst[i].ci == ci)
            {
                ret = lst[i];
            }
        }
        return ret;
    }

    // Imprimir todos los datos de todos los estudiantes
    public void ImprimirTodosLosDatosCompletos()
    {
        Console.WriteLine("============================================");
        Console.WriteLine("       LISTADO COMPLETO DE ESTUDIANTES      ");
        Console.WriteLine("============================================");
        for (int i = 0; i < lst.Count; i++)
        {
            Console.Write((i + 1).ToString() + ". ");
            Console.Write(lst[i].n + " " + lst[i].a);
            Console.Write(" (CI: " + lst[i].ci.ToString() + ")");
            Console.Write(" - " + (lst[i].act ? "Activo" : "Inactivo"));
            Console.Write(" - Tipo: " + (lst[i].t == "g" ? "Graduado" : lst[i].t == "r" ? "Regular" : "Condicional"));
            if (lst[i].nts.Count > 0)
            {
                int s = 0;
                for (int j = 0; j < lst[i].nts.Count; j++) s += lst[i].nts[j];
                Console.Write(" - Prom: " + ((double)s / lst[i].nts.Count).ToString("F2"));
            }
            Console.Write(" - Faltas: " + lst[i].f.ToString());
            Console.WriteLine();
        }
        Console.WriteLine("============================================");
        Console.WriteLine("Total: " + lst.Count.ToString() + " estudiantes");
        Console.WriteLine("============================================");
    }

    // Funcion para obtener estadisticas generales del curso
    public void Stats()
    {
        int ta = 0; int ti = 0; int tg = 0; int tr = 0; int tc = 0;
        double sumaPromedios = 0; int conNotas = 0;
        int totalFaltas = 0;

        for (int i = 0; i < lst.Count; i++)
        {
            if (lst[i].act) ta++; else ti++;
            if (lst[i].t == "g") tg++;
            else if (lst[i].t == "r") tr++;
            else tc++;

            if (lst[i].nts.Count > 0)
            {
                int s = 0;
                for (int j = 0; j < lst[i].nts.Count; j++) s += lst[i].nts[j];
                sumaPromedios += (double)s / lst[i].nts.Count;
                conNotas++;
            }
            totalFaltas += lst[i].f;
        }

        Console.WriteLine("\n--- ESTADISTICAS DEL CURSO ---");
        Console.WriteLine("Activos: " + ta + " | Inactivos: " + ti);
        Console.WriteLine("Graduados: " + tg + " | Regulares: " + tr + " | Condicionales: " + tc);
        if (conNotas > 0)
            Console.WriteLine("Promedio general: " + (sumaPromedios / conNotas).ToString("F2"));
        Console.WriteLine("Total faltas acumuladas: " + totalFaltas);
        Console.WriteLine("------------------------------\n");
    }

    // ordenar por promedio (burbuja)
    public void Ord()
    {
        for (int i = 0; i < lst.Count - 1; i++)
        {
            for (int j = 0; j < lst.Count - i - 1; j++)
            {
                double p1 = 0, p2 = 0;
                if (lst[j].nts.Count > 0)
                {
                    int s = 0;
                    for (int k = 0; k < lst[j].nts.Count; k++) s += lst[j].nts[k];
                    p1 = (double)s / lst[j].nts.Count;
                }
                if (lst[j + 1].nts.Count > 0)
                {
                    int s = 0;
                    for (int k = 0; k < lst[j + 1].nts.Count; k++) s += lst[j + 1].nts[k];
                    p2 = (double)s / lst[j + 1].nts.Count;
                }
                if (p1 < p2)
                {
                    Datos tmp = lst[j];
                    lst[j] = lst[j + 1];
                    lst[j + 1] = tmp;
                }
            }
        }
    }
}

class Program
{
    static Manager m = new Manager();

    // main
    static void Main(string[] args)
    {
        bool x = true;
        while (x)
        {
            Console.WriteLine("\n===== SISTEMA DE GESTION =====");
            Console.WriteLine("1. Agregar estudiante");
            Console.WriteLine("2. Agregar nota");
            Console.WriteLine("3. Registrar faltas");
            Console.WriteLine("4. Ver promedio");
            Console.WriteLine("5. Ver reporte");
            Console.WriteLine("6. Listar estudiantes");
            Console.WriteLine("7. Estadisticas");
            Console.WriteLine("8. Ranking");
            Console.WriteLine("0. Salir");
            Console.Write("Opcion: ");

            string inp = Console.ReadLine();
            int opc;
            try { opc = int.Parse(inp); } catch { opc = -1; }

            if (opc == 1)
            {
                try
                {
                    Console.Write("Nombre: ");
                    string n = Console.ReadLine();
                    Console.Write("Apellido: ");
                    string a = Console.ReadLine();
                    Console.Write("Edad: ");
                    int e = int.Parse(Console.ReadLine());
                    Console.Write("Cedula: ");
                    int ci = int.Parse(Console.ReadLine());

                    // Validar
                    if (n == "" || n == null) { Console.WriteLine("Error nombre"); continue; }
                    if (a == "" || a == null) { Console.WriteLine("Error apellido"); continue; }
                    if (e < 18 || e > 99) { Console.WriteLine("Error edad"); continue; }

                    // ver si ya existe
                    bool existe = false;
                    for (int i = 0; i < m.lst.Count; i++)
                    {
                        if (m.lst[i].ci == ci) existe = true;
                    }
                    if (existe)
                    {
                        Console.WriteLine("Ya existe un estudiante con esa cedula.");
                        continue;
                    }

                    Datos d = new Datos(n, a, e, ci);
                    m.lst.Add(d);
                    Console.WriteLine("Estudiante agregado exitosamente.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
            else if (opc == 2)
            {
                try
                {
                    Console.Write("Cedula del estudiante: ");
                    int ci = int.Parse(Console.ReadLine());
                    Datos d = m.b(ci);
                    if (d != null)
                    {
                        Console.Write("Nota (1-12): ");
                        int nota = int.Parse(Console.ReadLine());
                        string r = m.Procesar(d, 1, nota, true);
                        Console.WriteLine(r);
                    }
                    else
                    {
                        Console.WriteLine("Estudiante no encontrado.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
            else if (opc == 3)
            {
                try
                {
                    Console.Write("Cedula del estudiante: ");
                    int ci = int.Parse(Console.ReadLine());
                    Datos d = m.b(ci);
                    if (d != null)
                    {
                        Console.Write("Cantidad de faltas: ");
                        int f = int.Parse(Console.ReadLine());
                        string r = m.Procesar(d, 2, f, false);
                        Console.WriteLine(r);
                    }
                    else
                    {
                        Console.WriteLine("Estudiante no encontrado.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
            else if (opc == 4)
            {
                try
                {
                    Console.Write("Cedula del estudiante: ");
                    int ci = int.Parse(Console.ReadLine());
                    Datos d = m.b(ci);
                    if (d != null)
                    {
                        Console.Write("Ver detalle? (s/n): ");
                        string det = Console.ReadLine();
                        string r = m.Procesar(d, 3, 0, det == "s");
                        Console.WriteLine(r);
                    }
                    else
                    {
                        Console.WriteLine("Estudiante no encontrado.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
            else if (opc == 5)
            {
                try
                {
                    Console.Write("Cedula del estudiante: ");
                    int ci = int.Parse(Console.ReadLine());
                    Datos d = m.b(ci);
                    if (d != null)
                    {
                        string r = m.Procesar(d, 4, 0, false);
                        Console.WriteLine(r);
                    }
                    else
                    {
                        Console.WriteLine("Estudiante no encontrado.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
            else if (opc == 6)
            {
                m.ImprimirTodosLosDatosCompletos();
            }
            else if (opc == 7)
            {
                m.Stats();
            }
            else if (opc == 8)
            {
                m.Ord();
                Console.WriteLine("Ranking ordenado por promedio:");
                m.ImprimirTodosLosDatosCompletos();
            }
            else if (opc == 0)
            {
                x = false;
                Console.WriteLine("Chau!");
            }
            else
            {
                Console.WriteLine("Opcion invalida.");
            }
        }
    }
}
}
