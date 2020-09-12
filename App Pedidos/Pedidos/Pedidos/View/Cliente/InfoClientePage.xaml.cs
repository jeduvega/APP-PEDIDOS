using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;
using Pedidos.Services;
using Pedidos.View.Pedido;

namespace Pedidos.View.Cliente
{
    using Pedidos.Helpers.Herramientas;
    using Pedidos.LocalServices;
    using Pedidos.Sqlite;
    using Xamarin.Forms;

    public partial class InfoClientePage : BasePage
    {
        #region Variables

        private readonly ClienteService _clienteService;
        private readonly RegistrosParaServidorLocalService _registrosParaServidorService;
        

        #endregion

        private bool _setLoadingScreen;
        public bool SetloadingScreen
        {
            get => _setLoadingScreen;
            set
            {
                _setLoadingScreen = value;

                LoadingContainer.IsVisible = value;
                Loading.IsRunning = value;
            }
        }

        public InfoClientePage(ClienteMovil infoCliente, bool checkData = false)
        {
            InitializeComponent();
            
            _clienteService = new ClienteService(App.LocalData.Servidor);
            _registrosParaServidorService = new RegistrosParaServidorLocalService();
            _cliente = infoCliente;

            if (checkData)
            {
                fabBtnPedido.IsVisible = false;
            }

            CargarDatos();
        }

        private readonly ClienteMovil _cliente;

        private async void CargarDatos()
        {
            try
            {
                var datosCliente = await _clienteService.GetClienteData(_cliente.TipoDocumento,
                                                                _cliente.DepartamentoId,
                                                                _cliente.CiudadId,
                                                                _cliente.BarrioId ?? 0,
                                                                _cliente.RegimenId,
                                                                _cliente.TipoContribuyenteId);

                Device.BeginInvokeOnMainThread(() =>
                {
                    //Datos Personales
                    lblNombre.Text = string.IsNullOrEmpty(_cliente.PrimerNombre) ? "" : _cliente.PrimerNombre + (string.IsNullOrEmpty(_cliente.SegundoNombre) ? "" : _cliente.SegundoNombre);
                    lblApellido.Text = string.IsNullOrEmpty(_cliente.PrimerApellido) ? "" : _cliente.PrimerApellido + (string.IsNullOrEmpty(_cliente.SegundoApellido) ? "" : _cliente.SegundoApellido);
                    lblDocumentoIdentidad.Text = datosCliente.TipoDocumento;
                    lblNroDocumento.Text = string.IsNullOrEmpty(_cliente.NoIdentificacion) ? "" : _cliente.NoIdentificacion;
                    lblTelefono.Text = string.IsNullOrEmpty(_cliente.Telefono) ? "" : _cliente.Telefono;
                    lblEmail.Text = string.IsNullOrEmpty(_cliente.Email) ? "" : _cliente.Email;

                    //Datos de ubicacion
                    lblPais.Text = "Colombia";
                    lblDepartamento.Text = datosCliente.Departamento;
                    lblCiudad.Text = datosCliente.Ciudad;
                    lblBarrio.Text = string.IsNullOrEmpty(datosCliente.Barrio) ? "No registrado" : datosCliente.Barrio;
                    lblDireccion.Text = string.IsNullOrEmpty(_cliente.Direccion) ? "" : _cliente.Direccion;

                    //Datos empresariales
                    lblRegimen.Text = datosCliente.Regimen;
                    lblTContribuyente.Text = datosCliente.TipoContribuyente;
                    lblJornada.Text = _cliente.Jornada == 1 ? "Mañana" : "Tarde";
                    lblAlias.Text = string.IsNullOrEmpty(_cliente.Alias) ? "" : _cliente.Alias;
                });
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Ocurrió un error al cargar los datos: {ex.Message}", "Ok");
                SeguimientoDeErrores.AddEntry(ex);
            }
        }

        private async void personalData_OnTapped(object sender, EventArgs e)
        {
            try
            {
                personalData.IsVisible = !personalData.IsVisible;

                if (personalData.IsVisible)
                {
                    await Task.WhenAll(AnimacionCadena(rotarImg));
                    return;
                }

                if (!personalData.IsVisible) await Task.WhenAll(PosicionInicial(rotarImg));
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Ocurrió un error al presionar la pestaña de datos personales: {ex.Message}", "Ok");
                SeguimientoDeErrores.AddEntry(ex);
            }
        }

        private async void locationData_OnTapped(object sender, EventArgs e)
        {
            try
            {
                locationData.IsVisible = !locationData.IsVisible;

                if (locationData.IsVisible)
                {
                    await Task.WhenAll(AnimacionCadena(rotarImg1));
                    return;
                }

                if (!locationData.IsVisible) await Task.WhenAll(PosicionInicial(rotarImg1));
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Ocurrió un error al presionar la pestaña de ubicacion: {ex.Message}", "Ok");
                SeguimientoDeErrores.AddEntry(ex);
            }

        }

        private async void fiscalData_OnTapped(object sender, EventArgs e)
        {
            try
            {
                fiscalData.IsVisible = !fiscalData.IsVisible;

                if (fiscalData.IsVisible)
                {
                    await Task.WhenAll(AnimacionCadena(rotarImg2));
                    return;
                }

                if (!fiscalData.IsVisible) await Task.WhenAll(PosicionInicial(rotarImg2));
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Ocurrió un error al presionar la pestaña de datos fiscales: {ex.Message}", "Ok");
                SeguimientoDeErrores.AddEntry(ex);
            }
        }

        private async Task AnimacionCadena(VisualElement element)
        {
            await element.RotateTo(180, 80, Easing.Linear);
        }

        private async Task PosicionInicial(VisualElement element)
        {
            await element.RotateTo(0, 80, Easing.Linear);
        }

        private async void PedidoCliente_OnClicked(object sender, EventArgs e)
        {
            try
            {
                if (App.LocalData.Servidor && _registrosParaServidorService.CheckLocalData())
                {
                    await DisplayAlert("Alerta", "Hay registros locales pendientes por subir.\nDirijase a Configuración y suba los registros pendientes antes de trabajar en modo servidor", "Ok");
                    return;
                }

                await Navigation.PushAsync(new NuevoPedidoPage(_cliente));
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Ocurrió un error al presionar el boton de pedido: {ex.Message}", "Ok");
                SeguimientoDeErrores.AddEntry(ex);
            }

        }
    }
}
