using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;

namespace Pedidos.View.Historico
{
    public partial class HistoricoTabPage : TabbedPage
    {
        public HistoricoPage Historico;
        public FiltrarHistoricoPage FiltrarHistorico;

        public HistoricoTabPage()
        {

            Title = "Historico";

            //Historico = new HistoricoPage();
            //FiltrarHistorico = new FiltrarHistoricoPage();

            Children.Add(Historico);
            Children.Add(FiltrarHistorico);

            CurrentPage = Historico;
        }
    }
}
