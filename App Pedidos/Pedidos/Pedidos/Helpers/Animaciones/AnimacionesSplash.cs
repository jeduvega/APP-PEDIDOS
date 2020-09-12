using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Pedidos.Helpers.Animaciones
{
    public static class AnimacionesSplash
    {
        public static async Task AnimacionSplash(VisualElement vElement)
        {
            //await Task.Delay(100);
            await vElement.FadeTo(1, 800, Easing.Linear);
            //await Task.Delay(200);
        }

        public static async Task AnimacionSplash2(VisualElement[] vElements)
        {
            //await Task.Delay(100);
            await vElements[0].FadeTo(1, 800, Easing.Linear);

            await Task.WhenAll(
            vElements[0].RotateTo(360, 800, Easing.Linear),
                vElements[1].RotateTo(360, 800, Easing.Linear),
            //    //vElements[0].ScaleTo(1.8, 1100, Easing.Linear),
            //    //vElements[1].ScaleTo(1.8, 1100, Easing.Linear),
                vElements[0].FadeTo(0, 800, Easing.Linear),
                vElements[1].FadeTo(1, 800, Easing.Linear)
                );

            //await Task.WhenAll(
            //    vElements[1].ScaleTo(1, 800, Easing.Linear),
            //    vElements[0].ScaleTo(1, 800, Easing.Linear)
            //    );
            //await vElements[0].FadeTo(1, 800, Easing.Linear);
            //await Task.Delay(200);
        }
    }
}
