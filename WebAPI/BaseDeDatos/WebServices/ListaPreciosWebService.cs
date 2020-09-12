using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class ListaPreciosWebService
    {
        public List<ListaDePreciosDetalle> GetPreciosCliente(int listaId)
        {
            var fecha = DateTime.Today;


            return new List<ListaDePreciosDetalle>();
        }
    }
}