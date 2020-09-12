using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Pedidos.Helpers.Animaciones
{
    public static class AnimacionesGenerales
    {
        public static async Task AnimarInfoContainer(VisualElement[] informacion, bool cerrar, VisualElement principal = null)
        {

            if (cerrar)
            {
                await informacion[2].FadeTo(0, 500, Easing.Linear);
                await informacion[1].FadeTo(0, 500, Easing.Linear);
                await informacion[0].FadeTo(0, 500, Easing.Linear);
                await principal.FadeTo(1, 500, Easing.Linear);
                informacion[0].IsVisible = false;

                return;
            }

            informacion[0].IsVisible = true;
            await informacion[0].FadeTo(1, 500, Easing.Linear);
            await informacion[1].FadeTo(1, 500, Easing.Linear);
            await informacion[2].FadeTo(1, 500, Easing.Linear);
        }
    }
}
