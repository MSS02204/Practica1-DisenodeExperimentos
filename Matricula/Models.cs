using System;

namespace Matricula.Models
{
    public class Estudiante
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Codigo { get; set; }
        public string Email { get; set; }
        public string Carrera { get; set; }

        public Estudiante(string nombre, string apellido, string codigo, string email, string carrera)
        {
            Nombre = nombre;
            Apellido = apellido;
            Codigo = codigo;
            Email = email;
            Carrera = carrera;
        }
    }

    public class Curso
    {
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public int Creditos { get; set; }
        public double CostoPorCredito { get; set; }

        public Curso(string nombre, string codigo, int creditos, double costoPorCredito)
        {
            Nombre = nombre;
            Codigo = codigo;
            Creditos = creditos;
            CostoPorCredito = costoPorCredito;
        }
    }

    public class PeriodoAcademico
    {
        public string Nombre { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        public PeriodoAcademico(string nombre, DateTime fechaInicio, DateTime fechaFin)
        {
            Nombre = nombre;
            FechaInicio = fechaInicio;
            FechaFin = fechaFin;
        }
    }

    public class Matricula
    {
        public Estudiante Estudiante { get; set; }
        public Curso Curso { get; set; }
        public PeriodoAcademico Periodo { get; set; }
        public DateTime FechaMatricula { get; set; }
        public string Estado { get; set; } // "Activa", "Retirada", "Finalizada"
        public DateTime FechaRetiro { get; set; }
        public double CostoTotal { get; set; }

        public Matricula(Estudiante estudiante, Curso curso, PeriodoAcademico periodo)
        {
            Estudiante = estudiante;
            Curso = curso;
            Periodo = periodo;
            FechaMatricula = DateTime.Now;
            Estado = "Activa";

            CostoTotal = curso.Creditos * curso.CostoPorCredito;

            if (curso.Creditos >= 5)
            {
                CostoTotal = CostoTotal * 0.95;
            }
        }

        public bool RetirarCurso(DateTime fechaRetiro)
        {
            TimeSpan diasTranscurridos = fechaRetiro - FechaMatricula;

            if (diasTranscurridos.TotalDays <= 7)
            {
                Estado = "Retirada";
                FechaRetiro = fechaRetiro;
                return true;
            }
            else
            {
                return false;
            }
        }

        public void FinalizarCurso()
        {
            Estado = "Finalizada";
        }

        public double ObtenerMontoDevolucion()
        {
            if (Estado == "Retirada")
            {
                return CostoTotal * 0.70;
            }
            return 0;
        }
    }
}

