using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context.ServidorModels.Enums;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class InventarioDb
    {
        public int InventarioId { get; set; }
        public int UsuarioId { get; set; }
        public short EquipoId { get; set; }
        public short BodegaId { get; set; }
        public TipoInventario TipoInventario { get; set; }
        public short MotivoId { get; set; }
        public string Observacion { get; set; }
        public DateTime FechaInventario { get; set; }
        public bool Contado { get; set; }
        public bool Recontado { get; set; }
        public EstadoInventario Estado { get; set; }
        public ICollection<InventarioDetalleDb> Detalle { get; set; }

        //Parametros empresa
        public ParamsEmpresa ParametrosEmpresa { get; set; }
    }
}