using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace TP2
{
    public class RepositorioPersonas
    {

        private readonly string _connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=TP2_PersonasDB;Integrated Security=True;TrustServerCertificate=True";

        public bool ProbarConexion()
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<Persona> ObtenerTodas()
        {
            var resultado = new List<Persona>();
            const string sql = "SELECT Id, Nombre, [Años], Telefono FROM dbo.Personas ORDER BY Id";

            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, cn);

            try
            {
                cn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    resultado.Add(new Persona
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                        Edad = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                        Telefono = reader.IsDBNull(3) ? string.Empty : reader.GetString(3)
                    });
                }
            }
            catch (Exception ex)
            {
                throw new AccesoDatosException("No se pudieron obtener las personas: " + ex.Message);
            }

            return resultado;
        }


        public Persona ObtenerPorId(int id)
        {
            const string sql = "SELECT Id, Nombre, [Años], Telefono FROM dbo.Personas WHERE Id = @id";
            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@id", id);

            try
            {
                cn.Open();
                using var reader = cmd.ExecuteReader();
                if (!reader.Read()) return null;

                return new Persona
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                    Edad = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                    Telefono = reader.IsDBNull(3) ? string.Empty : reader.GetString(3)
                };
            }
            catch (Exception ex)
            {
                throw new AccesoDatosException("Error al leer persona por Id: " + ex.Message);
            }
        }

        public void Agregar(Persona p)
        {
            const string sql = "INSERT INTO dbo.Personas (Nombre, [Años], Telefono) VALUES (@nombre, @anos, @tel)";

            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@nombre", p.Nombre);
            cmd.Parameters.AddWithValue("@anos", p.Edad);
            cmd.Parameters.AddWithValue("@tel", string.IsNullOrEmpty(p.Telefono) ? (object)DBNull.Value : p.Telefono);

            try
            {
                cn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new AccesoDatosException("No se pudo agregar la persona: " + ex.Message);
            }
        }

        public void Actualizar(Persona p)
        {
            const string sql = "UPDATE dbo.Personas SET Nombre=@nombre, [Años]=@anos, Telefono=@tel WHERE Id=@id";
            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@nombre", p.Nombre);
            cmd.Parameters.AddWithValue("@anos", p.Edad);
            cmd.Parameters.AddWithValue("@tel", string.IsNullOrEmpty(p.Telefono) ? (object)DBNull.Value : p.Telefono);
            cmd.Parameters.AddWithValue("@id", p.Id);

            try
            {
                cn.Open();
                var filas = cmd.ExecuteNonQuery();
                if (filas == 0) throw new AccesoDatosException("No se encontró la persona para actualizar.");
            }
            catch (Exception ex)
            {
                throw new AccesoDatosException("No se pudo actualizar la persona: " + ex.Message);
            }
        }

        public void Eliminar(int id)
        {
            const string sql = "DELETE FROM dbo.Personas WHERE Id=@id";
            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@id", id);

            try
            {
                cn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new AccesoDatosException("No se pudo eliminar la persona: " + ex.Message);
            }
        }
    }
}
