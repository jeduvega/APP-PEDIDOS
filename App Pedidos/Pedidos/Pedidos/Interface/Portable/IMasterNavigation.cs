using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.View.MasterPage;

namespace Pedidos.Interface.Portable
{
    public interface IMasterNavigation
    {
        MenuItem PaginaActual { get; set; }
        void NavigateTo(MenuItem menu);
    }
}
