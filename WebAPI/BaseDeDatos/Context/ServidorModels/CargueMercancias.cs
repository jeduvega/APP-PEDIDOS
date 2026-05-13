using System;
using System.Collections.Generic;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class CargueMercancias
    {
        public string NoDocumento { get; set; }
        public int ConductorId { get; set; }
        public DateTime? FechaRevisado { get; set; }
        public DateTime FechaDeSistema { get; set; }
        public bool Revisado { get; set; }
        public int CantidadClientes { get; set; }
        public List<ClientesCargueMercancias> ClientesCargue { get; set; }
    }
}