using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.View.Cliente;
using Pedidos.View.Historico;
using Pedidos.View.InformacionPersonal;
using Pedidos.View.MetaDiaria;
using Pedidos.View.Configuracion;
using Pedidos.View.Pedido;
using Pedidos.View.Ruta;

namespace Pedidos.View.MasterPage
{
    public class MenuListData : List<MenuItem>
    {
        public MenuListData()
        {
            //Add(new MenuItem()
            //{
            //    Title = "Información Personal",
            //    IconSource = "ic_account_circle_black_24dp",
            //    TargetType = typeof(InformacionPersonalPage)
            //});

            Add(new MenuItem()
            {
                Title = "Pedidos",
                IconSource = "ic_assignment_black_24dp",
                TargetType = typeof(PedidoPage)
            });

            Add(new MenuItem()
            {
                Title = "Rutas",
                IconSource = "ic_map_black_24dp",
                TargetType = typeof(RutaPage)
            });

            Add(new MenuItem()
            {
                Title = "Clientes",
                IconSource = "ic_people_black_24dp",
                TargetType = typeof(ClientesPage)
            });

            Add(new MenuItem()
            {
                Title = "Metas Diarias",
                IconSource = "ic_check_circle_black_24dp",
                TargetType = typeof(MetaDiariaPage)
            });

            Add(new MenuItem()
            {
                Title = "Historico",
                IconSource = "ic_local_library_black_24dp",
                TargetType = typeof(FiltrarHistoricoPage)
            });

            Add(new MenuItem()
            {
                Title = "Configuración",
                IconSource = "ic_settings_black_24dp",
                TargetType = typeof(ParametrizarPage)
            });

            Add(new MenuItem()
            {
                Title = "Cerrar Sesión",
                IconSource = "ic_account_circle_black_24dp"
            });

        }
    }
}
