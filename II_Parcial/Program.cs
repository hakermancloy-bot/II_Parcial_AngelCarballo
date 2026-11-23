using System;
using II_Parcial.Services;

class Program
{
    static void Main(string[] args)
    {
        UsuarioService usuarioService = new UsuarioService();
        int opcion = 0;

        do
        {
            Console.Clear();
            Console.WriteLine("=== SISTEMA DE REPARACIONES ===");
            Console.WriteLine("1. Registrar nuevo Usuario");
            Console.WriteLine("2. Salir");
            Console.Write("Seleccione una opción: ");

            if (int.TryParse(Console.ReadLine(), out opcion))
            {
                if (opcion == 1)
                {
                    Console.Write("\nIngrese el nombre: ");
                    string nombre = Console.ReadLine();

                    Console.Write("Ingrese el correo: ");
                    string correo = Console.ReadLine();

                    Console.Write("Ingrese el teléfono: ");
                    string telefono = Console.ReadLine();

                    try
                    {
                        usuarioService.AgregarUsuario(nombre, correo, telefono);
                        Console.WriteLine("\n¡Usuario guardado con éxito en la base de datos!");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("\nError: " + ex.Message);
                    }

                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }
            }
        } while (opcion != 2);
    }
}
