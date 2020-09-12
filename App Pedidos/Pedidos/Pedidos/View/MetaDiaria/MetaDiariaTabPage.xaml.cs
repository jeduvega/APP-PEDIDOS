using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;

namespace Pedidos.View.MetaDiaria
{
    public partial class MetaDiariaTabPage : TabbedPage
    {
        public MetaDiariaPage MetasDiarias;

        public MetaDiariaTabPage()
        {
            //MetasDiarias = new MetaDiariaPage();

            Children.Add(MetasDiarias);

            CurrentPage = MetasDiarias;
        }
    }
}
