using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.Model.AppModels;
using Pedidos.Tools;
using Plugin.Connectivity;
using SQLite;

namespace Pedidos.ServidorServices
{
    public class RutasServidorService : IConnectionRutas
    {
        public async Task<RutaMovil> CargarRutaDiaria(int vendedorId, int actualDay)
        {
            var url = $"WebApi/Vendedores/Consulta/RutaDiaria/{vendedorId}/{actualDay}";
            var rutaDIaria = await HttpService.GetAsync<RutaMovil>(url);
            return rutaDIaria;
        }

        public async Task<List<RutaMovil>> CargarRutas(int idVendedor, int criterio)
        {
            var url = $"/WebApi/Vendedores/Consulta/RutasVendedor/{idVendedor}/{criterio}/{App.LocalData.SucursalId}";
            var listaRutas = await HttpService.GetAsyncList<RutaMovil>(url);
            return listaRutas;
        }

        public async Task<Tuple<string, string>> GetInfoRuta(short rutaId)
        {
            var url = $"/WebApi/Vendedores/Consulta/InfoRutaZona/{rutaId}";
            var infoRuta = await HttpService.GetAsync<Tuple<string, string>>(url);
            return infoRuta;
        }
    }
}
