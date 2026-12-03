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
            return RegistrarPreparacionConConsumo(prep, null);
        }

        public Boolean RegistrarPreparacionConConsumo(ent_Preparacion prep, Dictionary<int, decimal> insumosUsados)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand("core.usp_Preparacion_Registrar", cn, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@idPedido", prep.idPedido);
                            cmd.Parameters.AddWithValue("@idChef", (object)prep.idChef ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@idUsuario", prep.idUsuario);
                            cmd.ExecuteScalar();
                        }

                        if (insumosUsados != null)
                        {
                            foreach (var item in insumosUsados)
                            {
                                if (item.Value <= 0) continue;
                                using (SqlCommand cmdDesc = new SqlCommand("core.usp_Preparacion_DescontarInsumoCocina", cn, tx))
                                {
                                    cmdDesc.CommandType = CommandType.StoredProcedure;
                                    cmdDesc.Parameters.AddWithValue("@idInsumo", item.Key);
                                    cmdDesc.Parameters.AddWithValue("@cantidad", item.Value);
                                    cmdDesc.ExecuteNonQuery();
                                }
                            }
                        }

                        tx.Commit();
                        return true;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public Boolean CambiarEstadoPreparacion(int idPreparacion, string nuevoEstado)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("core.usp_Preparacion_Registrar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idPreparacion", idPreparacion);
                cmd.Parameters.AddWithValue("@estado", nuevoEstado);
                cn.Open();
                int i = cmd.ExecuteNonQuery();
                return i > 0;
            }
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
            try
            {
                using (SqlConnection cn = Conexion.Instancia.Conectar())
                {
                    SqlDataAdapter da = new SqlDataAdapter("mant.usp_Receta_Listar", cn);
                    da.SelectCommand.CommandType = CommandType.StoredProcedure;
                    da.SelectCommand.Parameters.AddWithValue("@soloActivos", 1);
                    da.Fill(dt);
                }
            }
            catch (SqlException)
            {
                // El esquema actual no incluye tablas ni SPs de recetas.
            }
            return dt;
        }

        public DataTable ListarRecetaDetalle(int idReceta)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection cn = Conexion.Instancia.Conectar())
                {
                    SqlDataAdapter da = new SqlDataAdapter("mant.usp_RecetaDetalle_Listar", cn);
                    da.SelectCommand.CommandType = CommandType.StoredProcedure;
                    da.SelectCommand.Parameters.AddWithValue("@idReceta", idReceta);
                    da.Fill(dt);
                }
            }
            catch (SqlException)
            {
                // El esquema actual no incluye tablas ni SPs de recetas.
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