using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;

namespace Pedidos.View.Cliente
{
    public partial class ClientesTabPage : TabbedPage
    {
        public ClientesPage ClientesPage;
        public ClientesVisitadosPage ClientesVisitados;
        public ClientesRutaDiariaPage ClientesNoVisitados;

        public ClientesTabPage()
        {
            Title = "Clientes";

            //ClientesPage = new ClientesPage();
            //ClientesVisitados= new ClientesVisitadosPage();
            //ClientesNoVisitados = new ClientesRutaDiariaPage();

            Children.Add(ClientesPage);
            Children.Add(ClientesVisitados);
            Children.Add(ClientesNoVisitados);

            CurrentPage = ClientesPage;
        }

        public void CargarDatosGlobal()
        {
        }
    }
}
