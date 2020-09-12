using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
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
    }
}