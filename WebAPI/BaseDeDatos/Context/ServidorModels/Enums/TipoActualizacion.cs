using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels.Enums
{
    public enum TipoActualizacion : byte
    {
        Cliente = 1,
        Producto = 2,
        General = 3,
        Lista = 4,
        Canal = 5,
        Evento = 6,
        ListaDetalle = 7,
        EventoDetalle = 8
    }
}