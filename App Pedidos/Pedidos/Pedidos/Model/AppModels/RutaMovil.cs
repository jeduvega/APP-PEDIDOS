using System;
using System.Collections.Generic;
using System.Linq;
using Pedidos.Model.AppModels.Enums;

namespace Pedidos.Model.AppModels
{
    public class RutaMovil
    {
        public short RutaId { get; set; }
        public string Descripcion { get; set; }
        public short ZonaId { get; set; }
        public string ZonaDescripcion { get; set; }
        public int VendedorId { get; set; }
        public short SucursalId { get; set; }
        public int CantidadClientes { get; set; }
        public DiasDeSemana DiasRuta { get; set; }

        public string CadenaDiasRuta => string.Join(", ", DiasDeRuta());

        private List<string> DiasDeRuta()
        {
            var lista = new List<string>();

            if (DiasRuta.Lunes) lista.Add("Lun");
            if (DiasRuta.Martes) lista.Add("Mar");
            if (DiasRuta.Miercoles) lista.Add("Mie");
            if (DiasRuta.Jueves) lista.Add("Jue");
            if (DiasRuta.Viernes) lista.Add("Vie");
            if (DiasRuta.Sabado) lista.Add("Sab");
            if (DiasRuta.Domingo) lista.Add("Dom");


            return lista;
        }
    }
}
