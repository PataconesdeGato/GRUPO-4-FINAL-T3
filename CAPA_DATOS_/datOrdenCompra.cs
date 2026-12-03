using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CAPA_ENTDIDAD_;

namespace CAPA_DATOS_
{
    /// <summary>
    /// Acceso a datos para Órdenes de Compra (core.OrdenCompra y core.DetalleOrdenCompra).
    /// </summary>
    public class datOrdenCompra
    {
        private static readonly datOrdenCompra _instancia = new datOrdenCompra();
        public static datOrdenCompra Instancia => _instancia;

        public DataTable ListarInsumosBajoMinimo()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT idInsumo, codigo, nombre, unidadMedida, stockAlmacen, stockMinimo
                FROM mant.Insumo
                WHERE estado = 1 AND stockAlmacen <= stockMinimo
                ORDER BY nombre", cn))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public List<entOrdenCompra> ListarOrdenesCompra()
        {
            var lista = new List<entOrdenCompra>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("core.usp_OrdenCompra_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entOrdenCompra
                        {
                            idOrdenCompra = Convert.ToInt32(dr["idOrdenCompra"]),
                            fecha = Convert.ToDateTime(dr["fecha"]),
                            fechaEstimadaEntrega = dr["fechaEstimadaEntrega"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["fechaEstimadaEntrega"]),
                            idProveedor = Convert.ToInt32(dr["idProveedor"]),
                            proveedor = dr["proveedor"].ToString(),
                            idUsuario = Convert.ToInt32(dr["idUsuario"]),
                            total = Convert.ToDecimal(dr["total"]),
                            estado = dr["estado"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public List<entDetalleOrdenCompra> ListarDetalleOrdenCompra(int idOrdenCompra)
        {
            var lista = new List<entDetalleOrdenCompra>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("core.usp_DetalleOrdenCompra_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idOrdenCompra", idOrdenCompra);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entDetalleOrdenCompra
                        {
                            idDetalleOrdenCompra = Convert.ToInt32(dr["idDetalleOrdenCompra"]),
                            idOrdenCompra = Convert.ToInt32(dr["idOrdenCompra"]),
                            idInsumo = Convert.ToInt32(dr["idInsumo"]),
                            insumo = dr["insumo"].ToString(),
                            cantidad = Convert.ToDecimal(dr["cantidad"]),
                            precioUnitario = Convert.ToDecimal(dr["precioUnitario"]),
                            cantidadRecibida = Convert.ToDecimal(dr["cantidadRecibida"])
                        });
                    }
                }
            }
            return lista;
        }

        public int RegistrarOrdenCompra(entOrdenCompra oc)
        {
            int idUsuario = oc.idUsuario > 0 ? oc.idUsuario : Conexion.Instancia.ObtenerIdUsuarioActivo();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        int idOrden;
                        using (SqlCommand cmd = new SqlCommand("core.usp_OrdenCompra_Registrar", cn, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@fechaEstimadaEntrega",
                                (object)oc.fechaEstimadaEntrega ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@idProveedor", oc.idProveedor);
                            cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                            cmd.Parameters.AddWithValue("@total", oc.total);
                            idOrden = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        foreach (var det in oc.Detalles)
                        {
                            using (SqlCommand cmdDet = new SqlCommand("core.usp_DetalleOrdenCompra_Registrar", cn, tx))
                            {
                                cmdDet.CommandType = CommandType.StoredProcedure;
                                cmdDet.Parameters.AddWithValue("@idOrdenCompra", idOrden);
                                cmdDet.Parameters.AddWithValue("@idInsumo", det.idInsumo);
                                cmdDet.Parameters.AddWithValue("@cantidad", det.cantidad);
                                cmdDet.Parameters.AddWithValue("@precioUnitario", det.precioUnitario);
                                cmdDet.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return idOrden;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public bool AnularOrdenCompra(int idOrdenCompra)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                cn.Open();
                using (SqlCommand cmdChk = new SqlCommand(
                    "SELECT COUNT(*) FROM core.IngresoInsumos WHERE idOrdenCompra = @id AND estado = 'Registrado'", cn))
                {
                    cmdChk.Parameters.AddWithValue("@id", idOrdenCompra);
                    int ingresosVigentes = Convert.ToInt32(cmdChk.ExecuteScalar());
                    if (ingresosVigentes > 0)
                        throw new Exception("La orden tiene ingresos vigentes y no puede anularse.");
                }

                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE core.OrdenCompra SET estado = 'Anulada' WHERE idOrdenCompra = @id AND estado = 'Emitida'", cn))
                {
                    cmd.Parameters.AddWithValue("@id", idOrdenCompra);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
