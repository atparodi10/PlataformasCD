using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_Plataforma
{
    public static class Registro
    {
        public static void RegistrarEstudiante()
        {
            Estudiante nuevoEstudiante = new Estudiante();
            do {
                Console.Clear();
                Console.Write("Ingrese el nombre: ");
                string? nombre = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    Console.WriteLine("ERROR. CAMPO VACÍO.");
                    Console.WriteLine("Intente nuevamente...");
                    continue;
                }

                if (!nombre.All(char.IsLetter))
                {
                    Console.WriteLine("ERROR. Solo se permiten caracteres alfabéticos.");
                    Console.WriteLine("Intente nuevamente...");
                    continue;
                }

                nuevoEstudiante.Nombre = nombre;

                Console.Write("Ingresa la edad del estudiante: ");
                int edad;
                if (!int.TryParse(Console.ReadLine(), out edad))
                {
                    Console.WriteLine("ERROR. Ingrese datos númericos.");
                    Console.WriteLine("Intente Nuevamente...");
                    continue;
                }

                nuevoEstudiante.Edad = edad;

                Console.Write("Ingrese CIF del estudiante: ");
                string? cif = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(cif) || cif.Length != 8 || !cif.All(char.IsDigit))
                {
                    Console.WriteLine("CIF inválido. Debe contener exactamente 8 números.");
                    Console.WriteLine("Intente Nuevamente...");
                    continue;
                }

                nuevoEstudiante.CIF = cif;

                Estudiantes.listaEstudiantes.Add(nuevoEstudiante);
                Console.WriteLine("\n✅ Registro exitoso:");
                break;


            } while(true);
        }

        public static void MostrarEstudiantes()
        {
            Console.Clear();
            if (Estudiantes.listaEstudiantes.Count == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
            }

            else
            {
                Console.WriteLine("=== Lista de Estudiantes ===");
                foreach (var i in Estudiantes.listaEstudiantes)
                {
                    Console.WriteLine($"\nNombre: {i.Nombre} || Edad: {i.Edad} || CIF: {i.CIF}");
                }
            }

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }

}
