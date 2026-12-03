using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CAPA_ENTDIDAD_;

namespace CAPA_DATOS_
{
    /// <summary>
    /// Acceso a datos para Inventario Físico y Reportes de Diferencias.
    /// </summary>
    public class datInventarioFisico
    {
        private static readonly datInventarioFisico _instancia = new datInventarioFisico();
        public static datInventarioFisico Instancia => _instancia;

        public DataTable ListarCategoriasInsumo()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlDataAdapter da = new SqlDataAdapter("mant.usp_CategoriaInsumo_Listar", cn))
            {
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarInsumosParaConteo()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT i.idInsumo, i.nombre, i.idCategoriaInsumo, c.nombre AS categoria, i.stockAlmacen
                FROM mant.Insumo i
                INNER JOIN mant.CategoriaInsumo c ON c.idCategoriaInsumo = i.idCategoriaInsumo
                WHERE i.estado = 1
                ORDER BY i.nombre", cn))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public int ProgramarInventario(DateTime fechaProgramada)
        {
            int idUsuario = Conexion.Instancia.ObtenerIdUsuarioActivo();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("core.usp_InventarioFisico_Registrar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@fechaProgramada", fechaProgramada.Date);
                cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void GuardarConteoYEstado(int idInventarioFisico, List<entDetalleInventario> detalles, string nuevoEstado, bool generarReporte, string observacionReporte = null)
        {
            int idUsuario = Conexion.Instancia.ObtenerIdUsuarioActivo();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmdDel = new SqlCommand(
                            "DELETE FROM core.DetalleInventario WHERE idInventarioFisico = @idInv", cn, tx))
                        {
                            cmdDel.Parameters.AddWithValue("@idInv", idInventarioFisico);
                            cmdDel.ExecuteNonQuery();
                        }

                        foreach (var d in detalles)
                        {
                            using (SqlCommand cmdDet = new SqlCommand("core.usp_DetalleInventario_Registrar", cn, tx))
                            {
                                cmdDet.CommandType = CommandType.StoredProcedure;
                                cmdDet.Parameters.AddWithValue("@idInventarioFisico", idInventarioFisico);
                                cmdDet.Parameters.AddWithValue("@idInsumo", d.idInsumo);
                                cmdDet.Parameters.AddWithValue("@stockRegistrado", d.stockRegistrado);
                                cmdDet.Parameters.AddWithValue("@stockContado", d.stockContado);
                                cmdDet.Parameters.AddWithValue("@causa", string.IsNullOrWhiteSpace(d.causa) ? (object)DBNull.Value : d.causa);
                                cmdDet.ExecuteNonQuery();
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(nuevoEstado))
                        {
                            using (SqlCommand cmdEst = new SqlCommand(@"
                                UPDATE core.InventarioFisico
                                SET estado = @est, fechaRealizacion = SYSDATETIME()
                                WHERE idInventarioFisico = @idInv", cn, tx))
                            {
                                cmdEst.Parameters.AddWithValue("@est", nuevoEstado);
                                cmdEst.Parameters.AddWithValue("@idInv", idInventarioFisico);
                                cmdEst.ExecuteNonQuery();
                            }
                        }

                        if (generarReporte)
                        {
                            using (SqlCommand cmdRep = new SqlCommand("core.usp_ReporteDiferencias_Registrar", cn, tx))
                            {
                                cmdRep.CommandType = CommandType.StoredProcedure;
                                cmdRep.Parameters.AddWithValue("@idInventarioFisico", idInventarioFisico);
                                cmdRep.Parameters.AddWithValue("@idUsuario", idUsuario);
                                cmdRep.Parameters.AddWithValue("@observacion",
                                    string.IsNullOrWhiteSpace(observacionReporte) ? (object)DBNull.Value : observacionReporte);
                                cmdRep.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public bool AnularInventario(int idInventarioFisico)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE core.InventarioFisico SET estado = 'Anulado' WHERE idInventarioFisico = @id AND estado IN ('Programado', 'ConDiferencias')", cn))
            {
                cmd.Parameters.AddWithValue("@id", idInventarioFisico);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
