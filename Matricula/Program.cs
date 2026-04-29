using Matricula.Models;
using MatriculaCurso = Matricula.Models.Matricula;

// Crear instancias de ejemplo
var estudiante = new Estudiante("Juan", "Pérez", "2024001", "juan@university.edu", "Ingeniería Informática");
var curso = new Curso("Programación en C#", "CS101", 5, 100);
var periodo = new PeriodoAcademico("2024-I", DateTime.Now.AddMonths(-1), DateTime.Now.AddMonths(3));

// Crear matrícula
var matricula = new MatriculaCurso(estudiante, curso, periodo);
Console.WriteLine($"Matrícula registrada para {matricula.Estudiante.Nombre}");
Console.WriteLine($"Estado: {matricula.Estado}");
Console.WriteLine($"Costo Total: S/{matricula.CostoTotal:F2}");
