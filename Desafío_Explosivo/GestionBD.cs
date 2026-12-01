using System;
using System;
using System.Collections.Generic;
using System.Data.SqlClient; // Inicializa el paquete NuGet para la conexión a SQL Server
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Desafío_Explosivo
{
    internal class GestionBD
    {
        // Variables para la conexión SQL, los comandos y los lectores de datos.
        SqlConnection conn;
        SqlCommand cmd;
        SqlDataReader reader;
        string mensaje = string.Empty;

        // Constructor de la clase.
        public GestionBD()
        { }

        // Método para conectar la base de datos SQL Server.
        private void Conectar()
        {
            try
            {
                string strCon = "Data Source=DESKTOP-3ING46S\\SQLEXPRESS;Initial Catalog=Desafio_ExplosivoDB;Integrated Security=True;TrustServerCertificate=True";

                conn = new SqlConnection(strCon);
                conn.Open();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "No se pudo conectar con la base de datos. Verifique la cadena de conexión y que SQL Server esté iniciado.",
                    ex);
            }
        }

        private string ObtenerColumnaClave()
        {
            const string query = @"
                SELECT TOP 1 COLUMN_NAME
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_NAME = 'Usuarios'
                  AND COLUMN_NAME IN ('Clave', 'Contraseña', 'Contrasena', 'Password')";

            using (SqlCommand comando = new SqlCommand(query, conn))
            {
                object resultado = comando.ExecuteScalar();

                if (resultado == null || resultado == DBNull.Value)
                {
                    throw new InvalidOperationException(
                        "La tabla Usuarios no tiene una columna de contraseña. " +
                        "Debe llamarse Clave, Contraseña, Contrasena o Password.");
                }

                return "[" + resultado.ToString().Replace("]", "]]" ) + "]";
            }
        }

        // Método para validar el login de un usuario.
        public bool Login(string apodo, string clave)
        {
            Conectar();
            try
            {
                string columnaClave = ObtenerColumnaClave();
                string query = $"SELECT COUNT(*) FROM Usuarios WHERE NombreUsuario = @apodo AND {columnaClave} = @clave";

                using (SqlCommand comando = new SqlCommand(query, conn))
                {
                    comando.Parameters.AddWithValue("@apodo", apodo);
                    comando.Parameters.AddWithValue("@clave", clave);
                    return Convert.ToInt32(comando.ExecuteScalar()) > 0;
                }
            }
            finally
            {
                if (conn != null && conn.State != System.Data.ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
        }

        // Método para crear una cuenta de usuario.
        public int CrearCuenta(Usuario usuario)
        {
            int respuesta = 0;
            Conectar();
            try
            {
                string columnaClave = ObtenerColumnaClave();
                string query = $"INSERT INTO Usuarios (NombreUsuario, {columnaClave}) VALUES (@nombreUsuario, @clave)";
                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NombreUsuario", usuario.NombreUsuario1);
                cmd.Parameters.AddWithValue("@clave", usuario.Clave);
                respuesta = cmd.ExecuteNonQuery();

                // Si la cuenta se crea correctamente, se crean las estadísticas para el usuario.
                if (respuesta > 0)
                {
                    CrearEstadisticasParaUsuario(usuario.NombreUsuario1);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear cuenta: {ex.Message}\n{ex.StackTrace}");
            }
            finally
            {
                if (conn != null && conn.State != System.Data.ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
            return respuesta;
        }

        // Método para crear las estadísticas para un nuevo usuario.
        public void CrearEstadisticasParaUsuario(string nombreUsuario)
        {
            Conectar();
            try
            {
                string query = "INSERT INTO Estadisticas (NombreUsuario) VALUES (@NombreUsuario)";
                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear estadísticas para el usuario: {ex.Message}\n{ex.StackTrace}"); //StackTrace proporciona propiedades que contienen información.
            }
            finally
            {
                conn.Close();
            }
        }

        // Método para verificar si un apodo ya existe en la base de datos.
        public bool ApodoExiste(string apodo)
        {
            Conectar();
            string query = "SELECT COUNT(*) FROM Usuarios WHERE NombreUsuario = @Apodo";
            cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Apodo", apodo);

            int count = (int)cmd.ExecuteScalar();
            conn.Close();

            return count > 0;
        }

        // Método para actualizar las estadísticas de un usuario.
        public void ActualizarEstadisticas(string nombreUsuario, bool victoria, int tiempo, string dificultad)
        {
            Conectar();
            try
            {
                string campoVictorias = (victoria) ? "Victorias" : "Derrotas";
                string campoMejorTiempo = $"MejorTiempo{dificultad}";

                string query = $"UPDATE Estadisticas SET {campoVictorias} = {campoVictorias} + 1";

                // Actualiza el mejor tiempo solo si es una victoria.
                if (victoria)
                {
                    query += $", {campoMejorTiempo} = CASE WHEN {campoMejorTiempo} IS NULL OR @Tiempo < {campoMejorTiempo} THEN @Tiempo ELSE {campoMejorTiempo} END";
                }

                query += " WHERE NombreUsuario = @NombreUsuario";

                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);

                // Agrega el parámetro de tiempo solo si es una victoria.
                if (victoria)
                {
                    cmd.Parameters.AddWithValue("@Tiempo", tiempo);
                }

                // Salidas de depuración para verificar los parámetros.
                Console.WriteLine($"Query: {query}");
                foreach (SqlParameter param in cmd.Parameters)
                {
                    Console.WriteLine($"Param: {param.ParameterName}, Value: {param.Value}");
                }

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar estadísticas: {ex.Message}\n{ex.StackTrace}");
            }
            finally
            {
                if (conn != null && conn.State != System.Data.ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
        }

        // Método para obtener las estadísticas de un usuario.
        public EstadisticasData ObtenerEstadisticas(string nombreUsuario)
        {
            Conectar();
            string query = "SELECT COUNT(*) FROM Estadisticas WHERE NombreUsuario = @NombreUsuario";
            cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);

            int count = (int)cmd.ExecuteScalar();
            if (count == 0)
            {
                conn.Close();
                MessageBox.Show("No se encontraron estadísticas para el usuario.");
                return null;
            }

            query = "SELECT * FROM Estadisticas WHERE NombreUsuario = @NombreUsuario";
            cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);

            reader = cmd.ExecuteReader();

            EstadisticasData estadisticas = null;

            // Lee los datos y asigna las propiedades del objeto estadisticas.
            if (reader.Read())
            {
                estadisticas = new EstadisticasData
                {
                    NombreUsuario = reader["NombreUsuario"].ToString(),
                    Victorias = Convert.ToInt32(reader["Victorias"]),
                    Derrotas = Convert.ToInt32(reader["Derrotas"]),
                    MejorTiempoFacil = reader["MejorTiempoFacil"] != DBNull.Value ? (int?)Convert.ToInt32(reader["MejorTiempoFacil"]) : null,
                    MejorTiempoMedio = reader["MejorTiempoMedio"] != DBNull.Value ? (int?)Convert.ToInt32(reader["MejorTiempoMedio"]) : null,
                    MejorTiempoDificil = reader["MejorTiempoDificil"] != DBNull.Value ? (int?)Convert.ToInt32(reader["MejorTiempoDificil"]) : null
                };
            }
            // Cierra la conexión con la base de datos y retorna estadisticas.
            conn.Close();
            return estadisticas;
        }
    }
}