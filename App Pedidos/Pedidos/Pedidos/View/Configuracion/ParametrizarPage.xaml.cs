using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MQTTPCL;
using PCLStorage;
using Pedidos.Helpers.Animaciones;
using Pedidos.Helpers.CustomExceptions;
using Pedidos.Helpers.Herramientas;
using Pedidos.Helpers.Validaciones;
using Pedidos.Interface.Android;
using Pedidos.Interface.Portable;
using Pedidos.Interface.Portable.Parametrizar;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Model.AppModels.GenerarBd;
using Pedidos.Model.DBMovil;
using Pedidos.Services;
using Pedidos.ServidorServices;
using Pedidos.Sqlite;
using Pedidos.Tools;
using Pedidos.View.Pedido;
using Plugin.Connectivity;
using SQLite;
using uPLibrary.Networking.M2Mqtt.Messages;
using Xamarin.Forms;

namespace Pedidos.View.Configuracion
{
    public partial class ParametrizarPage : ContentPage, IMensajeDeEspera
    {
        #region Constructor

        public ParametrizarPage(IMasterNavigation masterNavigation)
        {
            InitializeComponent();

            _masterNavigation = masterNavigation;
        }

        #endregion

        #region Variables



        //Servicios
        private ParametrizarLocalService _parametrizarService;
        private SyncServidorService _syncService;
        private ParametrizarCajaServidorService _pCajaService;
        private ParametrizarCajaLocalService _pCajaLocalService;
        private RutasService _rutaService;
        private PedidoLocalService _pedidoLocalService;
        private RegistrosParaServidorLocalService _registroService;
        private ZPedidoLocalService _zPedidoLocalService;
        private ZPedidoDetalleLocalService _zPedidoDetalleLocalService;
        private ZClienteLocalService _zClienteLocalService;
        private ZPedidoCombosService _zPedidoComboLocalService;
        private PedidoDetalleLocalService _pedidoDetalleLocalService;
        private ClientesVisitadosLocalService _cVisitadosLocalService;
        private ProductosComboLocalService _combosPedidoLocalService;


        private readonly IMasterNavigation _masterNavigation;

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
                    mainStackContainer.IsEnabled = !value;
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

                lblCarga.Text = value;
            }
        }

        #endregion

        #region Eventos

        protected override bool OnBackButtonPressed()
        {
            try
            {
                if (_masterNavigation.PaginaActual.TargetType != typeof(PedidoPage))
                {
                    var homePage = new MasterPage.MenuItem
                    {
                        Title = "Pedidos",
                        IconSource = "ic_assignment_black_24dp",
                        TargetType = typeof(PedidoPage)
                    };

                    _masterNavigation.NavigateTo(homePage);
                    return true;
                }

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
                DisplayAlert("Alerta", "Ocurrio un error al presionar atras: " + ex.Message, "Ok");
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
                return true;
            }
        }

        private void SwitchServidor_OnToggled(object sender, ToggledEventArgs e)
        {
            try
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    lblContexto.Text = boolServidor.IsToggled ? "Servidor" : "Local";
                    Application.Current.Resources["barColor"] = App.LocalData.Servidor ? (Color)Application.Current.Resources["primaryColor"] : (Color)Application.Current.Resources["close"];
                });
            }
            catch (Exception ex)
            {
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
                SeguimientoDeErrores.AddEntry(ex);
            }
        }

        private async void TbiGuardar_OnClicked(object sender, EventArgs e)
        {
            try
            {
                if (App.LocalData == null) return;

                if (boolServidor.IsToggled)
                {
                    if (await VerificarPendientesPorSubir())
                    {
                        await DisplayAlert("Alerta", "Hay registros pendientes por subir!\nSuba los registros antes de pasar a modo servidor.", "Ok");
                        boolServidor.IsToggled = false;
                        return;
                    }
                }

                LoadingScreen(true, "Guardando configuración del vendedor. \n Por favor espere...");

                if (App.LocalData.Servidor == boolServidor.IsToggled)
                {
                    LoadingScreen(false);
                    return;
                }

                App.LocalData.Servidor = boolServidor.IsToggled;
                _parametrizarService.UpdateConfig(App.LocalData);

                LoadingScreen(false);

                DependencyService.Get<IAndroidToast>().ShowToast("Configuración actualizada con exito");
            }
            catch (Exception ex)
            {
                LoadingScreen(false);
                await DisplayAlert("Error", "Ha ocurrido el siguiente error mientras se guardaba la configuración: " + ex.Message, "Ok");
            }

        }

        private async void TbiActualizar_OnClicked(object sender, EventArgs e)
        {
            try
            {
                if (App.LocalData == null)
                    throw new Exception($"Los datos internos de la aplicación están vacios, contacte con el administrador del sistema!");

                if (!App.LocalData.Servidor)
                {
                    await DisplayAlert("Alerta", "Para actualizar el equipo debe estar en modo servidor!", "Ok");
                    return;
                }

                if (App.LocalData.IdEquipo == 0)
                    throw new Exception($"El identificador del equipo está vacio, contacte con el administrador del sistema!");

                if (App.LocalData.SucursalId == 0)
                    throw new Exception($"El campo sucursal del equipo está vacio, contacte con el administrador del sistema!");

                LoadingScreen(true, "Actualizando configuración del equipo. \n Por favor espere...");

                await SetNroEquipo();

                await GetParametrosEquipo(App.LocalData.IdEquipo);

                _parametrizarService.UpdateConfig(App.LocalData);

                LoadingScreen(false);

                DependencyService.Get<IAndroidToast>().ShowToast("Configuración actualizada con exito");
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                LoadingScreen(false);
                await DisplayAlert("Error en la descarga", "Ha ocurrido el siguiente error mientras se actualizaba la configuración: " + ex.Message, "Ok");
            }

        }

        //Descargar generar base de datos
        private async void SincronizarAppData_OnTapped(object sender, EventArgs e)
        {
            try
            {
                if (!CheckParametros())
                {
                    await DisplayAlert("Alerta", "Debe configurar y guardar el id del equipo \n antes de realizar acciones de subida y bajada de datos!", "Ok");
                    return;
                }

                var confirmMsg = await DisplayAlert("Información", "¿Está seguro de realizar la descarga de datos?", "Si", "No");

                if (!confirmMsg) return;

                LoadingScreen(true, "Descargando datos...");

                var pendientes = await _registroService.GetRegistros(true);

                if (pendientes.Count > 0)
                {
                    LoadingScreen(false);
                    await DisplayAlert("Alerta", "Hay registros pendientes por procesar, subalos y luego intente la descarga nuevamente!", "Ok");
                    return;
                }

                var v = VariablesDelEquipo.GetInstance();

                await ConectarMqtt();
                await _syncService.GenerarBdServidor(v);
            }
            catch (EmptyListException eEx)
            {
                SeguimientoDeErrores.AddEntry(eEx);
                LoadingScreen(false);
                await
                    DisplayAlert("Alerta", eEx.Message, "Ok");
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                LoadingScreen(false);
                await DisplayAlert("Error en la descarga", $"Ha ocurrido el siguiente error mientras se descargaban los datos:\n{ex.Message}", "Ok");
            }
        }

        private async void SincronizarCambios_OnTapped(object sender, EventArgs e)
        {
            try
            {
                if (!CrossConnectivity.Current.IsConnected)
                {
                    AppHelper.MensajeConexion(2);
                    return;
                }

                if (!CheckParametros())
                {
                    await DisplayAlert("Alerta", "Debe configurar y guardar el id del equipo \n antes de realizar acciones de subida y bajada de datos!", "Ok");
                    return;
                }

                LoadingScreen(true, "Descargando cambios...");

                await SyncCambios();

                TextoDeEspera = "Descarga exitosa!";
                await Task.Delay(1000);
                LoadingScreen(false);
            }
            catch (EmptyListException eEx)
            {
                SeguimientoDeErrores.AddEntry(eEx);
                LoadingScreen(false);
                await
                    DisplayAlert("Alerta", eEx.Message, "Ok");
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                LoadingScreen(false);
                await DisplayAlert("Error en la descarga", "Ha ocurrido el siguiente error mientras se descargaban los cambios: " + ex.Message, "Ok");
            }
        }

        private async void UploadDatos_OnTapped(object sender, EventArgs e)
        {
            try
            {
                //if (!CrossConnectivity.Current.IsConnected)
                //{
                //    AppHelper.MensajeConexion(3);
                //    return;
                //}

                if (!CheckParametros())
                {
                    await DisplayAlert("Alerta", "Debe configurar y guardar el id del equipo \n antes de realizar acciones de subida y bajada de datos!", "Ok");
                    return;
                }

                var confirmMsg = await DisplayAlert("Información", "¿Está seguro de realizar la carga de archivos al servidor?", "Si", "No");
                if (!confirmMsg) return;

                var pendientes = await _registroService.GetRegistros(true);
                LoadingScreen(true, "Subiendo información al servidor.\nPor favor espere...");

                await _syncService.SubirInformacionServidor(this);

                TextoDeEspera = "Subida de datos exitosa.";
                LoadingScreen(false);

                var pen = await _registroService.GetRegistros(true);
                var resta = pendientes.Count() - pen.Count();
                await DisplayAlert("Información", $"Se subieron {resta.ToString()} registro(s) de {pendientes.Count()}.", "Ok");
            }
            catch (EmptyListException eEx)
            {
                SeguimientoDeErrores.AddEntry(eEx);
                UnitOfWorkGlobal.RollBackTransaction();
                LoadingScreen(false);
                await
                    DisplayAlert("Alerta", eEx.Message, "Ok");
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                UnitOfWorkGlobal.RollBackTransaction();
                LoadingScreen(false);
                await
                    DisplayAlert("Error",
                        "Ocurrio el siguiente error mientras se subian los pedidos al servidor: " + ex.Message, "Ok");
            }
        }

        private async void CerrarModal_OnTapped(object sender, EventArgs e)
        {
            try
            {
                //await Task.WhenAll(
                //    AnimarCierreContainer());
                //infoContainer.IsVisible = false;
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await
                    DisplayAlert("Error",
                        "Ocurrio un error al cerrar el modal: " + ex.Message, "Ok");
            }
        }

        private async void MakeBackup_OnTapped(object sender, EventArgs e)
        {
            try
            {
                var msgConfirmacion = await DisplayAlert("Aviso", "¿Desea realizar la copia de seguridad?", "Si", "No");
                if (!msgConfirmacion) return;

                LoadingScreen(true, "Realizando copia de seguridad...");
                await Task.Delay(500);
                await FileManager.CopyFile("App_Plus.sqlite", "APL Copias");
                await FileManager.CopyFile("App_Plus_Location.sqlite", "APL Copias");
                TextoDeEspera = "Copia de seguridad realizada exitosamente";
                await Task.Delay(500);
                LoadingScreen(false);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                LoadingScreen(false);
                await
                    DisplayAlert("Error",
                        $"Ocurrio un error al restaurar la copia de seguridad:\n\n{ex.Message}", "Ok");
            }
        }

        private async void RestoreBackup_OnTapped(object sender, EventArgs e)
        {
            try
            {
                var msgConfirmacion = await DisplayAlert("Aviso", "¿Desea restaurar la copia de seguridad?", "Si", "No");
                if (!msgConfirmacion) return;

                LoadingScreen(true, "Restaurando base de datos...");

                var destFolder = await SystemFolderManagement.ManageFolder("APL Copias", "App_Plus.sqlite");
                var fromFile = destFolder.Path + "/App_Plus.sqlite";

                var config = DependencyService.Get<IConfig>();
                var toOverwrite = config.DirectorioDb + "/App_Plus.sqlite";

                await Task.Delay(500);
                DependencyService.Get<IFileCopy>().Backup(fromFile, toOverwrite);
                UnitOfWorkGlobal.ResetSingleton();
                ReloadConfigPage();
                TextoDeEspera = "Restauración exitosa!";
                await Task.Delay(500);
                LoadingScreen(false);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                LoadingScreen(false);
                await
                    DisplayAlert("Error",
                        $"Ocurrio un error al restaurar la copia de seguridad:\n\n{ex.Message}", "Ok");
            }
        }

        #endregion

        #region Metodos

        private void IniciarServicios()
        {
            _parametrizarService = new ParametrizarLocalService();
            _syncService = new SyncServidorService();
            _pCajaService = new ParametrizarCajaServidorService();
            _pCajaLocalService = new ParametrizarCajaLocalService();
            _rutaService = new RutasService(App.LocalData.Servidor);
            _pedidoLocalService = new PedidoLocalService();
            _zPedidoLocalService = new ZPedidoLocalService();
            _zPedidoDetalleLocalService = new ZPedidoDetalleLocalService();
            _registroService = new RegistrosParaServidorLocalService();
            _zClienteLocalService = new ZClienteLocalService();
            _zPedidoComboLocalService = new ZPedidoCombosService();
            _pedidoDetalleLocalService = new PedidoDetalleLocalService();
            _cVisitadosLocalService = new ClientesVisitadosLocalService();
            _combosPedidoLocalService = new ProductosComboLocalService();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            SetValues();
        }

        protected override void OnDisappearing()
        {
            GC.Collect();
            base.OnDisappearing();
        }

        private void SetValues()
        {
            try
            {
                IniciarServicios();

                lblContexto.Text = App.LocalData.Servidor ? "Servidor" : "Local";
                LblNroEquipo.Text = App.LocalData.IdEquipo != 0 ? App.LocalData.IdEquipo.ToString() : "0";
                boolServidor.IsToggled = App.LocalData.Servidor;
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
            }
        }

        private async Task SetNroEquipo()
        {
            if (string.IsNullOrEmpty(GlobalVar.Imei))
                throw new Exception("Hay un error con los datos del dispositivo!");

            var nroEquipo = await _pCajaService.GetNroEquipoXImei(GlobalVar.Imei);

            if (nroEquipo == 0)
                throw new Exception("Este dispositivo no tiene asignado un identificador de equipo asignado en el sistema principal, contacte con el administrador para mas información!");

            App.LocalData.IdEquipo = nroEquipo;
        }

        private async Task GetParametrosEquipo(short equipoId)
        {
            var parametros = await _pCajaService.GetParametrosEquipo(equipoId);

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
        }

        private async Task SyncAppData()
        {
            var msgConfirmacion = await DisplayAlert("Confirmación", "¿Desea descargar los datos de la aplicación?", "Si", "No");

            if (!msgConfirmacion) return;

            await _syncService.GetAllInfo(this);
        }

        private async Task SyncCambios()
        {
            var msgConfirmacion = await DisplayAlert("Confirmación", "¿Desea descargar las actualizaciones?", "Si", "No");

            if (!msgConfirmacion) return;

            await _syncService.GetCambios(this);
        }

        private void LoadingScreen(bool mostrar, string msg = "")
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                IsLoading = mostrar;
                TextoDeEspera = msg;
            });
        }

        private async Task DownloadDb()
        {
            const string nombreDb = "App_Plus.sqlite";
            const string nombreCarpetaWebDb = "APL Downloaded DB";

            var destFolder = await SystemFolderManagement.ManageFolder(nombreCarpetaWebDb, nombreDb);

            await _syncService.GetDb($"http://{App.LocalData.Host}/MobileDb/BDM{App.LocalData.IdEquipo:000}/" + nombreDb, nombreDb, destFolder);

            var filePath = destFolder.Path + "/" + nombreDb;

            await SincronizarBdServidor(filePath, nombreDb);
        }

        private async Task SincronizarBdServidor(string rutaBaseDeDatos, string nombreBd)
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                await FileManager.CopyFile("App_Plus_Backup.sqlite", "APL Copias", "App_Plus.sqlite");
            });

            var config = DependencyService.Get<IConfig>();
            using (var connection = new SQLiteConnection(rutaBaseDeDatos, false))
            {
                var pedidos = await _pedidoLocalService.GetPedidosDb();
                var detallePedido = new List<PedidoDetalleDb>();

                if (pedidos.Count > 0)
                {
                    for (var i = 0; i <= (pedidos.Count - 1); i++)
                    {
                        var detalle = await _pedidoDetalleLocalService.GetPedidoDetalle(pedidos[i].PedidoId);

                        if (detalle.Count > 0)
                        {
                            detallePedido.AddRange(detalle);
                        }
                    }

                    connection.InsertAll(pedidos);

                    if (detallePedido.Count > 0) connection.InsertAll(detallePedido);
                }

                var pCombos = _pedidoLocalService.GetAllPedidoCombosRecords();
                if (pCombos.Count > 0) connection.InsertAll(pCombos);

                var parametros = _parametrizarService.GetConfiguracion();
                if (parametros != null) connection.Insert(parametros);

                var registrosServidor = await _registroService.GetRegistros(false);
                if (registrosServidor.Count > 0) connection.InsertAll(registrosServidor);

                var visitadosLocal = _cVisitadosLocalService.GetAllRecords();
                if (visitadosLocal.Count > 0) connection.InsertAll(visitadosLocal);

                var clientesNuevos = UnitOfWorkGlobal.ClientesNuevosRepository.Get();
                if (clientesNuevos.Count > 0) connection.InsertAll(clientesNuevos);

                var zFactura = _zPedidoLocalService.GetPedidoZ();
                if (zFactura != null) connection.Insert(zFactura);

                var detalleZ = _zPedidoDetalleLocalService.GetPedidoDetalleZ();
                if (detalleZ.Count > 0) connection.InsertAll(detalleZ);

                var zCliente = _zClienteLocalService.GetCliente();
                if (zCliente != null) connection.Insert(zCliente);

                var zCombo = _zPedidoComboLocalService.GetProductosCombo();
                if (zCombo.Count > 0) connection.InsertAll(zCombo);
            }

            var sobreescribir = config.DirectorioDb + "/" + nombreBd;
            DependencyService.Get<IFileCopy>().Backup(rutaBaseDeDatos, sobreescribir);
            UnitOfWorkGlobal.ResetSingleton();
            //IniciarServicios();
            ReloadConfigPage();

            Device.BeginInvokeOnMainThread(() =>
            {
                DisplayAlert("Información", $"Descarga exitosa!", "Ok");
            });
        }

        private void ReloadConfigPage()
        {
            var restoredConfig = _parametrizarService.GetConfiguracionMovil();

            if (restoredConfig == null) App.LocalData = new ParametrizarMovil();

            App.LocalData = restoredConfig;

            Device.BeginInvokeOnMainThread(() =>
            {
                SetValues();
            });
        }

        private async Task<bool> VerificarPendientesPorSubir()
        {
            var pendientes = await _registroService.GetRegistros(true);
            return pendientes.Any();
        }

        #endregion

        #region Consultas

        private async Task<RutaMovil> GetRutaActual()
        {
            var ruta = await _rutaService.CargarRuta(App.LocalData.IdVendedor, GlobalVar.DiaActual);
            return ruta;
        }

        private bool CheckParametros()
        {
            var parametros = _parametrizarService.GetConfiguracion();

            if (parametros == null) return false;

            return parametros.IdEquipo != 0;
        }

        #endregion

        #region Metodos de interfaz

        public void SetMensajeEspera(string mensaje)
        {
            TextoDeEspera = mensaje;
        }

        #endregion

        #region Funcionalidad para el broker/mensaje push

        private async Task ConectarMqtt()
        {
            try
            {
                if (App.MqttManager.IsConnected)
                {
                    return;
                }

                var connected = App.MqttManager.ConnectClient();

                if (!connected)
                {
                    await DisplayAlert("Alerta", "Conexion con broker no establecida!\n\nDescarga cancelada.", "Ok");
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        loading.IsRunning = false;
                        loadingContainer.IsVisible = false;
                    });
                    return;
                }

                EnviarYSuscribir();
                DependencyService.Get<IAndroidToast>().ShowToast("Conectado al servicio push");
            }
            catch (Exception err)
            {
                SeguimientoDeErrores.AddEntry(err);
                Device.BeginInvokeOnMainThread(() =>
                {
                    DependencyService.Get<IAndroidToast>().ShowToast($"Error conectando con el broker:\n{err.Message}");
                    loading.IsRunning = false;
                    loadingContainer.IsVisible = false;
                });

                throw err;
            }
        }

        private void EnviarYSuscribir()
        {
            var topics = new string[1];
            topics[0] = $"DescargaMovil{App.LocalData.IdEquipo}";
            var qos = new byte[1];
            qos[0] = 1;
            App.MqttManager.Subscribe(topics, qos);
            App.MqttManager.MqttMsgPublishReceived += MqttManagerOnMqttMsgPublishReceived;
            App.MqttManager.ConnectionClosed += MqttManagerOnConnectionClosed;
        }

        private void MqttManagerOnConnectionClosed(object sender, EventArgs eventArgs)
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                DependencyService.Get<IAndroidToast>().ShowToast($"Conexion con broker cerrada!");
            });
        }

        private void MqttManagerOnMqttMsgPublishReceived(object sender, MqttMsgPublishEventArgs e)
        {
            try
            {
                var mensaje = Encoding.UTF8.GetString(e.Message, 0, e.Message.Length);

                if (mensaje == "Error")
                {
                    LoadingScreen(false);
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        await DisplayAlert("Error", $"{mensaje} al descargar datos, descarga cancelada!", "Ok");
                    });
                    return;
                }

                if (mensaje != "OK")
                {
                    LoadingScreen(false);
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        await DisplayAlert("Error", "Error al sincronizar datos!", "Ok");
                    });
                    return;
                }

                Task.Run(async () => await DownloadDb());

                LoadingScreen(false);
            }
            catch (Exception err)
            {
                SeguimientoDeErrores.AddEntry(err);
                LoadingScreen(false);
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Error", $"Error sincronizando datos:\n{err.Message}", "Ok");
                });
            }
        }

        private async void ClearLocal_OnTapped(object sender, EventArgs e)
        {
            try
            {
                var msg = await DisplayAlert("Alerta", $"Se procedera a borra los datos de pedidos locales.\n¿Esta de acuerdo?", "Si", "No");

                if (!msg)
                    return;

                LoadingScreen(true, "Limpiando datos locales, por favor espere!");

                _pedidoLocalService.BorrarTodo();
                _pedidoDetalleLocalService.BorrarTodo();
                _combosPedidoLocalService.BorrarTodo();
                _zPedidoLocalService.DeleteAllData();
                _zPedidoDetalleLocalService.DeleteAllData();
                _zPedidoComboLocalService.EliminarTodoComboZ();

                await Task.Delay(300);
                LoadingScreen(false);

                Device.BeginInvokeOnMainThread(() =>
                {
                    DependencyService.Get<IAndroidToast>().ShowToast("Limpieza existosa");
                });
            }
            catch (Exception err)
            {
                SeguimientoDeErrores.AddEntry(err);
                LoadingScreen(false);
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await DisplayAlert("Error", $"Error sincronizando datos:\n{err.Message}", "Ok");
                });
            }
        }

        #endregion
    }
}
