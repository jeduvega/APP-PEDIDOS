using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Pedidos.Helpers.Animaciones
{
    public static class AnimacionesRuta
    {
        public static async Task Presentacion(VisualElement vElement)
        {
            await vElement.FadeTo(.8, 500, Easing.Linear);
            await Task.Delay(500);
            await vElement.FadeTo(0, 500, Easing.Linear);
        }
    }
}
