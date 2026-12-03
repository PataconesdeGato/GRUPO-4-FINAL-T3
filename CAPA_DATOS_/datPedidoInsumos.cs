using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CAPA_ENTDIDAD_;

namespace CAPA_DATOS_
{
    /// <summary>
    /// Acceso a datos para Pedidos/Solicitudes de Insumos y Notas de Insumos (Cocina <-> Almacén).
    /// </summary>
    public class datPedidoInsumos
    {
        private static readonly datPedidoInsumos _instancia = new datPedidoInsumos();
        public static datPedidoInsumos Instancia => _instancia;

        public DataTable ListarInsumosActivos()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("mant.usp_Insumo_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@soloActivos", 1);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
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

        public List<entPedidoInsumos> ListarPedidosInsumos()
        {
            var lista = new List<entPedidoInsumos>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("core.usp_PedidoInsumos_Listar", cn))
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

        public bool AnularPedidoInsumos(int idPedidoInsumos)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE core.PedidoInsumos SET estado = 'Anulado' WHERE idPedidoInsumos = @id AND estado = 'Pendiente'", cn))
            {
                cmd.Parameters.AddWithValue("@id", idPedidoInsumos);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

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
                        int idNota;
                        using (SqlCommand cmd = new SqlCommand("core.usp_NotaInsumos_Registrar", cn, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@idPedidoInsumos", nota.idPedidoInsumos);
                            cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                            idNota = Convert.ToInt32(cmd.ExecuteScalar());
                        }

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

                            if (d.cantidadRecibida > 0)
                            {
                                using (SqlCommand cmdStk = new SqlCommand(
                                    "UPDATE mant.Insumo SET stockCocina = stockCocina + @cant WHERE idInsumo = @idIns", cn, tx))
                                {
                                    cmdStk.Parameters.AddWithValue("@cant", d.cantidadRecibida);
                                    cmdStk.Parameters.AddWithValue("@idIns", d.idInsumo);
                                    cmdStk.ExecuteNonQuery();
                                }
                            }
                        }

                        using (SqlCommand cmdPed = new SqlCommand(
                            "UPDATE core.PedidoInsumos SET estado = 'Atendido' WHERE idPedidoInsumos = @id", cn, tx))
                        {
                            cmdPed.Parameters.AddWithValue("@id", nota.idPedidoInsumos);
                            cmdPed.ExecuteNonQuery();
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
    }
}
