using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Locations;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Java.Lang;
using Newtonsoft.Json;
using Pedidos.Droid.BackgroundServices.AccesoBd;
using Pedidos.Model.DBMovil;
using Pedidos.Model.DBMovil.InformacionVendedorGps;
using Pedidos.Model.DBMovil.ServicioAndroid;
using Plugin.Connectivity;
using Xamarin.Forms;
using Exception = System.Exception;

namespace Pedidos.Droid.BackgroundServices
{

    [Service(Label = "ServicioGps", Name = "com.apl.pedidos.ServicioGps", Enabled = true, Exported = true)]

    public class ServicioGps : Service
    {
        #region Variables

        //private Accuracy _precision;
        //private Power _power;
        //private Criteria _criteria;
        //bool iniciado = false;

        //private LocationManager _locationManager;
        //private BaseDeDatos<VendedorDb> _accesoVendedor;
        //private BaseDeDatos<UbicacionGeograficaDb> _accesoUbicacion;
        //private BaseDeDatos<GpsVendedor> _accesoGps;
        //private BaseDeDatos<ParametrizarDb> _accesoParametros;
        //private HttpClient _clienteHttp;
        //private Thread _hiloLocal;
        //private Thread _hiloServidor;
        //private BaseDeDatos<GpsVendedor> _tablaGps;

        #endregion

        #region Constructor

        //public ServicioGps()
        //{
        //    //_tablaGps = new BaseDeDatos<GpsVendedor>();
        //}

        #endregion

        #region Metodos

        #region Android

        public override StartCommandResult OnStartCommand(Intent intent, StartCommandFlags flags, int startId)
        {
            try
            {
                new Task(async () =>
                {
                    var _tablaGps = new BaseDeDatos<GpsVendedor>();
                    var _precision = Accuracy.Coarse;
                    var _power = Power.Medium;
                    var _locationManager = (LocationManager)Android.App.Application.Context.GetSystemService(LocationService);
                    var _criteria = new Criteria { Accuracy = _precision, PowerRequirement = _power };
                    var _accesoVendedor = new BaseDeDatos<VendedorDb>();
                    var _accesoUbicacion = new BaseDeDatos<UbicacionGeograficaDb>();
                    var _accesoGps = new BaseDeDatos<GpsVendedor>();
                    var _accesoParametros = new BaseDeDatos<ParametrizarDb>();
                    var location = new double[2];
                    var mensaje = "Sin Acciones";

                    var _clienteHttp = new HttpClient
                    {
                        BaseAddress = new Uri("http://192.168.0.208:8000"),
                        Timeout = TimeSpan.FromSeconds(10)
                    };
                    _clienteHttp.DefaultRequestHeaders.Accept.Clear();
                    _clienteHttp.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    do
                    {
                        var parametros = GetParametros(_accesoParametros);
                        if (parametros == null)
                        {
                            Notificacion("No hay parametros!");
                            Thread.Sleep(2000);
                            continue;
                        }

                        if (parametros.IdVendedor == 0)
                        {
                            Notificacion("No hay vendedor!");
                            Thread.Sleep(2000);
                            continue;
                        }

                        if (parametros.IdEquipo == 0)
                        {
                            Notificacion("No hay equipo!");
                            Thread.Sleep(2000);
                            continue;
                        }

                        var ultimoEstadoGuardado = ConsultarUltimoStatus(_accesoGps);
                        var gpsEnabled = await IsGpsEnabled(_locationManager);


                        var status = ultimoEstadoGuardado == null ?
                                    (gpsEnabled ? GpsStatus.Encendido : GpsStatus.Apagado) :
                                    (!gpsEnabled && ultimoEstadoGuardado.GpsEncendido) ? GpsStatus.Apagado :
                                    (gpsEnabled && !ultimoEstadoGuardado.GpsEncendido ? GpsStatus.Encendido : GpsStatus.Apagado);

                        if (ultimoEstadoGuardado == null || gpsEnabled != ultimoEstadoGuardado.GpsEncendido)
                        {
                            await GuardarStatusGpsLocal(status, _accesoGps);
                        }

                        if (gpsEnabled)
                        {
                            mensaje = "Sin ubicacion";
                            var ubicacion = GetDeviceLocation(_locationManager);

                            if (ubicacion != null)
                            {
                                mensaje = $"Lat: {ubicacion.Latitude} - Long: {ubicacion.Longitude}.";

                                await GuardarUbicacionLocal(ubicacion.Latitude, ubicacion.Longitude, _accesoUbicacion);

                            }

                            if (CrossConnectivity.Current.IsConnected)
                            {
                                await GuardarUbicacionServidor(_accesoUbicacion, _clienteHttp);
                                await GuardarGpsServidor(_accesoGps, _clienteHttp);
                            }
                        }

                        //Toast.MakeText(this, "Message from service!", ToastLength.Short).Show();
                        Notificacion(mensaje);
                        Thread.Sleep(5000);

                    } while (true);
                }).Start();

                return StartCommandResult.Sticky;
            }
            catch (Exception ex)
            {
                Notificacion("error: " + ex.Message);
                return StartCommandResult.Sticky;
            }
        }

        public override IBinder OnBind(Intent intent)
        {
            return null;
        }

        public override void OnTaskRemoved(Intent rootIntent)
        {
            var intent = new Intent(this, typeof(ServicioGps));
            var pIntent = PendingIntent.GetService(this, 1, intent, PendingIntentFlags.OneShot);
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            var callBroadcast = new Intent("com.apl.pedidos.RestartServiceOnKill");
            SendBroadcast(callBroadcast);
        }

        public void Notificacion(string message)
        {
            var nMgr = (NotificationManager)GetSystemService(NotificationService);
            var notification = new Notification(Resource.Drawable.app_icon, "Vendedores");
            var pendingIntent = PendingIntent.GetActivity(this, 0, new Intent(this, typeof(MainActivity)), 0);
            notification.SetLatestEventInfo(this, "Ubicacion Actual", message, pendingIntent);
            nMgr.Notify(0, notification);
        }

        private void GetFiles()
        {
            IList<FileSystemInfo> files = new List<FileSystemInfo>();
            var folder = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Personal);
            var dir = new DirectoryInfo(folder);

            foreach (var f in dir.GetFileSystemInfos())
            {
                files.Add(f);
            }
        }

        #endregion

        #region Localizacion

        public Location GetDeviceLocation(LocationManager manager)
        {
            Location ubicacion = null;
            manager = (LocationManager)Forms.Context.GetSystemService(LocationService);

            if (manager.AllProviders.Count <= 0) return null;
            var provider = manager.GetBestProvider(new Criteria { Accuracy = Accuracy.Coarse, PowerRequirement = Power.Medium }, true);
            if (manager.IsProviderEnabled(provider))
            {
                ubicacion = manager.GetLastKnownLocation(provider);
            }

            return ubicacion;
        }

        private Task<bool> IsGpsEnabled(LocationManager manager)
        {
            return Task.FromResult(manager.IsProviderEnabled(LocationManager.GpsProvider));
        }

        #endregion

        #endregion

        #region Acceso a BD

        #region Consultas

        private List<VendedorDb> ConsultarVendedorDb(BaseDeDatos<VendedorDb> conn)
        {
            var vendedor = conn.Get();
            return vendedor;
        }

        private List<GpsVendedor> ConsultarStatusGps(BaseDeDatos<GpsVendedor> conn)
        {
            var gpsData = conn.Get();
            return gpsData;
        }

        private ParametrizarDb GetParametros(BaseDeDatos<ParametrizarDb> conn)
        {
            var parametros = conn.GetFirst(x => x.Id == 1);
            return parametros;
        }

        private GpsVendedor ConsultarUltimoStatus(BaseDeDatos<GpsVendedor> conn)
        {
            var gpsData = conn.Get(null, 0, x => x.Id);
            return gpsData.Any() ? gpsData[0] : null;
        }

        #endregion

        #region Insert

        private async Task GuardarUbicacionLocal(double latitud, double longitud, BaseDeDatos<UbicacionGeograficaDb> connGps)
        {
            await Task.Run(() =>
            {
                //var parametros = connParams.GetFirst(x => x.Id == 1);
                //if (parametros == null) return;

                    var nuevaUbicacion = new UbicacionGeograficaDb
                    {
                        VendedorId = 1,
                        Latitud = latitud,
                        Longitud = longitud,
                        FechaRegistro = DateTime.Now,
                        EquipoId = 1
                    };

                connGps.Insert(nuevaUbicacion);
            });

        }

        private async Task GuardarUbicacionServidor(BaseDeDatos<UbicacionGeograficaDb> conn, HttpClient clienteHttp)
        {
            var locationData = conn.Get();

            if (!locationData.Any()) return;
            var locationDataJson = JsonConvert.SerializeObject(locationData);
            var content = new StringContent(locationDataJson, Encoding.UTF8, "application/json");
            var resp = await clienteHttp.PostAsync("/WebApi/Vendedores/Nuevo/Ubicacion/UbicacionGeografica", content);
            var dato = await resp.Content.ReadAsStringAsync();

            var maxId = locationData.Max(x => x.Id);
            conn.Delete(x => x.Id <= maxId);
        }

        private async Task GuardarStatusGpsLocal(GpsStatus status, BaseDeDatos<GpsVendedor> connGps)
        {
            await Task.Run(() =>
            {
                //var parametros = connParams.GetFirst(x => x.Id == 1);
                //if (parametros == null) return;

                var gpsStatus = new GpsVendedor
                {
                    VendedorId = 1,
                    GpsEncendido = status == GpsStatus.Encendido,
                    FechaRegistro = DateTime.Now,
                    EquipoId = 1
                };

                connGps.Insert(gpsStatus);
            });
        }

        private async Task GuardarStatusGpsServidor(BaseDeDatos<VendedorDb> conn, HttpClient clienteHttp)
        {
            var vendedor = ConsultarVendedorDb(conn);

            var gpsStatus = new GpsVendedor
            {
                VendedorId = vendedor.Any() ? vendedor[0].PersonaId : 0,
                GpsEncendido = false,
                FechaRegistro = DateTime.Now
            };

            var locationDataJson = JsonConvert.SerializeObject(gpsStatus);
            var content = new StringContent(locationDataJson, Encoding.UTF8, "application/json");
            var resp = await clienteHttp.PostAsync("/WebApi/Vendedores/Nuevo/Ubicacion/StatusGps", content);
            var dato = await resp.Content.ReadAsStringAsync();
        }

        private async Task GuardarGpsServidor(BaseDeDatos<GpsVendedor> conn, HttpClient clienteHttp)
        {
            var gpsStatus = conn.Get();

            if (!gpsStatus.Any()) return;
            var locationDataJson = JsonConvert.SerializeObject(gpsStatus);
            var content = new StringContent(locationDataJson, Encoding.UTF8, "application/json");
            var resp = await clienteHttp.PostAsync("/WebApi/Vendedores/Nuevo/Ubicacion/StatusGps", content);
            var dato = await resp.Content.ReadAsStringAsync();

            if (gpsStatus.Count > 1)
            {
                var maxId = gpsStatus.Max(x => x.Id);
                conn.Delete(x => x.Id < maxId);
            }
        }

        #endregion

        #endregion

        private enum GpsStatus
        {
            Apagado = 0,
            Encendido = 1
        }
    }
}