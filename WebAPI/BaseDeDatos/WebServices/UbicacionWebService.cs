using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.Tools;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class UbicacionWebService : Herramientas<LocalizacionVendedor>
    {
        #region Constructor

        public UbicacionWebService(BDPlusEntities db) : base(db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos

        public void InsertarUbicacion(List<UbicacionGeograficaDb> ubicaciones, short equipoId)
        {
            var locList = new List<LocalizacionVendedor>();
            var consecutivo = Consecutivo(x => x.Id, y => y.EquipoId == equipoId);
            var nextC = consecutivo;

            foreach (var i in ubicaciones)
            {
                var serverLocations = EntityConverter.LocalLocationtoToServerLocation(i, nextC);
                locList.Add(serverLocations);
                nextC++;

                var serverData = RegistroVendedor(i.VendedorId);
                if (serverData == null)
                {
                    var serverLastLocationLocation = EntityConverter.LocalPositionToServerPosition(i);
                    _db.LocalizacionVendedorActuals.Add(serverLastLocationLocation);
                }
                else
                {
                    serverData.Latitud = i.Latitud;
                    serverData.Longitud = i.Longitud;
                    serverData.FechaUltimaLocalizacion = i.FechaRegistro;
                }
            }

            _db.LocalizacionVendedors.AddRange(locList);
            _db.SaveChanges();
        }

        public void InsertarUltimaUbicacion(UltimaPosicionDb lastLocation)
        {
            var serverData = RegistroVendedor(lastLocation.VendedorId);

            if (serverData == null)
            {
                var serverLastLocationLocation = EntityConverter.LocalPositionToServerPosition(lastLocation);
                _db.LocalizacionVendedorActuals.Add(serverLastLocationLocation);
            }
            else
            {
                serverData.Latitud = lastLocation.Latitud;
                serverData.Longitud = lastLocation.Longitud;
                serverData.FechaUltimaLocalizacion = lastLocation.Fecha;
            }

            _db.SaveChanges();
        }

        public void ActualizarEstadoGps(GpsVendedor estadoActual)
        {
            _db.EstadoGpsVendedors.Add(EntityConverter.LocalGpsToServerGps(estadoActual, GetConsecutivoGps(estadoActual.EquipoId)));
            _db.SaveChanges();
        }

        public void ActualizarUltimoPedido(PedidoMovil pedido)
        {
            var serverData = RegistroVendedor(pedido.VendedorId);

            if (serverData != null)
            {
                serverData.FechaUltimoPedido = pedido.FechaPedido;
                serverData.NoDocumentoUltimoPedido = pedido.PedidoId;
                _db.SaveChanges();
            }
        }

        public void InsertarStatusGps(List<GpsVendedor> estadosGpsLocales, int vendedorId)
        {
            var gpsList = new List<EstadoGpsVendedor>();

            var consecutivo = GetConsecutivoGps(estadosGpsLocales[0].EquipoId);
            var nextC = consecutivo;

            foreach (var i in estadosGpsLocales)
            {
                var serverGps = EntityConverter.LocalGpsToServerGps(i, nextC);
                gpsList.Add(serverGps);
                nextC++;
            }

            _db.EstadoGpsVendedors.AddRange(gpsList);
            _db.SaveChanges();
        }

        public void InsertaStatusGps(GpsVendedor estadoGpsLocal, int vendedorId)
        {
            _db.EstadoGpsVendedors.Add(EntityConverter.LocalGpsToServerGps(estadoGpsLocal, GetConsecutivoGps(estadoGpsLocal.EquipoId)));

            _db.SaveChanges();
        }

        public List<UbicacionGeograficaDb> GetServerLocations(int vendedorId)
        {
            var locations = (from x in _db.LocalizacionVendedors
                             where x.VendedorId == vendedorId
                             select new UbicacionGeograficaDb
                             {
                                 VendedorId = x.VendedorId,
                                 FechaRegistro = x.Fecha,
                                 Latitud = x.Latitud,
                                 Longitud = x.Longitud
                             }).ToList();

            return locations;
        }

        private LocalizacionVendedorActual RegistroVendedor(int vendedorId)
        {
            var result = (from x in _db.LocalizacionVendedorActuals
                          where x.VendedorId == vendedorId
                          select x).FirstOrDefault();
            return result;
        }

        private EstadoGpsVendedor RegistroEstadoGpsVendedor(int vendedorId)
        {
            var result = (from x in _db.EstadoGpsVendedors
                          where x.VendedorId == vendedorId
                          select x).FirstOrDefault();
            return result;
        }

        public int GetConsecutivoGps(int equipoId)
        {
            var dbContext = new Herramientas<EstadoGpsVendedor>(_db);
            var consecutivo = dbContext.Consecutivo(x => x.Id, y => y.EquipoId == equipoId);
            return consecutivo;
        }

        #endregion
    }
}