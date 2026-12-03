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
            RegistrarPreparacionConConsumo(prep, null);
        }

        public void RegistrarPreparacionConConsumo(ent_Preparacion prep, Dictionary<int, decimal> insumosUsados)
        {
            if (prep.idPedido <= 0)
                throw new Exception("Debe seleccionar un Pedido válido.");
            if (prep.idUsuario <= 0)
                throw new Exception("Debe seleccionar un Usuario responsable.");

            dat_Preparacion.Instancia.RegistrarPreparacionConConsumo(prep, insumosUsados);
        }

        public void CambiarEstadoPreparacion(int idPreparacion, string nuevoEstado)
        {
            if (idPreparacion <= 0)
                throw new Exception("Seleccione una orden de preparación registrada.");
            if (string.IsNullOrWhiteSpace(nuevoEstado))
                throw new Exception("Seleccione un estado válido.");

            dat_Preparacion.Instancia.CambiarEstadoPreparacion(idPreparacion, nuevoEstado);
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
            dtResultado.Columns.Add("StockCocina", typeof(decimal));
            dtResultado.Columns.Add("CantidadUsar", typeof(decimal));
            dtResultado.Columns.Add("Disponibilidad", typeof(string));

            DataTable dtInsumos = dat_Preparacion.Instancia.ListarInsumosStock();
            foreach (DataRow insRow in dtInsumos.Rows)
            {
                int idInsumo = Convert.ToInt32(insRow["idInsumo"]);
                string nombre = insRow["nombre"].ToString();
                string unidad = insRow["unidadMedida"].ToString();
                decimal stockCocina = Convert.ToDecimal(insRow["stockCocina"]);
                string disp = stockCocina.ToString("N2") + " / 0";

                dtResultado.Rows.Add(idInsumo, nombre, unidad, stockCocina, 0m, disp);
            }

            return dtResultado;
        }
    }
}