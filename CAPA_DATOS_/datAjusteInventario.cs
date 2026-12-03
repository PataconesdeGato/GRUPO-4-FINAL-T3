using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CAPA_ENTDIDAD_;

namespace CAPA_DATOS_
{
    /// <summary>
    /// Acceso a datos para Ajustes de Inventario y autorización de Reportes de Diferencias.
    /// </summary>
    public class datAjusteInventario
    {
        private static readonly datAjusteInventario _instancia = new datAjusteInventario();
        public static datAjusteInventario Instancia => _instancia;

        public List<entReporteDiferencias> ListarReportesDiferencias()
        {
            var lista = new List<entReporteDiferencias>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("core.usp_ReporteDiferencias_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new entReporteDiferencias
                        {
                            idReporteDiferencias = Convert.ToInt32(dr["idReporteDiferencias"]),
                            idInventarioFisico = Convert.ToInt32(dr["idInventarioFisico"]),
                            fecha = Convert.ToDateTime(dr["fecha"]),
                            idUsuario = Convert.ToInt32(dr["idUsuario"]),
                            idUsuarioAdministrador = dr["idUsuarioAdministrador"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["idUsuarioAdministrador"]),
                            fechaRevision = dr["fechaRevision"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["fechaRevision"]),
                            decision = dr["decision"] == DBNull.Value ? null : dr["decision"].ToString(),
                            observacion = dr["observacion"] == DBNull.Value ? "" : dr["observacion"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public DataTable ListarDetalleDiferencias(int idInventarioFisico)
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT d.idInsumo, i.nombre AS insumo, i.stockAlmacen, d.stockRegistrado, d.stockContado,
                       (d.stockContado - d.stockRegistrado) AS diferencia, ISNULL(d.causa, '') AS causa
                FROM core.DetalleInventario d
                INNER JOIN mant.Insumo i ON i.idInsumo = d.idInsumo
                WHERE d.idInventarioFisico = @idInv AND d.stockContado <> d.stockRegistrado", cn))
            {
                da.SelectCommand.Parameters.AddWithValue("@idInv", idInventarioFisico);
                da.Fill(dt);
            }
            return dt;
        }

        public void AutorizarReporte(int idReporteDiferencias, string observacion)
        {
            int idAdmin = Conexion.Instancia.ObtenerIdUsuarioActivo();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand(@"
                UPDATE core.ReporteDiferencias
                SET idUsuarioAdministrador = @idAdmin,
                    fechaRevision = SYSDATETIME(),
                    decision = 'AjusteAutorizado',
                    observacion = ISNULL(@obs, observacion)
                WHERE idReporteDiferencias = @idRep", cn))
            {
                cmd.Parameters.AddWithValue("@idAdmin", idAdmin);
                cmd.Parameters.AddWithValue("@obs", string.IsNullOrWhiteSpace(observacion) ? (object)DBNull.Value : observacion);
                cmd.Parameters.AddWithValue("@idRep", idReporteDiferencias);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable ListarAjustes(DateTime? desde = null, DateTime? hasta = null, int? idInsumo = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT a.idAjusteInventario, a.fecha, a.idInsumo, i.nombre AS insumo,
                       a.cantidad, a.motivo, u.usuario AS autorizadoPor, a.estado
                FROM core.AjusteInventario a
                INNER JOIN mant.Insumo i ON i.idInsumo = a.idInsumo
                INNER JOIN mant.Usuario u ON u.idUsuario = a.idUsuarioAutoriza
                WHERE (@desde IS NULL OR CAST(a.fecha AS DATE) >= @desde)
                  AND (@hasta IS NULL OR CAST(a.fecha AS DATE) <= @hasta)
                  AND (@idIns IS NULL OR a.idInsumo = @idIns)
                ORDER BY a.idAjusteInventario DESC", cn))
            {
                da.SelectCommand.Parameters.AddWithValue("@desde", (object)desde?.Date ?? DBNull.Value);
                da.SelectCommand.Parameters.AddWithValue("@hasta", (object)hasta?.Date ?? DBNull.Value);
                da.SelectCommand.Parameters.AddWithValue("@idIns", (object)idInsumo ?? DBNull.Value);
                da.Fill(dt);
            }
            return dt;
        }

        public int RegistrarAjuste(entAjusteInventario aj, int idInventarioFisico)
        {
            int idUsuario = aj.idUsuario > 0 ? aj.idUsuario : Conexion.Instancia.ObtenerIdUsuarioActivo();
            int idAutoriza = aj.idUsuarioAutoriza > 0 ? aj.idUsuarioAutoriza : idUsuario;

            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        int idAjuste;
                        using (SqlCommand cmd = new SqlCommand("core.usp_AjusteInventario_Registrar", cn, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@idReporteDiferencias", aj.idReporteDiferencias);
                            cmd.Parameters.AddWithValue("@idInsumo", aj.idInsumo);
                            cmd.Parameters.AddWithValue("@cantidad", aj.cantidad);
                            cmd.Parameters.AddWithValue("@motivo", aj.motivo);
                            cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                            cmd.Parameters.AddWithValue("@idUsuarioAutoriza", idAutoriza);
                            idAjuste = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // Actualizar stock en almacén
                        using (SqlCommand cmdStk = new SqlCommand(@"
                            UPDATE mant.Insumo
                            SET stockAlmacen = CASE WHEN stockAlmacen + @cant >= 0 THEN stockAlmacen + @cant ELSE 0 END
                            WHERE idInsumo = @idIns", cn, tx))
                        {
                            cmdStk.Parameters.AddWithValue("@cant", aj.cantidad);
                            cmdStk.Parameters.AddWithValue("@idIns", aj.idInsumo);
                            cmdStk.ExecuteNonQuery();
                        }

                        // Cerrar InventarioFisico como Ajustado
                        if (idInventarioFisico > 0)
                        {
                            using (SqlCommand cmdInv = new SqlCommand(
                                "UPDATE core.InventarioFisico SET estado = 'Ajustado' WHERE idInventarioFisico = @idInv", cn, tx))
                            {
                                cmdInv.Parameters.AddWithValue("@idInv", idInventarioFisico);
                                cmdInv.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return idAjuste;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public bool AnularAjuste(int idAjusteInventario)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        int idInsumo = 0;
                        decimal cantidad = 0;
                        using (SqlCommand cmdGet = new SqlCommand(
                            "SELECT idInsumo, cantidad, estado FROM core.AjusteInventario WHERE idAjusteInventario = @id", cn, tx))
                        {
                            cmdGet.Parameters.AddWithValue("@id", idAjusteInventario);
                            using (SqlDataReader dr = cmdGet.ExecuteReader())
                            {
                                if (!dr.Read()) throw new Exception("El ajuste no existe.");
                                if (dr["estado"].ToString() == "Anulado")
                                    throw new Exception("El ajuste ya fue anulado.");
                                idInsumo = Convert.ToInt32(dr["idInsumo"]);
                                cantidad = Convert.ToDecimal(dr["cantidad"]);
                            }
                        }

                        using (SqlCommand cmdRev = new SqlCommand(@"
                            UPDATE mant.Insumo
                            SET stockAlmacen = CASE WHEN stockAlmacen - @cant >= 0 THEN stockAlmacen - @cant ELSE 0 END
                            WHERE idInsumo = @idIns", cn, tx))
                        {
                            cmdRev.Parameters.AddWithValue("@cant", cantidad);
                            cmdRev.Parameters.AddWithValue("@idIns", idInsumo);
                            cmdRev.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdAn = new SqlCommand(
                            "UPDATE core.AjusteInventario SET estado = 'Anulado' WHERE idAjusteInventario = @id", cn, tx))
                        {
                            cmdAn.Parameters.AddWithValue("@id", idAjusteInventario);
                            cmdAn.ExecuteNonQuery();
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
