using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;

namespace Pedidos.View.Pedido
{
    public partial class PedidosTabPage : TabbedPage
    {
        public PedidoPage ListaPedidos;
        public TestPage ListaFacturasPagadas;

        public PedidosTabPage()
        {
            Title = "Pedidos";

            //ListaPedidos = new PedidoPage();
            ListaFacturasPagadas = new TestPage();

            Children.Add(ListaPedidos);
            Children.Add(ListaFacturasPagadas);

            CurrentPage = ListaPedidos;
        }

        public void CargarDatosGlobal()
        {
        }
    }
}
