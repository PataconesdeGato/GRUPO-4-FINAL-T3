using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CAPA_ENTDIDAD_;

namespace CAPA_DATOS_
{
    /// <summary>
    /// Acceso a datos para Salida de Insumos de Almacén hacia Cocina (core.SalidaInsumos y core.DetalleSalida).
    /// </summary>
    public class datSalidaInsumos
    {
        private static readonly datSalidaInsumos _instancia = new datSalidaInsumos();
        public static datSalidaInsumos Instancia => _instancia;

        public void MarcarDesabastecimiento(int idPedidoInsumos)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE core.PedidoInsumos SET estado = 'ConDesabastecimiento' WHERE idPedidoInsumos = @id AND estado = 'Pendiente'", cn))
            {
                cmd.Parameters.AddWithValue("@id", idPedidoInsumos);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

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
                        // Verificar stock suficiente en almacén
                        foreach (var d in sal.Detalles)
                        {
                            using (SqlCommand cmdChk = new SqlCommand(
                                "SELECT stockAlmacen FROM mant.Insumo WHERE idInsumo = @idIns", cn, tx))
                            {
                                cmdChk.Parameters.AddWithValue("@idIns", d.idInsumo);
                                decimal stock = Convert.ToDecimal(cmdChk.ExecuteScalar());
                                if (stock < d.cantidadEntregada)
                                    throw new Exception($"Stock insuficiente en almacén para '{d.insumo}' (Disponible: {stock:N2}, Entregado: {d.cantidadEntregada:N2}).");
                            }
                        }

                        int idSalida;
                        using (SqlCommand cmd = new SqlCommand("core.usp_SalidaInsumos_Registrar", cn, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@idPedidoInsumos", sal.idPedidoInsumos);
                            cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                            idSalida = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // También generamos la NotaInsumos asociada para trazabilidad Cocina-Almacén
                        int idNota;
                        using (SqlCommand cmdNota = new SqlCommand("core.usp_NotaInsumos_Registrar", cn, tx))
                        {
                            cmdNota.CommandType = CommandType.StoredProcedure;
                            cmdNota.Parameters.AddWithValue("@idPedidoInsumos", sal.idPedidoInsumos);
                            cmdNota.Parameters.AddWithValue("@idUsuario", idUsuario);
                            idNota = Convert.ToInt32(cmdNota.ExecuteScalar());
                        }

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

                            using (SqlCommand cmdDetNota = new SqlCommand("core.usp_DetalleNotaInsumos_Registrar", cn, tx))
                            {
                                cmdDetNota.CommandType = CommandType.StoredProcedure;
                                cmdDetNota.Parameters.AddWithValue("@idNotaInsumos", idNota);
                                cmdDetNota.Parameters.AddWithValue("@idInsumo", d.idInsumo);
                                cmdDetNota.Parameters.AddWithValue("@cantidadRecibida", d.cantidadEntregada);
                                cmdDetNota.ExecuteNonQuery();
                            }

                            // Descontar de almacén y sumar a cocina
                            using (SqlCommand cmdStk = new SqlCommand(@"
                                UPDATE mant.Insumo
                                SET stockAlmacen = stockAlmacen - @cant,
                                    stockCocina = stockCocina + @cant
                                WHERE idInsumo = @idIns", cn, tx))
                            {
                                cmdStk.Parameters.AddWithValue("@cant", d.cantidadEntregada);
                                cmdStk.Parameters.AddWithValue("@idIns", d.idInsumo);
                                cmdStk.ExecuteNonQuery();
                            }
                        }

                        using (SqlCommand cmdPed = new SqlCommand(
                            "UPDATE core.PedidoInsumos SET estado = 'Atendido' WHERE idPedidoInsumos = @id", cn, tx))
                        {
                            cmdPed.Parameters.AddWithValue("@id", sal.idPedidoInsumos);
                            cmdPed.ExecuteNonQuery();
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
    }
}
