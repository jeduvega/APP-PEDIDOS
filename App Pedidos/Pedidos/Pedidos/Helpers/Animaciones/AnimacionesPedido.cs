using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels.Enums;
using Xamarin.Forms;

namespace Pedidos.Helpers.Animaciones
{
    public static class AnimacionesPedido
    {
        public static void AnimarModalAgregar(VisualElement[] vElements, bool cerrar = false)
        {
            if (cerrar)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    vElements[0].IsEnabled = false;
                    await vElements[0].FadeTo(0, 500, Easing.Linear);
                    vElements[0].IsVisible = false;
                    vElements[1].IsEnabled = true;
                });

                return;
            }

            Device.BeginInvokeOnMainThread(async () =>
            {
                vElements[1].IsEnabled = false;
                vElements[0].IsVisible = true;
                await vElements[0].FadeTo(1, 500, Easing.Linear);
                vElements[0].IsEnabled = true;
            });
        }

        public static void AnimarModalProductos(VisualElement[] vElements, bool cerrar = false)
        {
            if (cerrar)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    vElements[0].IsEnabled = false;
                    await vElements[0].FadeTo(0, 500, Easing.Linear);
                    vElements[0].IsVisible = false;
                    vElements[1].IsEnabled = true;
                });

                return;
            }

            Device.BeginInvokeOnMainThread(async () =>
            {
                vElements[1].IsEnabled = false;
                vElements[0].IsVisible = true;
                await vElements[0].FadeTo(1, 500, Easing.Linear);
                vElements[0].IsEnabled = true;
            });
        }

        public static void AnimarModalNoCompra(VisualElement[] vElements, bool cerrar = false)
        {
            if (cerrar)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    vElements[0].IsEnabled = false;
                    await vElements[0].FadeTo(0, 500, Easing.Linear);
                    vElements[0].IsVisible = false;
                    vElements[1].IsEnabled = true;
                });

                return;
            }

            Device.BeginInvokeOnMainThread(async () =>
            {
                vElements[1].IsEnabled = false;
                vElements[0].IsVisible = true;
                await vElements[0].FadeTo(1, 500, Easing.Linear);
                vElements[0].IsEnabled = true;
            });
        }

        public static async Task Presentacion(VisualElement[] vElements)
        {
            await vElements[0].FadeTo(1, 500, Easing.Linear);
            await Task.Delay(500);
            await Task.WhenAll(vElements[0].FadeTo(0, 1000, Easing.Linear),
                                vElements[1].FadeTo(1, 400, Easing.Linear));

            vElements[0].IsVisible = false;
        }

        public static async Task RotarFlechaInformacionRuta(VisualElement vElement, bool isRotated = false)
        {
            if (isRotated)
            {
                await vElement.RotateTo(0, 100, Easing.Linear);
                return;
            }

            await vElement.RotateTo(180, 100, Easing.Linear);
        }

        public static void AnimarModalListasClientes(VisualElement[] vElements, bool cerrar = false)
        {
            if (cerrar)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {

                    vElements[0].IsEnabled = false;
                    await vElements[1].FadeTo(0, 500, Easing.Linear);
                    vElements[1].IsVisible = false;
                    await vElements[0].FadeTo(0, 500, Easing.Linear);
                    vElements[0].IsVisible = false;
                    vElements[2].IsEnabled = true;

                });

                return;
            }

            Device.BeginInvokeOnMainThread(async () =>
            {
                vElements[2].IsEnabled = false;
                vElements[0].IsVisible = true;
                await vElements[0].FadeTo(1, 500, Easing.Linear);
                vElements[1].IsVisible = true;
                await vElements[1].FadeTo(1, 500, Easing.Linear);
                vElements[0].IsEnabled = true;
            });
        }

        public static void AnimateModals(VisualElement[] vElements, bool cerrar = false)
        {
            if (cerrar)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {

                    vElements[0].IsEnabled = false;
                    vElements[1].IsEnabled = false;
                    vElements[1].IsVisible = false;
                    await vElements[0].FadeTo(0, 500, Easing.Linear);
                    vElements[0].IsVisible = false;
                    vElements[2].IsEnabled = true;

                });

                return;
            }

            Device.BeginInvokeOnMainThread(async () =>
            {
                vElements[2].IsEnabled = false;
                vElements[0].IsVisible = true;
                await vElements[0].FadeTo(1, 500, Easing.Linear);
                vElements[1].IsVisible = true;
                vElements[1].IsEnabled = true;
                //await vElements[1].FadeTo(1, 500, Easing.Linear);
                vElements[0].IsEnabled = true;
            });
        }

        public static void AnimateAddModal(VisualElement[] vElements, bool cerrar = false)
        {
            if (cerrar)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    vElements[0].IsEnabled = false;
                    vElements[0].IsVisible = false;
                    vElements[1].IsEnabled = true;
                    vElements[1].IsVisible = true;
                });

                return;
            }

            Device.BeginInvokeOnMainThread(() =>
            {
                vElements[1].IsEnabled = false;
                vElements[1].IsVisible = false;
                vElements[0].IsVisible = true;
                vElements[0].IsEnabled = true;
            });
        }
    }
}
