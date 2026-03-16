using RegistroUsurios.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace RegistroUsurios.Data
{
	public class UsuarioDAL
	{
		private string connectionString =
		@"Data Source=SANCHEZ\SQLEXPRESS;Initial Catalog=CrudUsuariosDB;Integrated Security=True;";

		// LISTAR TODOS
		public List<Usuario> ObtenerTodos()
		{
			List<Usuario> lista = new List<Usuario>();

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();

				string query = "SELECT * FROM Usuarios";
				SqlCommand cmd = new SqlCommand(query, conn);

				SqlDataReader reader = cmd.ExecuteReader();

				while (reader.Read())
				{
					Usuario usuario = new Usuario();

					usuario.Id = Convert.ToInt32(reader["Id"]);
					usuario.Nombres = reader["Nombres"].ToString();
					usuario.Apellidos = reader["Apellidos"].ToString();
					usuario.Correo = reader["Correo"].ToString();
					usuario.Edad = Convert.ToInt32(reader["Edad"]);
					usuario.Activo = Convert.ToBoolean(reader["Activo"]);

					lista.Add(usuario);
				}
			}

				return lista;
		}

		// BUSCAR POR ID
		public Usuario ObtenerPorId(int id)
		{
			Usuario usuario = null;

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();

				string query = "SELECT * FROM Usuarios WHERE Id = @Id";

				SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@Id", id);

				SqlDataReader reader = cmd.ExecuteReader();

				if (reader.Read())
				{
					usuario = new Usuario();

					usuario.Id = Convert.ToInt32(reader["Id"]);
					usuario.Nombres = reader["Nombres"].ToString();
					usuario.Apellidos = reader["Apellidos"].ToString();
					usuario.Correo = reader["Correo"].ToString();
					usuario.Edad = Convert.ToInt32(reader["Edad"]);
					usuario.Activo = Convert.ToBoolean(reader["Activo"]);
				}
			}

			return usuario;
		}

		// INSERTAR
		public bool Insertar(Usuario usuario)
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();

				string query = @"INSERT INTO Usuarios
                                (Nombres, Apellidos, Correo, Edad, Activo)
                                VALUES
                                (@Nombres, @Apellidos, @Correo, @Edad, @Activo)";

				SqlCommand cmd = new SqlCommand(query, conn);

				cmd.Parameters.AddWithValue("@Nombres", usuario.Nombres);
				cmd.Parameters.AddWithValue("@Apellidos", usuario.Apellidos);
				cmd.Parameters.AddWithValue("@Correo", usuario.Correo);
				cmd.Parameters.AddWithValue("@Edad", usuario.Edad);
				cmd.Parameters.AddWithValue("@Activo", usuario.Activo);

				int filas = cmd.ExecuteNonQuery();

				return filas > 0;
			}
		}

		// ACTUALIZAR
		public bool Actualizar(Usuario usuario)
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();

				string query = @"UPDATE Usuarios
                                SET Nombres = @Nombres,
                                    Apellidos = @Apellidos,
                                    Correo = @Correo,
                                    Edad = @Edad,
                                    Activo = @Activo
                                WHERE Id = @Id";

				SqlCommand cmd = new SqlCommand(query, conn);

				cmd.Parameters.AddWithValue("@Id", usuario.Id);
				cmd.Parameters.AddWithValue("@Nombres", usuario.Nombres);
				cmd.Parameters.AddWithValue("@Apellidos", usuario.Apellidos);
				cmd.Parameters.AddWithValue("@Correo", usuario.Correo);
				cmd.Parameters.AddWithValue("@Edad", usuario.Edad);
				cmd.Parameters.AddWithValue("@Activo", usuario.Activo);

				int filas = cmd.ExecuteNonQuery();

				return filas > 0;
			}
		}

		// ELIMINAR
		public bool Eliminar(int id)
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();

				string query = "DELETE FROM Usuarios WHERE Id = @Id";

				SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@Id", id);

				int filas = cmd.ExecuteNonQuery();

				return filas > 0;
			}
		}
	}
}