using System;
using System.Collections.Generic;
using System.Data;
using CAPA_ENTDIDAD_;
using CAPA_DATOS_;

namespace CAPA_LOGICA_
{
    public class log_Preparacion
    {
        private static readonly log_Preparacion _instancia = new log_Preparacion();
        public static log_Preparacion Instancia
        {
            get { return log_Preparacion._instancia; }
        }

        public List<ent_Preparacion> ListarPreparacion()
        {
            return dat_Preparacion.Instancia.ListarPreparacion();
        }

        public void RegistrarPreparacion(ent_Preparacion prep)
        {
            if (prep.idPedido <= 0)
                throw new Exception("Debe seleccionar un Pedido válido.");
            if (prep.idUsuario <= 0)
                throw new Exception("Debe seleccionar un Usuario responsable.");

            dat_Preparacion.Instancia.RegistrarPreparacion(prep);
        }

        public DataTable CargarPedidos()
        {
            return dat_Preparacion.Instancia.CargarPedidos();
        }

        public DataTable ListarDetallePedido(int idPedido)
        {
            return dat_Preparacion.Instancia.ListarDetallePedido(idPedido);
        }

        public DataTable CargarChefs()
        {
            return dat_Preparacion.Instancia.CargarChefs();
        }

        public DataTable CargarUsuarios()
        {
            return dat_Preparacion.Instancia.CargarUsuarios();
        }

        public DataTable ListarInsumosCombo()
        {
            return dat_Preparacion.Instancia.ListarInsumosStock();
        }

        public DataTable ObtenerInsumosPorPedido(int idPedido)
        {
            DataTable dtResultado = new DataTable();
            dtResultado.Columns.Add("idInsumo", typeof(int));
            dtResultado.Columns.Add("Insumo", typeof(string));
            dtResultado.Columns.Add("Unidad", typeof(string));
            dtResultado.Columns.Add("CantidadRequerida", typeof(decimal));
            dtResultado.Columns.Add("StockDisponible", typeof(decimal));
            dtResultado.Columns.Add("EstadoStock", typeof(string));

            DataTable dtDetallePedido = dat_Preparacion.Instancia.ListarDetallePedido(idPedido);
            DataTable dtRecetas = dat_Preparacion.Instancia.ListarRecetas();
            DataTable dtInsumos = dat_Preparacion.Instancia.ListarInsumosStock();

            Dictionary<int, decimal> requeridos = new Dictionary<int, decimal>();

            foreach (DataRow pedRow in dtDetallePedido.Rows)
            {
                int idProducto = Convert.ToInt32(pedRow["idProducto"]);
                int cantPlatos = Convert.ToInt32(pedRow["cantidad"]);

                DataRow[] recetasProd = dtRecetas.Select("idProducto = " + idProducto);
                if (recetasProd.Length > 0)
                {
                    int idReceta = Convert.ToInt32(recetasProd[0]["idReceta"]);
                    DataTable dtRecDet = dat_Preparacion.Instancia.ListarRecetaDetalle(idReceta);

                    foreach (DataRow rdRow in dtRecDet.Rows)
                    {
                        int idInsumo = Convert.ToInt32(rdRow["idInsumo"]);
                        decimal cantPorPlato = Convert.ToDecimal(rdRow["cantidad"]);
                        decimal totalInsumo = cantPlatos * cantPorPlato;

                        if (requeridos.ContainsKey(idInsumo))
                            requeridos[idInsumo] += totalInsumo;
                        else
                            requeridos[idInsumo] = totalInsumo;
                    }
                }
            }

            foreach (var item in requeridos)
            {
                DataRow[] insRows = dtInsumos.Select("idInsumo = " + item.Key);
                if (insRows.Length > 0)
                {
                    string nombre = insRows[0]["nombre"].ToString();
                    string unidad = insRows[0]["unidadMedida"].ToString();
                    decimal stockCocina = Convert.ToDecimal(insRows[0]["stockCocina"]);
                    string estado = stockCocina >= item.Value ? "OK" : "Falta Stock";

                    dtResultado.Rows.Add(item.Key, nombre, unidad, item.Value, stockCocina, estado);
                }
            }

            return dtResultado;
        }
    }
}