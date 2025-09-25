using System;
namespace CRUD_Plataforma
{
    class Principal
    {
        static void Main()
        {
            string? entrada;
            int opcion = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("\n" + new string('-', 5) + "CRUD" + new string('-', 5));
                Console.WriteLine("1. Registrar Usuario");
                Console.WriteLine("2. Mostrar Usuarios");
                Console.WriteLine("3. Buscar Usuario.");
                Console.WriteLine("4. Actualizar Usuario.");
                Console.WriteLine("5. Eliminar usuario.");
                Console.WriteLine("6. Salir del programa.");
                Console.Write(">>> ");
                entrada = Console.ReadLine();

                if(!int.TryParse(entrada, out opcion))
                {
                    Console.WriteLine("ERROR. Ingresa una entrada válida.");
                    continue;
                }

                switch(opcion)
                {
                    case 1:
                        Registro.RegistrarEstudiante();
                        break;
                    case 2:
                        Registro.MostrarEstudiantes();
                        break;
                    case 3:
                        //Registro.BuscarUsuario();
                        break;
                    case 4:
                        //Registro.ActualizarUsuario();
                        break;
                    case 5:
                        //Registro.EliminarUsuario();
                        break;
                    case 6:
                        Console.WriteLine("Saliendo del programa...");
                        Console.WriteLine("Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        return;
                    default:
                        Console.WriteLine("ERROR. Opción no válida, elija entre 1 y 6.");
                        break;
                }

            } while (true);
        }
    }
}