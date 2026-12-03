using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using CAPA_ENTDIDAD_;

namespace CAPA_DATOS_
{
    public class datReserva
    {
        #region singleton
        private static readonly datReserva _instancia = new datReserva();

        public static datReserva Instancia
        {
            get { return datReserva._instancia; }
        }
        #endregion singleton

        #region metodos

        // Vista principal: mesas activas y si están ocupadas en la fecha (hoy por defecto)
        public List<entMesaEstado> ListarEstadoMesasHoy(DateTime? fecha = null)
        {
            SqlCommand cmd = null;
            List<entMesaEstado> lista = new List<entMesaEstado>();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("core.usp_Reserva_EstadoMesasHoy", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@fechaHoy", fecha.HasValue ? (object)fecha.Value.Date : DBNull.Value);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        entMesaEstado m = new entMesaEstado();
                        m.IdMesa = Convert.ToInt32(dr["idMesa"]);
                        m.Numero = Convert.ToInt32(dr["numero"]);
                        m.Capacidad = Convert.ToInt32(dr["capacidad"]);
                        m.Ubicacion = dr["ubicacion"] == DBNull.Value ? null : dr["ubicacion"].ToString();
                        m.Estado = Convert.ToBoolean(dr["estado"]);
                        m.OcupadaHoy = Convert.ToInt32(dr["ocupadaHoy"]) == 1;
                        lista.Add(m);
                    }
                }
            }
            catch (SqlException e) { throw Traducir(e); }
            finally { CerrarConexion(cmd); }
            return lista;
        }

        // Reservas de una mesa en una fecha (hoy por defecto)
        public List<entReservaMesaDia> ListarReservasPorMesaYFecha(int idMesa, DateTime? fecha = null)
        {
            SqlCommand cmd = null;
            List<entReservaMesaDia> lista = new List<entReservaMesaDia>();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("core.usp_Reserva_ListarPorMesaYFecha", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idMesa", idMesa);
                cmd.Parameters.AddWithValue("@fecha", fecha.HasValue ? (object)fecha.Value.Date : DBNull.Value);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        entReservaMesaDia r = new entReservaMesaDia();
                        r.IdReserva = Convert.ToInt32(dr["idReserva"]);
                        r.CodigoVale = dr["codigoVale"].ToString();
                        r.DocumentoIdentidad = dr["documentoIdentidad"].ToString();
                        r.Cliente = dr["cliente"].ToString();
                        r.NumeroComensales = Convert.ToInt32(dr["numeroComensales"]);
                        r.Horario = dr["horario"].ToString();
                        r.FechaHoraInicio = Convert.ToDateTime(dr["fechaHoraInicio"]);
                        r.FechaHoraFin = Convert.ToDateTime(dr["fechaHoraFin"]);
                        r.Estado = dr["estado"].ToString();
                        r.EsPrincipal = Convert.ToBoolean(dr["esPrincipal"]);
                        r.TotalMesasFusionadas = Convert.ToInt32(dr["totalMesasFusionadas"]);
                        r.PuedeAnular = Convert.ToInt32(dr["puedeAnular"]) == 1;
                        lista.Add(r);
                    }
                }
            }
            catch (SqlException e) { throw Traducir(e); }
            finally { CerrarConexion(cmd); }
            return lista;
        }

        // Mesas libres durante TODO el rango [inicio, fin)
        public List<entMesas> ListarMesasDisponibles(DateTime fechaHoraInicio, DateTime fechaHoraFin)
        {
            SqlCommand cmd = null;
            List<entMesas> lista = new List<entMesas>();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("core.usp_Reserva_MesasDisponibles", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@fechaHoraInicio", SqlDbType.DateTime2).Value = fechaHoraInicio;
                cmd.Parameters.Add("@fechaHoraFin", SqlDbType.DateTime2).Value = fechaHoraFin;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        entMesas m = new entMesas();
                        m.IdMesa = Convert.ToInt32(dr["idMesa"]);
                        m.Numero = Convert.ToInt32(dr["numero"]);
                        m.Capacidad = Convert.ToInt32(dr["capacidad"]);
                        m.Ubicacion = dr["ubicacion"] == DBNull.Value ? null : dr["ubicacion"].ToString();
                        m.Estado = Convert.ToBoolean(dr["estado"]);
                        lista.Add(m);
                    }
                }
            }
            catch (SqlException e) { throw Traducir(e); }
            finally { CerrarConexion(cmd); }
            return lista;
        }

        // Registra la reserva con 1 o varias mesas (fusión atómica en el SP).
        // Completa IdReserva y CodigoVale en el objeto recibido.
        public Boolean RegistrarReserva(entReserva res)
        {
            SqlCommand cmd = null;
            Boolean registra = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("core.usp_Reserva_Registrar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idCliente", res.IdCliente);
                cmd.Parameters.AddWithValue("@numeroComensales", res.NumeroComensales);
                cmd.Parameters.Add("@fechaHoraInicio", SqlDbType.DateTime2).Value = res.FechaHoraInicio;
                cmd.Parameters.Add("@fechaHoraFin", SqlDbType.DateTime2).Value = res.FechaHoraFin;
                cmd.Parameters.AddWithValue("@idsMesas", string.Join(",", res.IdsMesas));
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        res.IdReserva = Convert.ToInt32(dr["idReserva"]);
                        res.CodigoVale = dr["codigoVale"].ToString();
                        res.Estado = "Registrada";
                        registra = true;
                    }
                }
            }
            catch (SqlException e) { throw Traducir(e); }
            finally { CerrarConexion(cmd); }
            return registra;
        }

        // Registrada -> Atendida
        public Boolean MarcarLlegada(int idReserva)
        {
            return EjecutarSoloId("core.usp_Reserva_MarcarLlegada", idReserva);
        }

        // Registrada -> Anulada (solo tras 15 min de retraso; lo valida el SP)
        public Boolean AnularReserva(int idReserva)
        {
            return EjecutarSoloId("core.usp_Reserva_Anular", idReserva);
        }

        // Validación de vale para Venta a Pedido
        public DataRow BuscarReservaPorCodigoParaVenta(string codigoVale)
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT TOP 1 r.idReserva, r.codigoVale, r.idCliente, c.nombres AS cliente,
                       rm.idMesa, m.numero AS numeroMesa, r.estado
                FROM core.Reserva r
                INNER JOIN mant.Cliente c ON c.idCliente = r.idCliente
                INNER JOIN core.ReservaMesa rm ON rm.idReserva = r.idReserva AND rm.esPrincipal = 1
                INNER JOIN mant.Mesa m ON m.idMesa = rm.idMesa
                WHERE r.codigoVale = @codigo", cn))
            {
                da.SelectCommand.Parameters.AddWithValue("@codigo", codigoVale.Trim());
                da.Fill(dt);
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        #endregion metodos

        #region auxiliares
        private Boolean EjecutarSoloId(string procedimiento, int idReserva)
        {
            SqlCommand cmd = null;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand(procedimiento, cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idReserva", idReserva);
                cn.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (SqlException e) { throw Traducir(e); }
            finally { CerrarConexion(cmd); }
        }

        private static void CerrarConexion(SqlCommand cmd)
        {
            if (cmd != null && cmd.Connection != null)
            {
                cmd.Connection.Close();
            }
        }

        private static Exception Traducir(SqlException e)
        {
            if ((e.Number >= 50030 && e.Number <= 50036) ||
                (e.Number >= 50040 && e.Number <= 50042))
                return new Exception(e.Message);
            return e;
        }
        #endregion auxiliares
    }
}
