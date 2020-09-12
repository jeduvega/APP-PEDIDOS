using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Pedidos;
using Pedidos.Sqlite;
using Pedidos.Tools;
using Xamarin.Forms;

namespace Pedidos.View.Cliente
{
    public partial class ClienteRutaTabPage : TabbedPage
    {
        public ClientesVisitadosPage ClientesRutaVisitados;
        public ClientesExtraRutaPage ClientesExtraRuta;
        public ClientesRutaDiariaPage ClientesRutaDiaria;
        public ClientesNuevosPage ClientesNuevos;
        private IPedido _pedido;

        public ClienteRutaTabPage(IPedido pedido)
        {
            _pedido = pedido;
            CargarDatos();
        }

        private async void CargarDatos()
        {
            try
            {
                Title = "Sus Clientes";

                ClientesRutaVisitados = new ClientesVisitadosPage(_pedido);
                ClientesExtraRuta = new ClientesExtraRutaPage(_pedido);
                ClientesRutaDiaria = new ClientesRutaDiariaPage(_pedido);
                ClientesNuevos = new ClientesNuevosPage(_pedido);

                Children.Add(ClientesRutaVisitados);
                Children.Add(ClientesExtraRuta);
                Children.Add(ClientesRutaDiaria);
                Children.Add(ClientesNuevos);

                CurrentPage = ClientesRutaVisitados;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Ocurrió un error cargando los datos:\n{ex.Message}", "Ok");
            }
        }
    }
}
