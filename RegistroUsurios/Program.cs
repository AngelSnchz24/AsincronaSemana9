using RegistroUsurios.Data;
using RegistroUsurios.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroUsurios
{
    internal class Program
    {
        static UsuarioDAL usuarioDAL = new UsuarioDAL();

        static void Main(string[] args)
        {
            int opcion = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine("   SISTEMA DE REGISTRO DE USUARIOS  ");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Listar usuarios");
                Console.WriteLine("2. Buscar usuario por ID");
                Console.WriteLine("3. Registrar usuario");
                Console.WriteLine("4. Actualizar usuario");
                Console.WriteLine("5. Eliminar usuario");
                Console.WriteLine("6. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = 0;
                }

                Console.Clear();

                switch (opcion)
                {
                    case 1:
                        Console.Clear();
                        ListarUsuarios();
                        break;
                    case 2:
						Console.Clear();
						BuscarUsuarioPorId();
                        break;
                    case 3:
						Console.Clear();
						RegistrarUsuario();
                        break;
                    case 4:
						Console.Clear();
						ActualizarUsuario();
                        break;
                    case 5:
						Console.Clear();
						EliminarUsuario();
                        break;
                    case 6:
						Console.Clear();
						Console.WriteLine("Saliendo del sistema...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                if (opcion != 6)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 6);
        }

		static void ListarUsuarios()
		{
            Console.Clear();
			var listaUsuarios = usuarioDAL.ObtenerTodos();

			if (listaUsuarios == null || listaUsuarios.Count == 0)
			{
				Console.WriteLine("No hay usuarios registrados.");
				return;
			}

			Console.WriteLine("===== LISTA DE USUARIOS =====\n");

			foreach (var u in listaUsuarios)
			{
				Console.WriteLine($"ID: {u.Id}");
				Console.WriteLine($"Nombres: {u.Nombres}");
				Console.WriteLine($"Apellidos: {u.Apellidos}");
				Console.WriteLine($"Correo: {u.Correo}");
				Console.WriteLine($"Edad: {u.Edad}");
				Console.WriteLine($"Activo: {(u.Activo ? "Sí" : "No")}");
				Console.WriteLine("----------------------------");
			}
			Console.WriteLine("\nPresione una tecla para volver al menú...");
			Console.ReadKey();
		
		}

		static void BuscarUsuarioPorId()
        {
            Console.Write("Ingrese el ID del usuario: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID no válido.");
                return;
            }
            var usuario = usuarioDAL.ObtenerPorId(id);
            if (usuario == null)
            {
                Console.WriteLine("Usuario no encontrado.");
                return;
            }

            Console.WriteLine("Resultado de busqueda: \n");

            Console.WriteLine($"ID: {usuario.Id}");
            Console.WriteLine($"Nombres: {usuario.Nombres}");
            Console.WriteLine($"Apellidos: {usuario.Apellidos}");
            Console.WriteLine($"Correo: {usuario.Correo}");
            Console.WriteLine($"Edad: {usuario.Edad}");
            Console.WriteLine($"Activo: {(usuario.Activo ? "Sí" : "No")}");
        }

        static void RegistrarUsuario()
        {
            Usuario usuario = new Usuario();

            Console.Write("Nombres: ");
            usuario.Nombres = Console.ReadLine();

            Console.Write("Apellidos: ");
            usuario.Apellidos = Console.ReadLine();

            Console.WriteLine("Correo: ");
            usuario.Correo = Console.ReadLine();

            Console.Write("Edad: ");
            if (!int.TryParse(Console.ReadLine(), out int edad))
            {
                Console.WriteLine("Edad no válida.");
                return;
            }

            usuario.Edad = edad;
            Console.Write("Activo (Si/No): ");
			string activoInput = Console.ReadLine().ToLower();
			usuario.Activo = activoInput == "si";
			bool resultado = usuarioDAL.Insertar(usuario);
            if (resultado)
            {
                Console.WriteLine("Usuario registrado exitosamente.");
            }
            else
            {
                Console.WriteLine("Error al registrar el usuario.");
            }
        }

        static void ActualizarUsuario()
        {
            Console.WriteLine("Ingrese el ID del Usuario: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID no válido.");
                return;
            }

            var usuarioExistente = usuarioDAL.ObtenerPorId(id);

            if (usuarioExistente == null)
            {
                Console.WriteLine("Usuario no encontrado.");
                return;
            }

            Console.Write("Nuevos nombres: ");
            usuarioExistente.Nombres = Console.ReadLine();

            Console.Write("Nuevos apellidos: ");
            usuarioExistente.Apellidos = Console.ReadLine();

            Console.WriteLine("Nuevo correo: ");
            usuarioExistente.Correo = Console.ReadLine();

            Console.Write("Nueva edad: ");
            if (!int.TryParse(Console.ReadLine(), out int edad))
            {
                Console.WriteLine("Edad no válida.");
                return;
            }
            usuarioExistente.Edad = edad;
            Console.Write("Activo (Si/No): ");

            string activoInput = Console.ReadLine().ToLower();
            usuarioExistente.Activo = activoInput == "si";

            bool resultado = usuarioDAL.Actualizar(usuarioExistente);
            if (resultado)
            {
                Console.WriteLine("Usuario actualizado exitosamente.");
            }
            else
            {
                Console.WriteLine("Error al actualizar el usuario.");
            }
        }

        static void EliminarUsuario()
        {
            Console.WriteLine("Ingrese el ID del Usuario: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID no válido.");
                return;
            }
            var usuarioExistente = usuarioDAL.ObtenerPorId(id);
            if (usuarioExistente == null)
            {
                Console.WriteLine("Usuario no encontrado.");
                return;
            }
            bool resultado = usuarioDAL.Eliminar(id);
            if (resultado)
            {
                Console.WriteLine("Usuario eliminado exitosamente.");
            }
            else
            {
                Console.WriteLine("Error al eliminar el usuario.");
            }
        }
    }
}
