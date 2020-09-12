using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Locations;
using Android.Net;
using Android.OS;
using Android.Runtime;
using Android.Util;
using Android.Views;
using Android.Widget;
using Newtonsoft.Json;
using Pedidos.Droid.BackgroundServices.AccesoBd;
using Pedidos.Droid.Base;
using Pedidos.Model.DBMovil;
using Pedidos.Model.DBMovil.InformacionVendedorGps;
using Pedidos.Model.DBMovil.ServicioAndroid;

namespace Pedidos.Droid.BackgroundServices
{
    [Service]
    public class ServicioLocation : Service, ILocationListener
    {
        public event EventHandler<LocationChangedEventArgs> LocationChanged = delegate { };
        public event EventHandler<ProviderDisabledEventArgs> ProviderDisabled = delegate { };
        public event EventHandler<ProviderEnabledEventArgs> ProviderEnabled = delegate { };
        public event EventHandler<StatusChangedEventArgs> StatusChanged = delegate { };

        private AndroidLog Logger;
        private CopyFiles _copy;
        public Location lastLocation;
        private Location UpdatedLocation = null;
        private string _provider;
        // Set our location manager as the system location service
        protected LocationManager LocMgr = null;
        bool IsGpsEnabled = false;

        readonly string logTag = "LocationService";
        IBinder binder;

        Timer tmrBackgroundInitializer;

        private long _waitTime = 0;
        public long TotalMillisecondsTmrForBackground
        {
            get => _waitTime == 0 ? GetExecutionTime() : _waitTime;
            set
            {
                if (Equals(_waitTime, value))
                    return;

                _waitTime = value;
            }
        }

        public override void OnCreate()
        {
            base.OnCreate();
            Logger = new AndroidLog();
            _copy = new CopyFiles();
            _provider = LocationManager.GpsProvider;
            Log.Debug(logTag, "OnCreate called in the Location Service");
        }

        // This gets called when StartService is called in our App class
        public override StartCommandResult OnStartCommand(Intent intent, StartCommandFlags flags, int startId)
        {
            Log.Debug(logTag, "LocationService started");
            // start a task here
            InitializeBackgroundWork();
            return StartCommandResult.Sticky;
        }

        private void InitializeBackgroundWork()
        {
            try
            {
                if (tmrBackgroundInitializer == null)
                    tmrBackgroundInitializer = new Timer(new TimerCallback(PerformBackgroundWork), null, TotalMillisecondsTmrForBackground, TotalMillisecondsTmrForBackground);
                else
                    tmrBackgroundInitializer.Change(TotalMillisecondsTmrForBackground, TotalMillisecondsTmrForBackground);

                StartLocationUpdates();

            }
            catch (System.Exception ex)
            {
                Log.Debug(logTag, ex.ToString());
            }

        }
        private void PerformBackgroundWork(object state)
        {
            try
            {
                tmrBackgroundInitializer.Change(50000, 50000);

                if (UpdatedLocation != null)
                    UpdateGPS(UpdatedLocation);
                else
                {
                    var criteria = new Criteria { Accuracy = Accuracy.Fine };
                    UpdatedLocation = LocMgr.GetLastKnownLocation(_provider);
                    var provider = LocMgr.GetBestProvider(criteria, false);

                    if (UpdatedLocation == null)
                        UpdatedLocation = LocMgr.GetLastKnownLocation(provider);

                    if (UpdatedLocation != null)
                    {
                        UpdateGPS(UpdatedLocation);
                        UpdatedLocation = null;
                    }

                }

            }
            catch (System.Exception ex)
            {
                Log.Debug(logTag, ex.ToString());
            }
            finally
            {
                tmrBackgroundInitializer.Change(TotalMillisecondsTmrForBackground, TotalMillisecondsTmrForBackground);
            }

        }

        // This gets called once, the first time any client bind to the Service
        // and returns an instance of the LocationServiceBinder. All future clients will
        // reuse the same instance of the binder
        public override IBinder OnBind(Intent intent)
        {
            Log.Debug(logTag, "Client now bound to service");

            binder = new LocationServiceBinder(this);
            return binder;
        }

        // Handle location updates from the location manager
        public void StartLocationUpdates()
        {
            if (LocMgr == null)
            {
                LocMgr = GetSystemService(LocationService) as LocationManager;

                IsGpsEnabled = LocMgr.IsProviderEnabled(_provider);

                if (IsGpsEnabled)
                {
                    SaveStatus(GpsStatus.Encendido);
                    LocMgr.RequestLocationUpdates(_provider, 0, 0, this);
                }
                else
                {
                    SaveStatus(GpsStatus.Apagado);
                }
            }

            Log.Debug(logTag, "Now sending location updates based on whether the gps is enabled or not");
        }

        private bool GpsEnabled()
        {
            var locManager = (LocationManager)Application.Context.GetSystemService(LocationService);
            var enabled = locManager.IsProviderEnabled(_provider);
            return enabled;
        }

        //public void Notificacion(string message)
        //{
        //    var nMgr = (NotificationManager)GetSystemService(NotificationService);
        //    var notification = new Notification(Resource.Drawable.app_icon, "Loc Service");
        //    var pendingIntent = PendingIntent.GetActivity(this, 0, new Intent(this, typeof(MainActivity)), 0);
        //    notification.SetLatestEventInfo(this, "Test mensaje", message, pendingIntent);
        //    nMgr.Notify(0, notification);
        //}

        public override void OnDestroy()
        {
            base.OnDestroy();
            Log.Debug(logTag, "Service has been terminated");
        }

        void UpdateGPS(Location location)
        {
            try
            {
                this.LocationChanged(this, new LocationChangedEventArgs(location));

                if (lastLocation == null)
                    lastLocation = location;

                Log.Debug(logTag, "Bearing " + location.Bearing);
                Log.Debug(logTag, "Distance " + location.DistanceTo(lastLocation));

                var parametros = GetParametros();
                if (parametros == null)
                    return;

                if (parametros.IdVendedor == 0)
                    return;

                if (parametros.IdEquipo == 0)
                    return;

                var clienteHttp = new HttpClient
                {
                    BaseAddress = new System.Uri($"http://{parametros.HostApl}"),
                    Timeout = TimeSpan.FromSeconds(10)
                };
                clienteHttp.DefaultRequestHeaders.Accept.Clear();
                clienteHttp.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                GuardarUbicacionLocal(location.Latitude, location.Longitude);

                ////CHECK FOR INTERNET
                if (CheckInternetConnection())
                {
                    GuardarUbicacionServidor(clienteHttp, parametros.IdEquipo);
                    GuardarUltimaUbicacionServidor(clienteHttp);
                }
            }
            catch (Exception ex)
            {
                Log.Info("TrackerX", ex.Message);
                Logger.AddLogEntry($"Error: {ex.Message}\n\n{ex.Source}\n\n{ex.StackTrace}");
                Log.Debug(logTag, "Error capturado y guardado en el log");
            }
        }

        private bool CheckInternetConnection()
        {
            var connectivityManager = (ConnectivityManager)GetSystemService(ConnectivityService);
            var activeConnection = connectivityManager.ActiveNetworkInfo;
            var isOnline = (activeConnection != null) && activeConnection.IsConnected && (activeConnection.Type == ConnectivityType.Wifi || activeConnection.Type == ConnectivityType.Mobile);

            return isOnline;
        }

        private HttpClient GetHttpClientInstance(string host)
        {
            var clienteHttp = new HttpClient
            {
                BaseAddress = new System.Uri($"http://{host}"),
                Timeout = TimeSpan.FromSeconds(10)
            };
            clienteHttp.DefaultRequestHeaders.Accept.Clear();
            clienteHttp.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            return clienteHttp;
        }

        public void OnLocationChanged(Location location)
        {
            UpdatedLocation = location;
        }
        public void OnProviderDisabled(string provider)
        {
            this.ProviderDisabled(this, new ProviderDisabledEventArgs(provider));
        }

        public void OnProviderEnabled(string provider)
        {
            this.ProviderEnabled(this, new ProviderEnabledEventArgs(provider));
        }

        public void OnStatusChanged(string provider, Availability status, Bundle extras)
        {
            //switch (status)
            //{
            //    case Availability.Available:
            //        Logger.AddLogEntry("Estado de gps: disponible");
            //        break;
            //    case Availability.OutOfService:
            //        Logger.AddLogEntry("Estado de gps: fuera de servicio");
            //        break;
            //    case Availability.TemporarilyUnavailable:
            //        Logger.AddLogEntry("Estado de gps: temporalmente deshabilitado");
            //        break;
            //    default:
            //        break;
            //}
            this.StatusChanged(this, new StatusChangedEventArgs(provider, status, extras));
        }

        #region Acceso a BD

        #region Consultas

        private List<GpsVendedor> ConsultarStatusGps(BaseDeDatos<GpsVendedor> conn)
        {
            var gpsData = conn.Get();
            return gpsData;
        }

        private ParametrizarDb GetParametros()
        {
            var logg = new AndroidLog();

            try
            {
                using (var accesoParams = new BaseDeDatos<ParametrizarDb>())
                {
                    var parametros = accesoParams.GetFirst(x => x.Id == 1);
                    return parametros;
                }
            }
            catch (Exception ex)
            {
                logg.AddExceptionLogEntry(ex);
                return null;
            }
        }

        private long GetExecutionTime()
        {
            var logg = new AndroidLog();

            try
            {
                using (var accesoParams = new BaseDeDatos<ParametrizarDb>())
                {
                    var parametros = accesoParams.GetFirst(x => x.Id == 1);
                    if (parametros == null)
                        return 20000;

                    return parametros.TiempoActualizacionGps != 0 ? (parametros.TiempoActualizacionGps * 1000) : 20000;
                }
            }
            catch (Exception ex)
            {
                logg.AddExceptionLogEntry(ex);
                return 20000;
            }
        }

        private GpsVendedor ConsultarUltimoStatus(LocationBdAccess<GpsVendedor> conn)
        {
            try
            {
                var gpsData = conn.Get(null, 0, x => x.Id);
                return gpsData.Any() ? gpsData[0] : null;
            }
            catch (Exception ex)
            {
                Logger.AddLogEntry($"Error: {ex.Message}\n\n{ex.Source}\n\n{ex.StackTrace}");
                Log.Debug(logTag, "Error capturado y guardado en el log");
            }

            return null;
        }

        #endregion

        #region Insert

        private void GuardarUbicacionLocal(double latitud, double longitud)
        {
            try
            {
                ParametrizarDb parametros = null;

                Task.Run(() =>
                {
                    using (var connParams = new BaseDeDatos<ParametrizarDb>())
                    {
                        parametros = connParams.GetFirst(x => x.Id == 1);
                    }

                    if (parametros == null) return;
                    if (parametros.IdVendedor == 0) return;
                    if (parametros.IdEquipo == 0) return;

                    var nuevaUbicacion = new UbicacionGeograficaDb
                    {
                        VendedorId = parametros.IdVendedor,
                        Latitud = latitud,
                        Longitud = longitud,
                        FechaRegistro = DateTime.Now,
                        EquipoId = parametros.IdEquipo
                    };

                    using (var connGps = new LocationBdAccess<UbicacionGeograficaDb>())
                    {
                        connGps.Insert(nuevaUbicacion);
                    }

                    var lLocation = new UltimaPosicionDb
                    {
                        VendedorId = parametros.IdVendedor,
                        Latitud = latitud,
                        Longitud = longitud,
                        Fecha = DateTime.Now,
                        EquipoId = parametros.IdEquipo,
                        FechaUltimoPedido = null,
                        NoDocumentoUltimoPedido = null
                    };

                    using (var connLastLocation = new LocationBdAccess<UltimaPosicionDb>())
                    {
                        var data = connLastLocation.Get();

                        if (data.Count == 0)
                            connLastLocation.Insert(lLocation);

                        if (data.Count > 0)
                            connLastLocation.Update(lLocation);
                    }
                });
            }
            catch (Exception ex)
            {
                Logger.AddExceptionLogEntry(ex);
            }

        }

        private void SaveStatus(GpsStatus estado)
        {
            try
            {
                using (var accesoParams = new BaseDeDatos<ParametrizarDb>())
                using (var accesoGps = new LocationBdAccess<GpsVendedor>())
                {
                    var parametros = GetParametros();
                    if (parametros == null)
                        return;

                    if (parametros.IdVendedor == 0)
                        return;

                    if (parametros.IdEquipo == 0)
                        return;

                    var ultimoEstadoGuardado = ConsultarUltimoStatus(accesoGps);
                    var estadoGuardado = false;

                    if (ultimoEstadoGuardado == null)
                    {
                        GuardarStatusGpsLocal(estado, parametros, accesoGps);
                    }
                    else
                    {
                        estadoGuardado = ultimoEstadoGuardado.GpsEncendido;

                        if ((estado == GpsStatus.Encendido) != estadoGuardado)
                            ultimoEstadoGuardado.GpsEncendido = !ultimoEstadoGuardado.GpsEncendido;

                        ultimoEstadoGuardado.EquipoId = parametros.IdEquipo;
                        ultimoEstadoGuardado.FechaRegistro = DateTime.Now;
                        ultimoEstadoGuardado.VendedorId = parametros.IdVendedor;

                        accesoGps.Update(ultimoEstadoGuardado);
                    }

                    if (CheckInternetConnection())
                    {
                        if (ultimoEstadoGuardado == null || (estado == GpsStatus.Encendido) != estadoGuardado)
                        {
                            //GuardarEstadoGpsServidor(GetHttpClientInstance(parametros.HostApl), parametros.IdVendedor);
                            ActualizarEstadoGpsServidor(GetHttpClientInstance(parametros.HostApl));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.AddExceptionLogEntry(ex);
            }
        }

        private void GuardarStatusGpsLocal(GpsStatus status, ParametrizarDb parametros, LocationBdAccess<GpsVendedor> connGps)
        {
            try
            {
                if (parametros == null) return;
                if (parametros.IdVendedor == 0) return;
                if (parametros.IdEquipo == 0) return;

                var gpsStatus = new GpsVendedor
                {
                    VendedorId = parametros.IdVendedor,
                    GpsEncendido = status == GpsStatus.Encendido,
                    FechaRegistro = DateTime.Now,
                    EquipoId = parametros.IdEquipo
                };

                connGps.Insert(gpsStatus);
            }
            catch (Exception ex)
            {
                Logger.AddExceptionLogEntry(ex);
            }
        }

        private void GuardarEstadoGpsServidor(HttpClient clienteHttp, int vendedorId)
        {
            var url = $"WebApi/Vendedores/Nuevo/Ubicacion/StatusGpsVendedor/{vendedorId}";

            try
            {
                GpsVendedor gpsStatus = null;

                using (var conn = new LocationBdAccess<GpsVendedor>())
                {
                    gpsStatus = conn.GetFirst(x => x.Id > 0);
                }

                if (gpsStatus == null) return;
                var locationDataJson = JsonConvert.SerializeObject(gpsStatus);
                var content = new StringContent(locationDataJson, Encoding.UTF8, "application/json");

                Task.Run(async () =>
                {
                    var resp = await clienteHttp.PostAsync(url, content);
                    var dato = await resp.Content.ReadAsStringAsync();

                    if (!CheckHttpResponse(resp)) return;
                });
            }
            catch (Exception ex)
            {
                Logger.AddExceptionLogEntry(ex);
            }
        }

        private void ActualizarEstadoGpsServidor(HttpClient clienteHttp)
        {
            var url = "WebApi/Vendedores/Ubicacion/ActualizarEstadoGps";

            try
            {
                GpsVendedor gpsStatus = null;

                using (var conn = new LocationBdAccess<GpsVendedor>())
                {
                    gpsStatus = conn.GetFirst(x => x.Id > 0);
                }

                if (gpsStatus == null) return;
                var locationDataJson = JsonConvert.SerializeObject(gpsStatus);
                var content = new StringContent(locationDataJson, Encoding.UTF8, "application/json");

                Task.Run(async () =>
                {
                    var resp = await clienteHttp.PostAsync(url, content);
                    var dato = await resp.Content.ReadAsStringAsync();

                    if (!CheckHttpResponse(resp)) return;
                });
            }
            catch (Exception ex)
            {
                Logger.AddExceptionLogEntry(ex);
            }
        }

        private void GuardarUbicacionServidor(HttpClient clienteHttp, short equipoId)
        {
            try
            {
                List<UbicacionGeograficaDb> locationData = null;

                using (var conn = new LocationBdAccess<UbicacionGeograficaDb>())
                {
                    locationData = conn.Get();
                }

                if (!locationData.Any()) return;
                var locationDataJson = JsonConvert.SerializeObject(locationData);
                var content = new StringContent(locationDataJson, Encoding.UTF8, "application/json");

                Task.Run(async () =>
                {
                    var resp = await clienteHttp.PostAsync($"WebApi/Vendedores/Nuevo/Ubicacion/UbicacionGeografica/{equipoId}", content);
                    var dato = await resp.Content.ReadAsStringAsync();

                    if (!CheckHttpResponse(resp)) return;

                    using (var conn = new LocationBdAccess<UbicacionGeograficaDb>())
                    {
                        conn.DeleteAll();
                    }
                });
            }
            catch (Exception ex)
            {
                Logger.AddExceptionLogEntry(ex);
            }
        }

        private void GuardarUltimaUbicacionServidor(HttpClient clienteHttp)
        {
            try
            {
                List<UltimaPosicionDb> lastLocationData;

                using (var conn = new LocationBdAccess<UltimaPosicionDb>())
                {
                    lastLocationData = conn.Get();
                }

                if (!lastLocationData.Any()) return;
                var locationDataJson = JsonConvert.SerializeObject(lastLocationData[0]);
                var content = new StringContent(locationDataJson, Encoding.UTF8, "application/json");

                Task.Run(async () =>
                {
                    var resp = await clienteHttp.PostAsync($"WebApi/Vendedores/Nuevo/Ubicacion/UltimaUbicacion", content);
                    var dato = await resp.Content.ReadAsStringAsync();
                    CheckHttpResponse(resp);
                });
            }
            catch (Exception ex)
            {
                Logger.AddExceptionLogEntry(ex);
            }


        }

        private void GuardarGpsServidor(HttpClient clienteHttp, int vendedorId)
        {
            var url = $"WebApi/Vendedores/Nuevo/Ubicacion/StatusGps/{vendedorId}";

            try
            {
                List<GpsVendedor> gpsStatus;

                using (var conn = new LocationBdAccess<GpsVendedor>())
                {
                    gpsStatus = conn.Get();


                    if (!gpsStatus.Any()) return;
                    var locationDataJson = JsonConvert.SerializeObject(gpsStatus);
                    var content = new StringContent(locationDataJson, Encoding.UTF8, "application/json");

                    Task.Run(async () =>
                    {
                        var resp = await clienteHttp.PostAsync(url, content);
                        var dato = await resp.Content.ReadAsStringAsync();

                        if (!CheckHttpResponse(resp)) return;
                        conn.DeleteAll();
                    });
                }
            }
            catch (Exception ex)
            {
                Logger.AddExceptionLogEntry(ex);
            }
        }

        private enum GpsStatus
        {
            Apagado = 0,
            Encendido = 1
        }

        private bool CheckHttpResponse(HttpResponseMessage response)
        {
            switch (response.StatusCode)
            {
                case System.Net.HttpStatusCode.OK:
                    return true;

                case System.Net.HttpStatusCode.BadRequest:
                    throw new HttpRequestException("La solicitud contiene una estructura erronea!");

                case System.Net.HttpStatusCode.Forbidden:
                    throw new HttpRequestException("No tiene permisos para acceder a este sitio!");

                case System.Net.HttpStatusCode.InternalServerError:
                    throw new HttpRequestException("Ocurrió un error en el servidor al procesar la solicitud!");

                case System.Net.HttpStatusCode.NotFound:
                    throw new HttpRequestException("La dirección o el archivo al que intenta acceder no existe en el servidor!");

                default:
                    throw new HttpRequestException($"Error!\n\nCodigo de la respuesta: {response.StatusCode}");
            }
        }

        #endregion

        #endregion

    }
}