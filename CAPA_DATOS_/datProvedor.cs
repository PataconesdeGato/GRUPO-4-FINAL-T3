using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CAPA_ENTDIDAD_;

namespace CAPA_DATOS_
{
    /// <summary>
    /// Acceso a datos para el mantenedor de proveedores (mant.Proveedor).
    /// </summary>
    public class datProvedor
    {
        private static readonly datProvedor _instancia = new datProvedor();
        public static datProvedor Instancia
        {
            get { return _instancia; }
        }

        public List<entProveedor> ListarProveedor(bool soloActivos = false)
        {
            List<entProveedor> lista = new List<entProveedor>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("mant.usp_Proveedor_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@soloActivos", soloActivos ? 1 : 0);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entProveedor
                        {
                            idProveedor = Convert.ToInt32(dr["idProveedor"]),
                            ruc = dr["ruc"].ToString(),
                            razonSocial = dr["razonSocial"].ToString(),
                            telefono = dr["telefono"] == DBNull.Value ? "" : dr["telefono"].ToString(),
                            correo = dr["correo"] == DBNull.Value ? "" : dr["correo"].ToString(),
                            direccion = dr["direccion"] == DBNull.Value ? "" : dr["direccion"].ToString(),
                            estado = Convert.ToBoolean(dr["estado"])
                        });
                    }
                }
            }
            return lista;
        }

        public int InsertarProveedor(entProveedor p)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("mant.usp_Proveedor_Insertar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ruc", p.ruc);
                cmd.Parameters.AddWithValue("@razonSocial", p.razonSocial);
                cmd.Parameters.AddWithValue("@telefono", string.IsNullOrWhiteSpace(p.telefono) ? (object)DBNull.Value : p.telefono);
                cmd.Parameters.AddWithValue("@correo", string.IsNullOrWhiteSpace(p.correo) ? (object)DBNull.Value : p.correo);
                cmd.Parameters.AddWithValue("@direccion", string.IsNullOrWhiteSpace(p.direccion) ? (object)DBNull.Value : p.direccion);
                cn.Open();
                object res = cmd.ExecuteScalar();
                return res != null ? Convert.ToInt32(res) : 0;
            }
        }

        public bool EditarProveedor(entProveedor p)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("mant.usp_Proveedor_Editar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idProveedor", p.idProveedor);
                cmd.Parameters.AddWithValue("@ruc", p.ruc);
                cmd.Parameters.AddWithValue("@razonSocial", p.razonSocial);
                cmd.Parameters.AddWithValue("@telefono", string.IsNullOrWhiteSpace(p.telefono) ? (object)DBNull.Value : p.telefono);
                cmd.Parameters.AddWithValue("@correo", string.IsNullOrWhiteSpace(p.correo) ? (object)DBNull.Value : p.correo);
                cmd.Parameters.AddWithValue("@direccion", string.IsNullOrWhiteSpace(p.direccion) ? (object)DBNull.Value : p.direccion);
                cmd.Parameters.AddWithValue("@estado", p.estado);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeshabilitarProveedor(int idProveedor)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("mant.usp_Proveedor_Deshabilitar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idProveedor", idProveedor);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
