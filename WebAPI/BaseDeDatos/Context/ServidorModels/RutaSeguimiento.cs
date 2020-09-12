using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class RutaSeguimiento
    {
        public int TotalClientes { get; set; }
        public int ClientesVisitados { get; set; }
        public int Pendientes { get; set; }
        public int ClientesPendientes => TotalClientes - ClientesVisitados;
        public double PorcetajeRuta => ClientesVisitados == 0 ? 0 : ClientesVisitados / TotalClientes;
    }
}