# Sistema de Gestión de Matrículas Académicas - C#

## 📋 Descripción del Proyecto

Este proyecto implementa un sistema de gestión de matrículas para una institución académica. Incluye las siguientes características:

- **Registro de Estudiantes:** Información completa del estudiante (nombre, apellido, código, email, carrera)
- **Gestión de Cursos:** Definición de cursos con créditos y costo por crédito
- **Períodos Académicos:** Definición de períodos en los que se dictan los cursos
- **Matrículas:** Registro de inscripción de estudiantes en cursos
- **Cálculo Automático de Costos:** Con aplicación de descuentos para cursos de alta carga
- **Retiro de Cursos:** Con validación de plazo de 7 días
- **Reembolsos:** Cálculo automático de devoluciones (70% del costo)

## 📁 Estructura del Proyecto

```
u202224602/
├── Matricula/                          # Proyecto Principal
│   ├── Matricula.csproj
│   ├── Program.cs                      # Programa de ejemplo
│   ├── Models.cs                       # Clases del modelo
│   └── bin/obj/                        # Carpetas de compilación
│
├── Matricula.Tests/                    # Proyecto de Pruebas
│   ├── Matricula.Tests.csproj
│   ├── UnitTest1.cs                    # Suite de pruebas
│   └── bin/obj/                        # Carpetas de compilación
│
├── u202224602.sln                      # Solución Visual Studio
├── RESPUESTAS_PREGUNTAS.md             # Respuestas a las preguntas del enunciado
├── DOCUMENTACION_PRUEBAS.md            # Documentación detallada de pruebas
└── README.md                           # Este archivo
```

## 🎯 Reglas de Negocio Implementadas

1. ✅ La matrícula queda inicialmente en estado **"Activa"**
2. ✅ El costo total se calcula: **Créditos × Costo por Crédito**
3. ✅ Si el curso tiene **≥ 5 créditos**, se aplica **descuento del 5%**
4. ✅ El estudiante puede retirarse **solo en los primeros 7 días**
5. ✅ Si el retiro procede, se devuelve **70% del costo total**

## 🔧 Instalación y Configuración

### Requisitos Previos
- .NET 9.0 SDK instalado
- PowerShell o terminal compatible

### Instalación
1. Descarga o clona el repositorio
2. Navega a la carpeta del proyecto:
   ```powershell
   cd "C:\Users\USUARIO\Downloads\u202224602\u202224602"
   ```
3. Restaura las dependencias:
   ```powershell
   dotnet restore
   ```

## 🏃 Ejecución

### Ejecutar el Programa Principal
```powershell
cd Matricula
dotnet run
```

**Salida esperada:**
```
Matrícula registrada para Juan
Estado: Activa
Costo Total: S/475.00
```

### Ejecutar las Pruebas Unitarias

#### Ejecutar todas las pruebas:
```powershell
dotnet test
```

#### Ejecutar con salida detallada:
```powershell
dotnet test --logger "console;verbosity=detailed"
```

#### Ejecutar una prueba específica:
```powershell
dotnet test --filter "FullyQualifiedName~CalcularCostoSinDescuento"
```

## ✅ Resultados de Pruebas

**Estado Actual:** ✅ **TODAS LAS PRUEBAS PASARON**

```
Pruebas Totales: 5
Correctas: 5 ✅
Con Errores: 0
Tiempo Total: 0.6272 segundos
```

### Pruebas Implementadas:

| # | Tipo | Nombre | Estado |
|---|------|--------|--------|
| 1 | Unitaria | `CalcularCostoSinDescuento_CursoMenorDe5Creditos` | ✅ Pasó |
| 2 | Unitaria | `CalcularCostoConDescuento_CursoIgualOSuperiorA5Creditos` | ✅ Pasó |
| 3 | Unitaria | `RetirarCurso_DentroDeLosPrimeros7Dias_DebeSerExitoso` | ✅ Pasó |
| 4 | **Integral** | `FlujoCompletoDeCurso_MatriculaRetiroYDevolucion` | ✅ Pasó |
| 5 | Unitaria | `RetirarCurso_DespuesDe7Dias_DebeSerRechazado` | ✅ Pasó |

## 📊 Cobertura de Pruebas

- **Cobertura de Reglas de Negocio:** 100% (todas 5 reglas validadas)
- **Patrón Utilizado:** AAA (Arrange-Act-Assert)
- **Framework:** NUnit 4.2.2

## 🧪 Clases del Modelo

### `Estudiante`
```csharp
public class Estudiante
{
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Codigo { get; set; }
    public string Email { get; set; }
    public string Carrera { get; set; }
}
```

### `Curso`
```csharp
public class Curso
{
    public string Nombre { get; set; }
    public string Codigo { get; set; }
    public int Creditos { get; set; }
    public double CostoPorCredito { get; set; }
}
```

### `PeriodoAcademico`
```csharp
public class PeriodoAcademico
{
    public string Nombre { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
}
```

### `Matricula` (Clase Principal)
```csharp
public class Matricula
{
    public Estudiante Estudiante { get; set; }
    public Curso Curso { get; set; }
    public PeriodoAcademico Periodo { get; set; }
    public DateTime FechaMatricula { get; set; }
    public string Estado { get; set; }        // "Activa", "Retirada", "Finalizada"
    public DateTime FechaRetiro { get; set; }
    public double CostoTotal { get; set; }

    // Métodos
    public bool RetirarCurso(DateTime fechaRetiro)
    public void FinalizarCurso()
    public double ObtenerMontoDevolucion()
}
```

## 🔍 Ejemplo de Uso

```csharp
// Crear instancias
var estudiante = new Estudiante("Juan", "Pérez", "2024001", 
    "juan@university.edu", "Ingeniería Informática");
var curso = new Curso("Programación en C#", "CS101", 5, 100);
var periodo = new PeriodoAcademico("2024-I", 
    DateTime.Now.AddMonths(-1), DateTime.Now.AddMonths(3));

// Crear matrícula (estado automáticamente "Activa")
var matricula = new Matricula(estudiante, curso, periodo);
// Costo Total: 500 * 0.95 = 475 (aplicado descuento por 5 créditos)

// Retirar dentro de 5 días
DateTime fechaRetiro = matricula.FechaMatricula.AddDays(5);
bool resultado = matricula.RetirarCurso(fechaRetiro);  // true
// Monto de devolución: 475 * 0.70 = 332.50
double devolucion = matricula.ObtenerMontoDevolucion();
```

## 🛠️ Tecnologías Utilizadas

- **Lenguaje:** C# 12
- **.NET Framework:** .NET 9.0
- **Testing:** NUnit 4.2.2
- **IDE:** JetBrains Rider / Visual Studio

## 🎓 Conclusiones

Este proyecto proporciona una implementación robusta de un sistema de gestión de matrículas con:
- ✅ Validación de todas las reglas de negocio
- ✅ Cobertura completa de pruebas (100%)
- ✅ Documentación exhaustiva
- ✅ Código limpio y mantenible
- ✅ Patrones de diseño y testing aplicados correctamente

---

**Fecha de Creación:** Abril 2026  
**Versión:** 1.0  
**Estado:** ✅ Completado

