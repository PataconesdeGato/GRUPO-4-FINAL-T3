using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CAPA_ENTDIDAD_;

namespace CAPA_DATOS_
{
    public class datPedidoInsumos
    {
        private static readonly datPedidoInsumos _instancia = new datPedidoInsumos();
        public static datPedidoInsumos Instancia => _instancia;

        #region Consultas

        public DataTable ListarInsumosActivos()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT idInsumo, codigo, nombre, unidadMedida, stockAlmacen, stockCocina, stockMinimo
                FROM mant.Insumo
                WHERE estado = 1
                ORDER BY nombre", cn))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarInsumosBajoMinimoCocina()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT idInsumo, codigo, nombre, unidadMedida, stockCocina, stockAlmacen, stockMinimo
                FROM mant.Insumo
                WHERE estado = 1 AND stockCocina <= stockMinimo
                ORDER BY nombre", cn))
            {
                da.Fill(dt);
            }
            return dt;
        }

        // Todos los pedidos (core.usp_PedidoInsumos_Listar)
        public List<entPedidoInsumos> ListarPedidosInsumos()
        {
            return LeerPedidos("core.usp_PedidoInsumos_Listar");
        }

        // Pedidos pendientes que todavía no tienen salida (core.usp_PedidoInsumos_ListarPendientesSalida)
        public List<entPedidoInsumos> ListarPedidosPendientesSalida()
        {
            return LeerPedidos("core.usp_PedidoInsumos_ListarPendientesSalida");
        }

        public List<entDetallePedidoInsumos> ListarDetallePedidoInsumos(int idPedidoInsumos)
        {
            var lista = new List<entDetallePedidoInsumos>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT d.idDetallePedidoInsumos, d.idPedidoInsumos, d.idInsumo,
                       i.nombre AS insumo, i.unidadMedida, i.stockAlmacen, d.cantidadSolicitada
                FROM core.DetallePedidoInsumos d
                INNER JOIN mant.Insumo i ON i.idInsumo = d.idInsumo
                WHERE d.idPedidoInsumos = @id", cn))
            {
                cmd.Parameters.AddWithValue("@id", idPedidoInsumos);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entDetallePedidoInsumos
                        {
                            idDetallePedidoInsumos = Convert.ToInt32(dr["idDetallePedidoInsumos"]),
                            idPedidoInsumos = Convert.ToInt32(dr["idPedidoInsumos"]),
                            idInsumo = Convert.ToInt32(dr["idInsumo"]),
                            insumo = dr["insumo"].ToString(),
                            unidadMedida = dr["unidadMedida"].ToString(),
                            stockAlmacen = Convert.ToDecimal(dr["stockAlmacen"]),
                            cantidadSolicitada = Convert.ToDecimal(dr["cantidadSolicitada"])
                        });
                    }
                }
            }
            return lista;
        }

        private List<entPedidoInsumos> LeerPedidos(string procedimiento)
        {
            var lista = new List<entPedidoInsumos>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand(procedimiento, cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entPedidoInsumos
                        {
                            idPedidoInsumos = Convert.ToInt32(dr["idPedidoInsumos"]),
                            fecha = Convert.ToDateTime(dr["fecha"]),
                            idUsuario = Convert.ToInt32(dr["idUsuario"]),
                            usuario = dr["usuario"].ToString(),
                            idOrdenCompra = dr["idOrdenCompra"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["idOrdenCompra"]),
                            estado = dr["estado"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        #endregion Consultas

        #region Pedido

        public int RegistrarPedidoInsumos(entPedidoInsumos ped)
        {
            int idUsuario = ped.idUsuario > 0 ? ped.idUsuario : Conexion.Instancia.ObtenerIdUsuarioActivo();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        int idPedido;
                        using (SqlCommand cmd = new SqlCommand("core.usp_PedidoInsumos_Registrar", cn, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                            cmd.Parameters.AddWithValue("@idOrdenCompra", (object)ped.idOrdenCompra ?? DBNull.Value);
                            // Fecha elegida en el formulario (si no se asignó, el SP usa la actual)
                            if (ped.fecha != default(DateTime))
                                cmd.Parameters.AddWithValue("@fecha", ped.fecha);
                            idPedido = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        foreach (var d in ped.Detalles)
                        {
                            using (SqlCommand cmdDet = new SqlCommand("core.usp_DetallePedidoInsumos_Registrar", cn, tx))
                            {
                                cmdDet.CommandType = CommandType.StoredProcedure;
                                cmdDet.Parameters.AddWithValue("@idPedidoInsumos", idPedido);
                                cmdDet.Parameters.AddWithValue("@idInsumo", d.idInsumo);
                                cmdDet.Parameters.AddWithValue("@cantidadSolicitada", d.cantidadSolicitada);
                                cmdDet.ExecuteNonQuery();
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

        // Solo se anula un pedido pendiente que todavía no tiene salida de almacén
        // (si ya salió mercadería, anularlo dejaría el stock huérfano).
        public bool AnularPedidoInsumos(int idPedidoInsumos)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand(@"
                UPDATE core.PedidoInsumos SET estado = 'Anulado'
                WHERE idPedidoInsumos = @id
                  AND estado = 'Pendiente'
                  AND NOT EXISTS (SELECT 1 FROM core.SalidaInsumos WHERE idPedidoInsumos = @id)", cn))
            {
                cmd.Parameters.AddWithValue("@id", idPedidoInsumos);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        #endregion Pedido

        #region Salida

        // Almacén no puede atender el pedido (solo si todavía no hubo salida)
        public void MarcarDesabastecimiento(int idPedidoInsumos)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("core.usp_PedidoInsumos_MarcarDesabastecimiento", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idPedidoInsumos", idPedidoInsumos);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Registra la salida y descuenta stockAlmacen. NO crea la nota ni suma a cocina.
        public int RegistrarSalidaInsumos(entSalidaInsumos sal)
        {
            int idUsuario = sal.idUsuario > 0 ? sal.idUsuario : Conexion.Instancia.ObtenerIdUsuarioActivo();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        // Cabecera: pedido pendiente y sin salida previa
                        int idSalida;
                        using (SqlCommand cmd = new SqlCommand("core.usp_SalidaInsumos_Registrar", cn, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@idPedidoInsumos", sal.idPedidoInsumos);
                            cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                            idSalida = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // Detalle: cada línea valida y descuenta el stock de almacén de forma atómica
                        foreach (var d in sal.Detalles)
                        {
                            using (SqlCommand cmdDet = new SqlCommand("core.usp_DetalleSalida_Registrar", cn, tx))
                            {
                                cmdDet.CommandType = CommandType.StoredProcedure;
                                cmdDet.Parameters.AddWithValue("@idSalidaInsumos", idSalida);
                                cmdDet.Parameters.AddWithValue("@idInsumo", d.idInsumo);
                                cmdDet.Parameters.AddWithValue("@cantidadEntregada", d.cantidadEntregada);
                                cmdDet.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return idSalida;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        #endregion Salida

        // =====================================================================
        //  NOTA DE INSUMOS (Cocina confirma lo recibido)
        // =====================================================================
        #region Nota

        // Confirma lo recibido, suma stockCocina y deja el pedido como Atendido
        // (o ConDesabastecimiento si algo llegó incompleto).
        public int RegistrarNotaInsumos(entNotaInsumos nota)
        {
            int idUsuario = nota.idUsuario > 0 ? nota.idUsuario : Conexion.Instancia.ObtenerIdUsuarioActivo();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        // Cabecera: pedido pendiente, con salida de almacén y sin nota previa
                        int idNota;
                        using (SqlCommand cmd = new SqlCommand("core.usp_NotaInsumos_Registrar", cn, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@idPedidoInsumos", nota.idPedidoInsumos);
                            cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                            idNota = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // Detalle: cada línea valida lo recibido y suma al stock de cocina
                        foreach (var d in nota.Detalles)
                        {
                            using (SqlCommand cmdDet = new SqlCommand("core.usp_DetalleNotaInsumos_Registrar", cn, tx))
                            {
                                cmdDet.CommandType = CommandType.StoredProcedure;
                                cmdDet.Parameters.AddWithValue("@idNotaInsumos", idNota);
                                cmdDet.Parameters.AddWithValue("@idInsumo", d.idInsumo);
                                cmdDet.Parameters.AddWithValue("@cantidadRecibida", d.cantidadRecibida);
                                cmdDet.ExecuteNonQuery();
                            }
                        }

                        // Cierre: actualiza el estado del pedido
                        using (SqlCommand cmdFin = new SqlCommand("core.usp_NotaInsumos_Finalizar", cn, tx))
                        {
                            cmdFin.CommandType = CommandType.StoredProcedure;
                            cmdFin.Parameters.AddWithValue("@idNotaInsumos", idNota);
                            cmdFin.ExecuteNonQuery();
                        }

                        tx.Commit();
                        return idNota;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        #endregion Nota
    }
}
