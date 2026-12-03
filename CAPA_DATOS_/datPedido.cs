using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CAPA_ENTDIDAD_;

namespace CAPA_DATOS_
{
    /// <summary>
    /// Acceso a datos para Venta a Pedido (core.Pedido y core.DetallePedido).
    /// </summary>
    public class datPedido
    {
        private static readonly datPedido _instancia = new datPedido();
        public static datPedido Instancia => _instancia;

        public DataTable ListarMesasLibres()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT m.idMesa, m.numero, m.capacidad, ISNULL(m.ubicacion, '') AS ubicacion
                FROM mant.Mesa m
                WHERE m.estado = 1
                  AND m.idMesa NOT IN (
                      SELECT p.idMesa FROM core.Pedido p WHERE p.estado IN ('Registrado', 'Enviado')
                  )
                ORDER BY m.numero", cn))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarCartaProductos()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT pr.idProducto, pr.codigo, pr.nombre, cp.idCategoriaProducto, cp.nombre AS categoria, pr.precio
                FROM mant.Producto pr
                INNER JOIN mant.CategoriaProducto cp ON cp.idCategoriaProducto = pr.idCategoriaProducto
                WHERE pr.estado = 1 AND cp.estado = 1
                ORDER BY cp.nombre, pr.nombre", cn))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarCategoriasProducto()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlDataAdapter da = new SqlDataAdapter("mant.usp_CategoriaProducto_Listar", cn))
            {
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.Fill(dt);
            }
            return dt;
        }

        public int RegistrarYEnviarPedido(entPedido p, bool enviarACocina)
        {
            int idUsuario = p.idUsuario > 0 ? p.idUsuario : Conexion.Instancia.ObtenerIdUsuarioActivo();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        int idPedido;
                        using (SqlCommand cmd = new SqlCommand("core.usp_Pedido_Registrar", cn, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@idMesa", p.idMesa);
                            cmd.Parameters.AddWithValue("@idReserva", (object)p.idReserva ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@idCliente", (object)p.idCliente ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                            idPedido = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        foreach (var det in p.Detalles)
                        {
                            using (SqlCommand cmdDet = new SqlCommand("core.usp_DetallePedido_Registrar", cn, tx))
                            {
                                cmdDet.CommandType = CommandType.StoredProcedure;
                                cmdDet.Parameters.AddWithValue("@idPedido", idPedido);
                                cmdDet.Parameters.AddWithValue("@idProducto", det.idProducto);
                                cmdDet.Parameters.AddWithValue("@cantidad", det.cantidad);
                                cmdDet.Parameters.AddWithValue("@precioUnitario", det.precioUnitario);
                                cmdDet.Parameters.AddWithValue("@modificacion",
                                    string.IsNullOrWhiteSpace(det.modificacion) ? (object)DBNull.Value : det.modificacion);
                                cmdDet.ExecuteNonQuery();
                            }
                        }

                        if (enviarACocina)
                        {
                            using (SqlCommand cmdEnv = new SqlCommand(
                                "UPDATE core.Pedido SET estado = 'Enviado', fechaEnvio = SYSDATETIME() WHERE idPedido = @id", cn, tx))
                            {
                                cmdEnv.Parameters.AddWithValue("@id", idPedido);
                                cmdEnv.ExecuteNonQuery();
                            }
                        }

                        if (p.idReserva.HasValue && p.idReserva.Value > 0)
                        {
                            using (SqlCommand cmdRes = new SqlCommand(
                                "UPDATE core.Reserva SET estado = 'Atendida' WHERE idReserva = @idRes AND estado = 'Registrada'", cn, tx))
                            {
                                cmdRes.Parameters.AddWithValue("@idRes", p.idReserva.Value);
                                cmdRes.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return idPedido;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public bool AnularPedido(int idPedido)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE core.Pedido SET estado = 'Anulado' WHERE idPedido = @id AND estado = 'Registrado'", cn))
            {
                cmd.Parameters.AddWithValue("@id", idPedido);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
