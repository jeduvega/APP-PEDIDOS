using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Pedidos.Helpers.Herramientas;
using Pedidos.Interface.Android;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.View.MasterPage;
using Xamarin.Forms;
using Pedidos.Services;
using Pedidos.ServidorServices;
using Pedidos.Sqlite;
using Pedidos.Tools;
using Plugin.Connectivity;
using Pedidos.Model.AppModels.Enums;

namespace Pedidos.View.Login
{
    public partial class LoginPage : ContentPage
    {
        #region Constructor

        public LoginPage(bool isLogout = false)
        {
            InitializeComponent();


            _syncService = new SyncServidorService();
            _parametrizarLocalService = new ParametrizarLocalService();
            _userService = new UsuarioService();
            _userLocalService = new UsuarioLocalService();
            _rutaService = new RutasService(App.LocalData.Servidor);
            _clienteService = new ClienteService(App.LocalData.Servidor);
            _pCajaLocalService = new ParametrizarCajaLocalService();
            _rutaLocalService = new RutasLocalService();
            _rutaServidorService = new RutasServidorService();
            _loginService = new LoginService();
            _pCajaServidorService = new ParametrizarCajaServidorService();

            NavigationPage.SetHasNavigationBar(this, false);

            if (isLogout)
            {
                txtPass.Focus();
                return;
            }

            if (App.LocalData.IdVendedor == 0)
            {
                txtPass.Focus();
                return;
            }

            //Task.Run(async () => await CargarDatos());
            SesionServidor();
        }

        #endregion

        #region Variables

        private bool _mostrar;

        //Servicios
        private readonly SyncServidorService _syncService;
        private readonly ParametrizarLocalService _parametrizarLocalService;
        private readonly UsuarioService _userService;
        private readonly UsuarioLocalService _userLocalService;
        private readonly RutasService _rutaService;
        private readonly ClienteService _clienteService;
        private readonly ParametrizarCajaLocalService _pCajaLocalService;
        private readonly RutasLocalService _rutaLocalService;
        private readonly RutasServidorService _rutaServidorService;
        private readonly LoginService _loginService;
        private readonly ParametrizarCajaServidorService _pCajaServidorService;

        #endregion

        #region Propiedades

        //Muestra la vista de espera mientras se realiza un proceso y bloquea los elementos detras de ella
        private bool _isLoading;

        public bool IsLoading
        {
            get { return _isLoading; }
            set
            {
                if (Equals(value, _isLoading)) return;

                _isLoading = value;

                Device.BeginInvokeOnMainThread(() =>
                {
                    // Habilitar/Deshabilitar Activity Indicator
                    loadingContainer.IsVisible = value;
                    loading.IsRunning = value;

                    // Habilitar/Deshabilitar Contenedores
                    loginPageContainer.IsEnabled = !value;
                    configContainer.IsEnabled = !value;
                });

            }
        }

        //Cambia el texto del cuadro de dialogo de espera
        private string _textoDeEspera;

        public string TextoDeEspera
        {
            get { return _textoDeEspera; }
            set
            {
                if (Equals(value, _textoDeEspera)) return;

                _textoDeEspera = value;

                textoEspera.Text = value;
            }
        }

        #endregion

        #region Eventos

        protected override bool OnBackButtonPressed()
        {
            base.OnBackButtonPressed();

            try
            {
                if (Device.RuntimePlatform == Device.Android)
                {
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        var result =
                            await
                                DisplayAlert("Alerta", "¿Esta seguro de querer cerrar la aplicación?", "Si",
                                    "No");

                        if (result) DependencyService.Get<IMetodosAndroid>().CloseApp();
                    });
                }
                return true;
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
                return false;
            }
        }

        //Eventos Tap
        private async void TapGestureRecognizer_OnTapped(object sender, EventArgs e)
        {
            try
            {
                await AnimarMenu(new VisualElement[] { imgMenu, imgSettings, imgSync });
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
                return;
            }
        }

        private async void Configuracion_OnTapped(object sender, EventArgs e)
        {
            try
            {
                await AnimarModalConfig(configContainer);
                await AnimarMenu(new VisualElement[] { imgMenu, imgSettings, imgSync });


                if ((configContainer.Opacity == 1) && string.IsNullOrEmpty(txtHostLocal.Text))
                    txtHostLocal.Focus();
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
            }
        }

        private async void Sync_OnTapped(object sender, EventArgs e)
        {
            try
            {
                await AnimarMenu(new VisualElement[] { imgMenu, imgSettings, imgSync });

                LoadingScreen(true, "Sincronizando datos desde el servidor...");

                var usuarios = await _userService.GetUsuarios();
                if (!usuarios.Any())
                {
                    LoadingScreen(false);
                    await DisplayAlert("Alerta", "Error sincronizando los usuarios, contacte con el administrador.", "Ok");
                    return;
                }

                var usuariosDb = EntityConverterMovil.MovilUserToDbUser(usuarios);
                UnitOfWorkGlobal.UsuarioRepository.InsertAll(usuariosDb);

                await SetNroEquipo();

                await GetParametrosEquipo(App.LocalData.IdEquipo);

                LoadingScreen(false);

                DependencyService.Get<IAndroidToast>().ShowToast("Sincronización Exitosa");
            }
            catch (Exception ex)
            {
                LoadingScreen(false);
                SeguimientoDeErrores.AddEntry(ex);
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
                return;
            }
        }

        //Eventos click
        private async void Button_OnClicked(object sender, EventArgs e)
        {
            try
            {
                await SesionBoton();
            }
            catch (InvalidOperationException inv)
            {
                SeguimientoDeErrores.AddEntry(inv);
                await DisplayAlert("Alerta", inv.Message, "Ok");
            }
            catch (Exception ex)
            {              
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Alerta", "Ocurrio el siguiente error mientras iniciaba sesión:" + ex.Message, "Ok");
            }
            finally
            {
                LoadingScreen(false);
            }
        }

        private async void CancelarConfig_OnClicked(object sender, EventArgs e)
        {
            try
            {
                await AnimarModalConfig(configContainer, true);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
            }
        }

        private async void GuardarConfig_OnClicked(object sender, EventArgs e)
        {
            try
            {
                await ValidarConfig();

                LoadingScreen(true, "Guardando configuración de hosts...");

                App.LocalData.Host = txtHostLocal.Text;
                App.LocalData.Imei = txtImei.Text;

                _parametrizarLocalService.UpdateConfig(App.LocalData);

                //if (App.ClienteMqtt == null)
                //    App.CreateMqttManager(_parametrizarLocalService);

                LoadingScreen(false);

                await AnimarModalConfig(configContainer, true);
                DependencyService.Get<IAndroidToast>().ShowToast("Operación Exitosa");
            }
            catch (Exception ex)
            {
                LoadingScreen(false);
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Alerta", "Ocurrio el siguiente error mientras se guardaban los hosts:" + ex.Message, "Ok");
            }
        }

        private async void Prueba_OnClicked(object sender, EventArgs e)
        {
            try
            {
                var repo = new TestService();
                repo.SaveRecord();

                Device.BeginInvokeOnMainThread(() => { DependencyService.Get<IAndroidToast>().ShowToast("Registro generado"); });
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Error al guardar registro de prueba: " + ex.Message, "Ok");
            }
        }

        #endregion

        #region Metodos

        #region Asincronos

        protected override void OnAppearing()
        {
            CargarDatos();
            base.OnAppearing();
        }

        private async void SesionServidor()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(App.LocalData.Host))
                {
                    await DisplayAlert("Alerta", "Debe configurar los hosts de la aplicación antes de iniciar sesión.", "Ok");
                    return;
                }

                if (!App.LocalData.RecordarPassword) return;

                LoadingScreen(true, "Autenticando...");

                var userData = InicioSesion.GetDatosSesion("", App.LocalData.Password, App.LocalData.RecordarPassword, TipoSesion.Automatica);

                await IniciaSesion(userData);
            }
            catch (InvalidOperationException inv)
            {
                SeguimientoDeErrores.AddEntry(inv);
                await DisplayAlert("Alerta", inv.Message, "Ok");
            }
            catch (Exception ex)
            {              
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Alerta", "Ocurrio el siguiente error mientras iniciaba sesión:" + ex.Message, "Ok");
            }
            finally
            {
                LoadingScreen(false);
            }
        }

        private async Task SesionBoton()
        {
            if (string.IsNullOrWhiteSpace(App.LocalData.Host))
            {
                throw new Exception("Debe configurar el host de la aplicación antes de iniciar sesión.");
            }

            var validation = ValidarCampos();

            if (!validation) return;

            LoadingScreen(true, "Autenticando...");

            var userData = InicioSesion.GetDatosSesion("", txtPass.Text, recordarPass.Checked, TipoSesion.Manual);

            await IniciaSesion(userData);
        }

        private async Task IniciaSesion(InicioSesion sessionData)
        {
            ValidarAntesDeLogin();

            var checkUsers = ComprobarUsuarios();

            if (!checkUsers)
            {
                LoadingScreen(false);

                await DisplayAlert("Error", "Antes de iniciar sesión debe sincronizar los usuarios.", "Ok");
                return;
            }

            var login = await _loginService.IniciarSesion(sessionData);

            if (!login)
            {
                LoadingScreen(false);

                await DisplayAlert("Alerta", "Error de autenticacion, verifique sus credenciales o contacte al administrador de la aplicación.", "Ok");
                return;
            }

            await Task.Delay(500);

            await SetPage(new MainMenuPage());

            Device.BeginInvokeOnMainThread(() =>
            {
                DependencyService.Get<IAndroidToast>().ShowToast($"Bienvenido {App.LocalData.NombreDeUsuario}!");
            });

            LoadingScreen(false);
            //StartSendingLocation();
        }

        private async Task SetPage(Page page)
        {
            try
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    App.PaginaActual = page;
                });
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
            }

        }

        private void CargarDatos()
        {
            try
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    txtPass.Text = string.IsNullOrEmpty(App.LocalData.Password) ? "" : DependencyService.Get<ISecurity>().Desencriptar(App.LocalData.Password);
                    recordarPass.Checked = App.LocalData.RecordarPassword;
                    txtHostLocal.Text = string.IsNullOrEmpty(App.LocalData.Host) ? "" : App.LocalData.Host;
                    txtImei.Text = App.LocalData.Imei;
                });
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
            }
        }

        private async Task<bool> ValidarConfig()
        {
            if (string.IsNullOrWhiteSpace(txtHostLocal.Text))
            {
                await DisplayAlert("Alerta", "Debe escribir el host para continuar.", "Ok");
                return false;
            }

            return true;
        }

        #endregion

        #region Sincronos

        protected override void OnDisappearing()
        {
            GC.Collect();
            base.OnDisappearing();
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtPass.Text))
            {
                DisplayAlert("Alerta", "Debe introducir su contraseña.", "Ok");
                txtPass.Focus();
                return false;
            }

            return true;
        }

        private bool ComprobarUsuarios()
        {
            return _userLocalService.ExistUsuariosLocal();
        }

        private bool VerificarConexion()
        {
            if (!CrossConnectivity.Current.IsConnected)
            {
                AppHelper.MensajeConexion(2);
            }

            return CrossConnectivity.Current.IsConnected;
        }

        public void StartSendingLocation()
        {
            Device.StartTimer(TimeSpan.FromSeconds(10), () =>
            {
                if (!CrossConnectivity.Current.IsConnected)
                {
                    return true;
                }

                var locationService = DependencyService.Get<IGeolocation>();

                var location = locationService.GetLocationAsync();

                if (location == null)
                {
                    return true;
                }

                DependencyService.Get<IAndroidToast>().ShowToast($"Lat: {location.Result.Item1} - Long: {location.Result.Item2}");
                return true;
            });
        }

        private void LoadingScreen(bool mostrar, string msg = "")
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                IsLoading = mostrar;
                TextoDeEspera = msg;
            });
        }

        private void ValidarAntesDeLogin()
        {
            if (App.LocalData.IdEquipo == 0)
                throw new InvalidOperationException("Contacte con el personal administrativo para asignarle un id de equipo a su dispositivo!");

            if (App.LocalData.SucursalId == 0)
                throw new InvalidOperationException("Contacte con el personal administrativo para asignar su dispositivo a una sucursal!");

            if (string.IsNullOrWhiteSpace(App.LocalData.Imei))
                throw new InvalidOperationException("Configure el Imei antes de iniciar sesion");
        }

        private async Task SetNroEquipo()
        {
            if (string.IsNullOrEmpty(App.LocalData.Imei))
                throw new Exception($"Imei no valido, Imei : {App.LocalData.Imei}");

            var nroEquipo = await _pCajaServidorService.GetNroEquipoXImei(App.LocalData.Imei);

            if (nroEquipo == 0)
                throw new Exception("Este dispositivo no tiene asignado un identificador de equipo asignado en el sistema principal, contacte con el administrador para mas información!");

            App.LocalData.IdEquipo = nroEquipo;

            _parametrizarLocalService.UpdateConfig(App.LocalData);
        }

        private async Task GetParametrosEquipo(short equipoId)
        {
            var parametros = await _pCajaServidorService.GetParametrosEquipo(equipoId);

            if (parametros == null)
                throw new Exception($"No hay información relacionada al nro. de equipo: {equipoId}, contacte con el administrador para más información");

            App.LocalData.SucursalId = parametros.SucursalId;
            App.LocalData.BodegaId = parametros.BodegaId;
            App.LocalData.CentroDeCostoId = parametros.CentroDeCostoId;
            App.LocalData.EmpresaId = parametros.EmpresaId;
            App.LocalData.ExigeOrden = parametros.ExigeOrden;
            App.LocalData.TiempoActualizacionGps = parametros.TiempoActualizacionGps;
            App.LocalData.ValorMinimoPedido = parametros.ValorMinimoPedido;
            App.LocalData.ValorMinimoFactura = parametros.ValorMinimoFactura;

            _parametrizarLocalService.UpdateConfig(App.LocalData);
        }

        #endregion

        #region Animaciones

        private async Task AnimarMenu(IReadOnlyList<VisualElement> vElements)
        {
            if (!vElements.Any()) return;

            var settingYInicial = imgSettings.Y;
            var syncYInicial = imgSync.Y;

            if (_mostrar == false)
            {
                vElements[1].IsVisible = !vElements[1].IsVisible;
                vElements[2].IsVisible = !vElements[2].IsVisible;

                await Task.WhenAll(vElements[1].TranslateTo(0, 40, 400, Easing.Linear),
                                vElements[1].FadeTo(1, 400, Easing.Linear),
                                vElements[2].TranslateTo(0, 80, 600, Easing.Linear),
                                vElements[2].FadeTo(1, 600, Easing.Linear),
                                vElements[0].RotateTo(90, 400, Easing.Linear));

                _mostrar = !_mostrar;
                return;
            }

            await Task.WhenAll(vElements[1].TranslateTo(0, settingYInicial, 400, Easing.Linear),
                                vElements[1].FadeTo(0, 400, Easing.Linear),
                                vElements[2].TranslateTo(0, syncYInicial, 600, Easing.Linear),
                                vElements[2].FadeTo(0, 600, Easing.Linear),
                                vElements[0].RotateTo(0, 400, Easing.Linear));

            _mostrar = !_mostrar;
            vElements[1].IsVisible = !vElements[1].IsVisible;
            vElements[2].IsVisible = !vElements[2].IsVisible;

        }

        private async Task AnimarModalConfig(VisualElement vElement, bool show = false)
        {
            if (vElement == null) return;

            if (show)
            {
                await vElement.FadeTo(0, 400, Easing.Linear);
                vElement.IsVisible = false;
                loginContainer.IsEnabled = true;
                return;
            }

            vElement.IsVisible = true;
            loginContainer.IsEnabled = false;
            await vElement.FadeTo(1, 400, Easing.Linear);
        }

        #endregion

        private async void Test_Click(object sender, EventArgs e)
        {
            try
            {
                NewLoading.IsVisible = !NewLoading.IsVisible;
                await AnimarLoading(true);
            }
            catch (Exception)
            {
                //ignored
            }
        }

        private async void TapGestureRecognizer_Tapped(object sender, EventArgs e)
        {
            try
            {
                NewLoading.IsVisible = !NewLoading.IsVisible;
                await AnimarLoading(false);
            }
            catch (Exception)
            {
                //ignored
            }
        }

        private async Task AnimarLoading(bool animar = true)
        {
            while (true)
            {
                await LoadingLabel.ScaleTo(1.5, 250, Easing.Linear);
                await LoadingLabel1.ScaleTo(1.5, 250, Easing.Linear);
                await LoadingLabel2.ScaleTo(1.5, 250, Easing.Linear);

                await LoadingLabel.ScaleTo(0, 250, Easing.Linear);
                await LoadingLabel1.ScaleTo(0, 250, Easing.Linear);
                await LoadingLabel2.ScaleTo(0, 250, Easing.Linear);
            }

            var animt = new Animation();
            Action<double, bool> anim = (d, bo) => { LoadingLabel.ScaleTo(1, 1000, Easing.Linear); };

            var a = new Animation(v => LoadingLabel.Scale = v, 1, 2);
            var b = new Animation(v => LoadingLabel.Scale = v, 2, 1);
            animt.Add(0, .5, a);
            animt.Add(.5, 1, b);
            animt.Commit(this, "AnimarLabel", 10, 1000, Easing.Linear, anim, () => true);
            //if (!animar)
            //{
            //    var r = this.AnimationIsRunning("AnimarLabel");

            //    if (r) this.AbortAnimation("AnimarLabel");
            //    return;
            //}

            //new Animation {
            //{ 0, 0.5, new Animation (v => image.Scale = v, 1, 2) },
            //{ 0, 1, new Animation (v => image.Rotation = v, 0, 360) },
            //{ 0.5, 1, new Animation (v => image.Scale = v, 2, 1) }
            //}.Commit(this, "ChildAnimations", 16, 4000, null, (v, c) => { });
        }

        #endregion

    }
}
