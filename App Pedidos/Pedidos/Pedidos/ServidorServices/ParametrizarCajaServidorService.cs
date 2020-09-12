using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;
using Pedidos.Model.DBMovil;
using Pedidos.Tools;

namespace Pedidos.ServidorServices
{
    public class ParametrizarCajaServidorService
    {
        public async Task<ParametrizarCajaMovil> GetParametrosEquipo(short equipoId)
        {
            var url = $"WebApi/Vendedores/Consulta/ParametrosEquipo/{equipoId}";
            var pEquipo = await HttpService.GetAsync<ParametrizarCajaMovil>(url);
            return pEquipo;
        }

        public async Task<double> GetValorMinimoPedido()
        {
            var url = $"WebApi/Vendedores/Consulta/VentaMinima/{App.LocalData.IdEquipo}";
            var valorMinimo = await HttpService.GetAsync<double>(url);
            return valorMinimo;
        }

        public async Task<VendedorDb> GetVendedorInfo(int vendedorId)
        {
            var url = $"WebApi/Vendedores/Consulta/Vendedor/{App.LocalData.IdVendedor}";
            var vendedor = await HttpService.GetAsync<VendedorDb>(url);
            return vendedor;
        }

        public async Task<short> GetNroEquipoXImei(string imei)
        {
            var url = $"WebApi/Vendedores/Consulta/NroEquipoImei/{imei}";
            var nroEquipo = await HttpService.GetAsync<short>(url);
            return nroEquipo;
        }
    }
}
