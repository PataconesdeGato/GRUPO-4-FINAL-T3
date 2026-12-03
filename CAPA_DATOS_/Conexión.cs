using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAPA_DATOS_
{
    public class Conexion
    {
        
        private static readonly Conexion _instancia = new Conexion();
        public static Conexion Instancia
        {
            get { return Conexion._instancia; }
        }

        public SqlConnection Conectar()
        {
            SqlConnection cn = new SqlConnection();
            //Conexión de Daniel a la base de datos
            //cn.ConnectionString = "Data Source=DESKTOP-7DBAIV9; Initial Catalog = LaEstampida; Integrated Security=true";

            //Conexión de José a la base de datos
            //cn.ConnectionString = "Data Source=DESKTOP-53GBULM; Initial Catalog = LaEstampida; Integrated Security=true";

            //Conexión de Junior a la base de datos
            cn.ConnectionString = "Data Source=DESKTOP-7DBAIV9; Initial Catalog = LaEstampida2; Integrated Security=true";
            return cn;
        }

        /// <summary>
        /// Obtiene un idUsuario válido de mant.Usuario para auditoría en operaciones CORE.
        /// Si no existen usuarios registrados, crea un usuario administrador por defecto.
        /// </summary>
        public int ObtenerIdUsuarioActivo()
        {
            using (SqlConnection cn = Conectar())
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 idUsuario FROM mant.Usuario WHERE estado = 1 ORDER BY idUsuario", cn))
                {
                    object res = cmd.ExecuteScalar();
                    if (res != null && res != DBNull.Value)
                        return Convert.ToInt32(res);
                }

                int idEmp = 0;
                using (SqlCommand cmdEmp = new SqlCommand("SELECT TOP 1 idEmpleado FROM mant.Empleado WHERE estado = 1 ORDER BY idEmpleado", cn))
                {
                    object resEmp = cmdEmp.ExecuteScalar();
                    if (resEmp != null && resEmp != DBNull.Value)
                        idEmp = Convert.ToInt32(resEmp);
                }

                if (idEmp == 0)
                {
                    using (SqlCommand cmdInsEmp = new SqlCommand(
                        "INSERT INTO mant.Empleado (dni, nombres, cargo, turno, estado) VALUES ('00000001', N'Administrador Sistema', 'Administrador', 'Manana', 1); SELECT CAST(SCOPE_IDENTITY() AS INT);", cn))
                    {
                        idEmp = Convert.ToInt32(cmdInsEmp.ExecuteScalar());
                    }
                }

                using (SqlCommand cmdInsUsr = new SqlCommand(
                    "INSERT INTO mant.Usuario (idEmpleado, usuario, claveHash, rol, estado) VALUES (@idEmp, 'admin', 'admin123', 'Administrador', 1); SELECT CAST(SCOPE_IDENTITY() AS INT);", cn))
                {
                    cmdInsUsr.Parameters.AddWithValue("@idEmp", idEmp);
                    return Convert.ToInt32(cmdInsUsr.ExecuteScalar());
                }
            }
        }
    }
}
