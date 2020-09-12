using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.Context.ServidorModels.EnSas;
using WebAPI.BaseDeDatos.Context.ServidorModels.Enums;
using WebAPI.BaseDeDatos.Tools;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class CambioDeMercanciaWebService : Herramientas<CambioDeMercancia>
    {
        #region Constructor

        public CambioDeMercanciaWebService(BDPlusEntities db) : base(db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos

        //Para guardar, crear una clase que contenga la entrada y la salida
        public void NuevoCambio(CambioDeMercanciaMovil cambioDeMercancia)
        {
            AgregarNuevoCambio(cambioDeMercancia);
            AgregarInsercionMovimientoXProcesar(cambioDeMercancia);

            _db.SaveChanges();
        }

        private void AgregarNuevoCambio(CambioDeMercanciaMovil cambio)
        {
            var cambioServidor = EntityConverter.CambioMovilToCambioServidor(GetNoDocumentoCambio(), cambio);
            _db.CambioDeMercancias.Add(cambioServidor);
        }

        private string GetNoDocumentoCambio()
        {
            var consecutivo = Consecutivo(x => x.Consecutivo);
            return $"CA{consecutivo:00000000}";
        }

        private void AgregarInsercionMovimientoXProcesar(CambioDeMercanciaMovil cambio)
        {
            var movimientoXProcesar = EntityConverter.EntidadMovimiento(cambio, GetConsecutivoMovimiento());
            _db.MovimientosxProcesars.Add(movimientoXProcesar);
        }

        public long GetConsecutivoMovimiento()
        {
            var dbContext = new Herramientas<MovimientosxProcesar>(_db);
            var consecutivo = dbContext.Consecutivo(x => x.Id);
            return consecutivo;
        }

        public int GetNextIdCambio()
        {
            return Consecutivo(x => x.Consecutivo);
        }

        public List<CambioDeMercanciaMovil> GetListaDeCambiosEquipo(short equipoId, DateTime fechaApp)
        {
            var fecha = fechaApp.Date;
            var fechaSemana = fecha.AddDays(-7);

            var cambiosDeMercancia = (from x in _db.CambioDeMercancias
                                      join xa in _db.Personas on x.ClienteId equals xa.PersonaId
                                      where
                                            x.EquipoId == equipoId
                                            && DbFunctions.TruncateTime(x.Fecha) <= fecha
                                            && DbFunctions.TruncateTime(x.Fecha) >= fechaSemana
                                      select new CambioDeMercanciaMovil
                                      {
                                          CambioId = x.NoDocumento,
                                          Consecutivo = x.Consecutivo,
                                          ClienteId = x.ClienteId,
                                          Observacion = x.Observacion,
                                          FechaCambio = x.Fecha,
                                          FechaDeSitema = x.FechaDeSistema,
                                          Procesada = x.Procesada,
                                          NombreCliente = xa.NombreCompleto,
                                          DatosEmpresariales = new ParamsEmpresa
                                          {
                                              BodegaId = x.BodegaId,
                                              CentroDeCostoId = x.CentroCostoId,
                                              EquipoId = x.EquipoId,
                                              VendedorId = x.UsuarioId
                                          },
                                          EntradasSalidas = _db.CambioDeMercanciaDetalles
                                                                .Where(y => y.NoDocumento == x.NoDocumento)
                                                                .Select(xa => new CambioDeMercanciaDetalleMovil
                                                                  {
                                                                      CambioDetalleId = xa.Id,
                                                                      CambioId = xa.NoDocumento,
                                                                      CodigoAlterno = xa.CodigoAlterno,
                                                                      DescripcionLarga = xa.DescripcionLarga,
                                                                      ProductoId = xa.ProductoId,
                                                                      Unidades = xa.Unidades,
                                                                      Embalaje = xa.Embalaje,
                                                                      PrecioCosto = xa.PrecioCosto,
                                                                      PrecioCostoPromedio = xa.PrecioCostoPromedio,
                                                                      PrecioPublico = xa.PrecioPublico,
                                                                      TipoCambio = (TipoCambio)xa.TipoCambio
                                                                  }).ToList()
                                      }).ToList();

            return cambiosDeMercancia;
        }

        #endregion
    }
}