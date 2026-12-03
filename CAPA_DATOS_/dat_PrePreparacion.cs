using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CAPA_ENTDIDAD_;

namespace CAPA_DATOS_
{
    public class dat_PrePreparacion
    {
        private static readonly dat_PrePreparacion _instancia = new dat_PrePreparacion();
        public static dat_PrePreparacion Instancia
        {
            get { return dat_PrePreparacion._instancia; }
        }

        public List<ent_PrePreparacion> ListarPrePreparacion()
        {
            SqlCommand cmd = null;
            List<ent_PrePreparacion> lista = new List<ent_PrePreparacion>();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("core.usp_PrePreparaciones_Listar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ent_PrePreparacion pre = new ent_PrePreparacion();
                    pre.idPrePreparacion = Convert.ToInt32(dr["idPrePreparacion"]);
                    pre.fecha = Convert.ToDateTime(dr["fecha"]);
                    pre.idInsumo = Convert.ToInt32(dr["idInsumo"]);
                    pre.insumo = dr["insumo"].ToString();
                    pre.unidadMedida = dr["unidadMedida"].ToString();
                    pre.cantidad = Convert.ToDecimal(dr["cantidad"]);
                    pre.idUsuario = Convert.ToInt32(dr["idUsuario"]);
                    pre.usuario = dr["usuario"].ToString();
                    pre.observacion = dr["observacion"] == DBNull.Value ? "" : dr["observacion"].ToString();
                    pre.estado = dr["estado"].ToString();
                    lista.Add(pre);
                }
            }
            catch (Exception e) { throw e; }
            finally { if (cmd != null) cmd.Connection.Close(); }
            return lista;
        }

        public Boolean RegistrarPrePreparacion(ent_PrePreparacion pre)
        {
            SqlCommand cmd = null;
            Boolean inserta = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("core.usp_PrePreparaciones_Registrar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idInsumo", pre.idInsumo);
                cmd.Parameters.AddWithValue("@cantidad", pre.cantidad);
                cmd.Parameters.AddWithValue("@idUsuario", pre.idUsuario);
                cmd.Parameters.AddWithValue("@observacion", string.IsNullOrWhiteSpace(pre.observacion) ? (object)DBNull.Value : pre.observacion);
                cn.Open();
                int i = cmd.ExecuteNonQuery();
                if (i > 0) inserta = true;
            }
            catch (Exception e) { throw e; }
            finally { if (cmd != null) cmd.Connection.Close(); }
            return inserta;
        }

        public Boolean CambiarEstadoPrePreparacion(int idPrePreparacion, string nuevoEstado)
        {
            SqlCommand cmd = null;
            Boolean actualiza = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("core.usp_PrePreparaciones_Registrar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idPrePreparacion", idPrePreparacion);
                cmd.Parameters.AddWithValue("@estado", nuevoEstado);
                cn.Open();
                int i = cmd.ExecuteNonQuery();
                if (i > 0) actualiza = true;
            }
            catch (Exception e) { throw e; }
            finally { if (cmd != null) cmd.Connection.Close(); }
            return actualiza;
        }
    }
}