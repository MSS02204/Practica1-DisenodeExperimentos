using Matricula.Models;
using MatriculaCurso = Matricula.Models.Matricula;

namespace Matricula.Tests;

public class MatriculaTests
{
    private Estudiante _estudiante;
    private PeriodoAcademico _periodo;

    [SetUp]
    public void Setup()
    {
        // Inicialización común para todas las pruebas
        _estudiante = new Estudiante("Carlos", "González", "2024001", "carlos@university.edu", "Ingeniería Informática");
        _periodo = new PeriodoAcademico("2024-I", DateTime.Now.AddMonths(-1), DateTime.Now.AddMonths(3));
    }

    /// <summary>
    /// PRUEBA UNITARIA 1: Validar que el costo se calcula correctamente sin descuento (menos de 5 créditos)
    /// </summary>
    [Test]
    public void CalcularCostoSinDescuento_CursoMenorDe5Creditos()
    {
        // Arrange: Crear un curso con 3 créditos (menor a 5)
        var curso = new Curso("Introducción a Programación", "CS101", 3, 100.0);
        
        // Act: Crear una matrícula con el curso
        var matricula = new MatriculaCurso(_estudiante, curso, _periodo);
        
        // Assert: Verificar que el costo total es 3 * 100 = 300 (sin descuento)
        double costoEsperado = 3 * 100.0;
        Assert.That(matricula.CostoTotal, Is.EqualTo(costoEsperado));
    }

    /// <summary>
    /// PRUEBA UNITARIA 2: Validar que el descuento del 5% se aplica correctamente (>= 5 créditos)
    /// </summary>
    [Test]
    public void CalcularCostoConDescuento_CursoIgualOSuperiorA5Creditos()
    {
        // Arrange: Crear un curso con 5 créditos (aplicable descuento)
        var curso = new Curso("Bases de Datos Avanzadas", "CS301", 5, 100.0);
        
        // Act: Crear una matrícula con el curso
        var matricula = new MatriculaCurso(_estudiante, curso, _periodo);
        
        // Assert: Verificar que el costo total es (5 * 100) * 0.95 = 475 (con 5% descuento)
        double costoEsperado = (5 * 100.0) * 0.95;
        Assert.That(matricula.CostoTotal, Is.EqualTo(costoEsperado));
    }

    /// <summary>
    /// PRUEBA UNITARIA 3: Validar que el retiro se permite solo dentro de los primeros 7 días
    /// </summary>
    [Test]
    public void RetirarCurso_DentroDeLosPrimeros7Dias_DebeSerExitoso()
    {
        // Arrange: Crear una matrícula
        var curso = new Curso("Programación en C#", "CS201", 4, 100.0);
        var matricula = new MatriculaCurso(_estudiante, curso, _periodo);
        
        // Act: Intentar retirar el curso dentro de 5 días (dentro del plazo permitido)
        DateTime fechaRetiro = matricula.FechaMatricula.AddDays(5);
        bool resultado = matricula.RetirarCurso(fechaRetiro);
        
        // Assert: Verificar que el retiro fue exitoso y el estado cambió a "Retirada"
        Assert.That(resultado, Is.True);
        Assert.That(matricula.Estado, Is.EqualTo("Retirada"));
    }

    /// <summary>
    /// PRUEBA INTEGRAL: Flujo completo de matrícula, retiro dentro de plazo y validación de devolución
    /// </summary>
    [Test]
    public void FlujoCompletoDeCurso_MatriculaRetiroYDevolucion()
    {
        // Arrange: Crear estudiante, curso y período (ya existen en Setup)
        var curso = new Curso("Desarrollo Web", "CS401", 6, 150.0);
        
        // Act: Crear matrícula
        var matricula = new MatriculaCurso(_estudiante, curso, _periodo);
        
        // Assert parte 1: Verificar que la matrícula está activa
        Assert.That(matricula.Estado, Is.EqualTo("Activa"), "La matrícula debe iniciarse en estado Activa");
        
        // Act: Calcular el costo esperado con descuento (6 créditos >= 5)
        double costoEsperado = (6 * 150.0) * 0.95;
        
        // Assert parte 2: Verificar que el costo se calculó correctamente con descuento
        Assert.That(matricula.CostoTotal, Is.EqualTo(costoEsperado), "El descuento del 5% debe aplicarse");
        
        // Act: Retirar el curso dentro de los primeros 7 días
        DateTime fechaRetiro = matricula.FechaMatricula.AddDays(4);
        bool resultadoRetiro = matricula.RetirarCurso(fechaRetiro);
        
        // Assert parte 3: Verificar que el retiro fue exitoso
        Assert.That(resultadoRetiro, Is.True, "El retiro debe ser permitido dentro de 7 días");
        Assert.That(matricula.Estado, Is.EqualTo("Retirada"), "El estado debe cambiar a Retirada");
        
        // Act: Calcular el monto de devolución (70% del costo total)
        double montoDevolucion = matricula.ObtenerMontoDevolucion();
        double devolucionEsperada = costoEsperado * 0.70;
        
        // Assert parte 4: Verificar que la devolución se calcula correctamente
        Assert.That(montoDevolucion, Is.EqualTo(devolucionEsperada), "Debe devolverse el 70% del costo total");
    }

    /// <summary>
    /// PRUEBA UNITARIA ADICIONAL: Validar que el retiro NO se permite después de 7 días
    /// </summary>
    [Test]
    public void RetirarCurso_DespuesDe7Dias_DebeSerRechazado()
    {
        // Arrange: Crear una matrícula
        var curso = new Curso("Ingeniería de Software", "CS501", 4, 120.0);
        var matricula = new MatriculaCurso(_estudiante, curso, _periodo);
        
        // Act: Intentar retirar el curso después de 8 días (fuera del plazo permitido)
        DateTime fechaRetiro = matricula.FechaMatricula.AddDays(8);
        bool resultado = matricula.RetirarCurso(fechaRetiro);
        // Assert: Verificar que el retiro fue rechazado y el estado se mantiene como "Activa"
        Assert.That(resultado, Is.False, "El retiro debe ser rechazado después de 7 días");
        Assert.That(matricula.Estado, Is.EqualTo("Activa"), "El estado debe permanecer como Activa");
    }
}