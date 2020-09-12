using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.Model.AppModels.Combos;
using Pedidos.Tools;

namespace Pedidos.ServidorServices
{
    public class ComboServidorService : IConnectionCombos
    {
        public async Task<AppCombos> GetAppCombos(int idVendedor)
        {
            var url = $"WebApi/Vendedores/Consulta/Combos/{idVendedor}";
            var combos = await HttpService.GetAsync<AppCombos>(url);

            combos.ComboBarrio = combos.ComboBarrio.OrderBy(x => x.Descripcion).ToList();
            combos.ComboCiudad = combos.ComboCiudad.OrderBy(x => x.Descripcion).ToList();
            combos.ComboContribuyente = combos.ComboContribuyente.OrderBy(x => x.Descripcion).ToList();
            combos.ComboDepartamento = combos.ComboDepartamento.OrderBy(x => x.Descripcion).ToList();
            combos.ComboDocumento = combos.ComboDocumento.OrderBy(x => x.Descripcion).ToList();
            combos.ComboRegimen = combos.ComboRegimen.OrderBy(x => x.Descripcion).ToList();
            combos.ComboRuta = combos.ComboRuta.OrderBy(x => x.Descripcion).ToList();

            return combos;
        }
    }
}
