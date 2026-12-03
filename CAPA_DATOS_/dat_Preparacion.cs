using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CAPA_ENTDIDAD_;

namespace CAPA_DATOS_
{
    public class dat_Preparacion
    {
        private static readonly dat_Preparacion _instancia = new dat_Preparacion();
        public static dat_Preparacion Instancia
        {
            get { return dat_Preparacion._instancia; }
        }

        public List<ent_Preparacion> ListarPreparacion()
        {
            SqlCommand cmd = null;
            List<ent_Preparacion> lista = new List<ent_Preparacion>();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("core.usp_Preparacion_Listar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ent_Preparacion prep = new ent_Preparacion();
                    prep.idPreparacion = Convert.ToInt32(dr["idPreparacion"]);
                    prep.idPedido = Convert.ToInt32(dr["idPedido"]);
                    prep.idChef = dr["idChef"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["idChef"]);
                    prep.chef = dr["chef"] == DBNull.Value ? "Sin asignar" : dr["chef"].ToString();
                    prep.idUsuario = Convert.ToInt32(dr["idUsuario"]);
                    prep.fechaVerificacion = dr["fechaVerificacion"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["fechaVerificacion"]);
                    prep.fechaInicio = dr["fechaInicio"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["fechaInicio"]);
                    prep.fechaEmplatado = dr["fechaEmplatado"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["fechaEmplatado"]);
                    prep.fechaAviso = dr["fechaAviso"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["fechaAviso"]);
                    prep.estado = dr["estado"].ToString();
                    lista.Add(prep);
                }
            }
            catch (Exception e) { throw e; }
            finally { if (cmd != null) cmd.Connection.Close(); }
            return lista;
        }

        public Boolean RegistrarPreparacion(ent_Preparacion prep)
        {
            SqlCommand cmd = null;
            Boolean inserta = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("core.usp_Preparacion_Registrar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idPedido", prep.idPedido);
                cmd.Parameters.AddWithValue("@idChef", (object)prep.idChef ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@idUsuario", prep.idUsuario);
                cn.Open();
                int i = cmd.ExecuteNonQuery();
                if (i > 0) inserta = true;
            }
            catch (Exception e) { throw e; }
            finally { if (cmd != null) cmd.Connection.Close(); }
            return inserta;
        }

        public DataTable CargarPedidos()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlDataAdapter da = new SqlDataAdapter("core.usp_Pedido_Listar", cn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarDetallePedido(int idPedido)
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlDataAdapter da = new SqlDataAdapter("core.usp_DetallePedido_Listar", cn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.SelectCommand.Parameters.AddWithValue("@idPedido", idPedido);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarRecetas()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlDataAdapter da = new SqlDataAdapter("mant.usp_Receta_Listar", cn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.SelectCommand.Parameters.AddWithValue("@soloActivos", 1);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarRecetaDetalle(int idReceta)
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlDataAdapter da = new SqlDataAdapter("mant.usp_RecetaDetalle_Listar", cn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.SelectCommand.Parameters.AddWithValue("@idReceta", idReceta);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarInsumosStock()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlDataAdapter da = new SqlDataAdapter("mant.usp_Insumo_Listar", cn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.SelectCommand.Parameters.AddWithValue("@soloActivos", 1);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable CargarChefs()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlDataAdapter da = new SqlDataAdapter("mant.usp_Empleado_Listar", cn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.SelectCommand.Parameters.AddWithValue("@soloActivos", 1);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable CargarUsuarios()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlDataAdapter da = new SqlDataAdapter("mant.usp_Usuario_Listar", cn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.SelectCommand.Parameters.AddWithValue("@soloActivos", 1);
                da.Fill(dt);
            }
            return dt;
        }
    }
}