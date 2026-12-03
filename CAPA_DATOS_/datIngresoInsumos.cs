using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CAPA_ENTDIDAD_;

namespace CAPA_DATOS_
{
    /// <summary>
    /// Acceso a datos para Ingreso de Insumos e Incidencias (core.IngresoInsumos, core.DetalleIngreso, core.Incidencia).
    /// </summary>
    public class datIngresoInsumos
    {
        private static readonly datIngresoInsumos _instancia = new datIngresoInsumos();
        public static datIngresoInsumos Instancia => _instancia;

        public DataTable ListarIngresosConProveedor()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT ing.idIngreso, ing.fecha, ing.idOrdenCompra, p.razonSocial AS proveedor,
                       ing.tipoDocumento, ing.numeroDocumento, ing.estado
                FROM core.IngresoInsumos ing
                INNER JOIN core.OrdenCompra oc ON oc.idOrdenCompra = ing.idOrdenCompra
                INNER JOIN mant.Proveedor p ON p.idProveedor = oc.idProveedor
                ORDER BY ing.idIngreso DESC", cn))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public int RegistrarIngreso(entIngresoInsumos ing)
        {
            int idUsuario = ing.idUsuario > 0 ? ing.idUsuario : Conexion.Instancia.ObtenerIdUsuarioActivo();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        int idIngreso;
                        using (SqlCommand cmd = new SqlCommand("core.usp_IngresoInsumos_Registrar", cn, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@idOrdenCompra", ing.idOrdenCompra);
                            cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                            cmd.Parameters.AddWithValue("@tipoDocumento", ing.tipoDocumento);
                            cmd.Parameters.AddWithValue("@numeroDocumento", ing.numeroDocumento);
                            idIngreso = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        foreach (var det in ing.Detalles)
                        {
                            using (SqlCommand cmdDet = new SqlCommand("core.usp_DetalleIngreso_Registrar", cn, tx))
                            {
                                cmdDet.CommandType = CommandType.StoredProcedure;
                                cmdDet.Parameters.AddWithValue("@idIngreso", idIngreso);
                                cmdDet.Parameters.AddWithValue("@idInsumo", det.idInsumo);
                                cmdDet.Parameters.AddWithValue("@cantidadRecibida", det.cantidadRecibida);
                                cmdDet.Parameters.AddWithValue("@peso", (object)det.peso ?? DBNull.Value);
                                cmdDet.Parameters.AddWithValue("@resultado", det.resultado);
                                cmdDet.ExecuteNonQuery();
                            }

                            if (det.resultado == "Aceptado")
                            {
                                // Aumentar stock en almacén
                                using (SqlCommand cmdStk = new SqlCommand(
                                    "UPDATE mant.Insumo SET stockAlmacen = stockAlmacen + @cant WHERE idInsumo = @idIns", cn, tx))
                                {
                                    cmdStk.Parameters.AddWithValue("@cant", det.cantidadRecibida);
                                    cmdStk.Parameters.AddWithValue("@idIns", det.idInsumo);
                                    cmdStk.ExecuteNonQuery();
                                }

                                // Actualizar cantidadRecibida en DetalleOrdenCompra
                                using (SqlCommand cmdDoc = new SqlCommand(@"
                                    UPDATE core.DetalleOrdenCompra
                                    SET cantidadRecibida = cantidadRecibida + @cant
                                    WHERE idOrdenCompra = @idOC AND idInsumo = @idIns", cn, tx))
                                {
                                    cmdDoc.Parameters.AddWithValue("@cant", det.cantidadRecibida);
                                    cmdDoc.Parameters.AddWithValue("@idOC", ing.idOrdenCompra);
                                    cmdDoc.Parameters.AddWithValue("@idIns", det.idInsumo);
                                    cmdDoc.ExecuteNonQuery();
                                }
                            }
                        }

                        foreach (var inc in ing.Incidencias)
                        {
                            using (SqlCommand cmdInc = new SqlCommand("core.usp_Incidencia_Registrar", cn, tx))
                            {
                                cmdInc.CommandType = CommandType.StoredProcedure;
                                cmdInc.Parameters.AddWithValue("@idIngreso", idIngreso);
                                cmdInc.Parameters.AddWithValue("@idInsumo", inc.idInsumo);
                                cmdInc.Parameters.AddWithValue("@cantidad", inc.cantidad);
                                cmdInc.Parameters.AddWithValue("@motivo", inc.motivo);
                                cmdInc.ExecuteNonQuery();
                            }
                        }

                        // Actualizar estado de la OrdenCompra según lo recibido
                        using (SqlCommand cmdEstOC = new SqlCommand(@"
                            DECLARE @pendientes INT;
                            SELECT @pendientes = COUNT(*)
                            FROM core.DetalleOrdenCompra
                            WHERE idOrdenCompra = @idOC AND cantidadRecibida < cantidad;

                            UPDATE core.OrdenCompra
                            SET estado = CASE WHEN @pendientes = 0 THEN 'Recibida' ELSE 'RecibidaParcial' END
                            WHERE idOrdenCompra = @idOC;", cn, tx))
                        {
                            cmdEstOC.Parameters.AddWithValue("@idOC", ing.idOrdenCompra);
                            cmdEstOC.ExecuteNonQuery();
                        }

                        tx.Commit();
                        return idIngreso;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public bool AnularIngreso(int idIngreso)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        int idOrdenCompra = 0;
                        using (SqlCommand cmdGet = new SqlCommand(
                            "SELECT idOrdenCompra, estado FROM core.IngresoInsumos WHERE idIngreso = @id", cn, tx))
                        {
                            cmdGet.Parameters.AddWithValue("@id", idIngreso);
                            using (SqlDataReader dr = cmdGet.ExecuteReader())
                            {
                                if (!dr.Read()) throw new Exception("El ingreso no existe.");
                                if (dr["estado"].ToString() == "Anulado")
                                    throw new Exception("El ingreso ya se encuentra anulado.");
                                idOrdenCompra = Convert.ToInt32(dr["idOrdenCompra"]);
                            }
                        }

                        var itemsAceptados = new List<Tuple<int, decimal>>();
                        using (SqlCommand cmdDet = new SqlCommand(
                            "SELECT idInsumo, cantidadRecibida FROM core.DetalleIngreso WHERE idIngreso = @id AND resultado = 'Aceptado'", cn, tx))
                        {
                            cmdDet.Parameters.AddWithValue("@id", idIngreso);
                            using (SqlDataReader dr = cmdDet.ExecuteReader())
                            {
                                while (dr.Read())
                                    itemsAceptados.Add(Tuple.Create(Convert.ToInt32(dr["idInsumo"]), Convert.ToDecimal(dr["cantidadRecibida"])));
                            }
                        }

                        // Verificar stock actual cubre lo ingresado
                        foreach (var item in itemsAceptados)
                        {
                            using (SqlCommand cmdStk = new SqlCommand(
                                "SELECT stockAlmacen FROM mant.Insumo WHERE idInsumo = @idIns", cn, tx))
                            {
                                cmdStk.Parameters.AddWithValue("@idIns", item.Item1);
                                decimal stockActual = Convert.ToDecimal(cmdStk.ExecuteScalar());
                                if (stockActual < item.Item2)
                                    throw new Exception("Los insumos ya fueron utilizados; no puede anularse.");
                            }
                        }

                        // Revertir stock y cantidadRecibida en DetalleOrdenCompra
                        foreach (var item in itemsAceptados)
                        {
                            using (SqlCommand cmdRev = new SqlCommand(
                                "UPDATE mant.Insumo SET stockAlmacen = stockAlmacen - @cant WHERE idInsumo = @idIns", cn, tx))
                            {
                                cmdRev.Parameters.AddWithValue("@cant", item.Item2);
                                cmdRev.Parameters.AddWithValue("@idIns", item.Item1);
                                cmdRev.ExecuteNonQuery();
                            }

                            using (SqlCommand cmdRevOC = new SqlCommand(@"
                                UPDATE core.DetalleOrdenCompra
                                SET cantidadRecibida = CASE WHEN cantidadRecibida >= @cant THEN cantidadRecibida - @cant ELSE 0 END
                                WHERE idOrdenCompra = @idOC AND idInsumo = @idIns", cn, tx))
                            {
                                cmdRevOC.Parameters.AddWithValue("@cant", item.Item2);
                                cmdRevOC.Parameters.AddWithValue("@idOC", idOrdenCompra);
                                cmdRevOC.Parameters.AddWithValue("@idIns", item.Item1);
                                cmdRevOC.ExecuteNonQuery();
                            }
                        }

                        using (SqlCommand cmdAn = new SqlCommand(
                            "UPDATE core.IngresoInsumos SET estado = 'Anulado' WHERE idIngreso = @id", cn, tx))
                        {
                            cmdAn.Parameters.AddWithValue("@id", idIngreso);
                            cmdAn.ExecuteNonQuery();
                        }

                        // Recalcular estado de la OrdenCompra
                        using (SqlCommand cmdEstOC = new SqlCommand(@"
                            DECLARE @recibido DECIMAL(12,3);
                            SELECT @recibido = ISNULL(SUM(cantidadRecibida), 0) FROM core.DetalleOrdenCompra WHERE idOrdenCompra = @idOC;
                            UPDATE core.OrdenCompra
                            SET estado = CASE WHEN @recibido = 0 THEN 'Emitida' ELSE 'RecibidaParcial' END
                            WHERE idOrdenCompra = @idOC;", cn, tx))
                        {
                            cmdEstOC.Parameters.AddWithValue("@idOC", idOrdenCompra);
                            cmdEstOC.ExecuteNonQuery();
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
    }
}
