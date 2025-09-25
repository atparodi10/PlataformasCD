using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_Plataforma
{
    public struct Estudiante
    {
        public string Nombre;
        public int Edad;
        public string CIF;
    }

    public static class Estudiantes
    {
        public static List<Estudiante> listaEstudiantes = new List<Estudiante>();
    }
}
