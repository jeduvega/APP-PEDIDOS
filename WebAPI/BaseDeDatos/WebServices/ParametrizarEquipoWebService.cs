using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class ParametrizarEquipoWebService
    {
        #region Constructor

        public ParametrizarEquipoWebService(BDPlusEntities db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos

        public ParametrizarCajaMovil GetParametrosEquipo(short equipoId)
        {
            return (from pc in _db.ParametrizarCajas
                    join s in _db.Sucursals on pc.SucursalId equals s.SucursalId
                    where pc.EquipoId == equipoId
                    select new ParametrizarCajaMovil
                    {
                        EquipoId = pc.EquipoId,
                        BodegaId = pc.BodegaId,
                        SucursalId = pc.SucursalId,
                        CentroDeCostoId = pc.CentroCostoId,
                        EmpresaId = s.EmpresaId,
                        ExigeOrden = pc.ExigeOrdenClientePedido,
                        TiempoActualizacionGps = pc.TiempoGps,
                        ValorMinimoPedido = pc.ValorMinimoPedido,
                        ValorMinimoFactura = pc.ValorMinimoFactura,
                        VenderConCanal = pc.VenderConCanal,
                        VenderConLista = pc.VenderConLista,
                        MensajeFactura = pc.MensajeFacturaPequeña,
                        MensajePieFactura = pc.MensajePieFacturaPequeña,
                        MensajeRemision = pc.MensajeRemision,
                        MensajePieRemision = pc.MensajePieRemision
                    }).FirstOrDefault();
        }

        public double GetValorVentaMinimaPedido(short equipoId)
        {
            return (from pc in _db.ParametrizarCajas
                    join s in _db.Sucursals on pc.SucursalId equals s.SucursalId
                    where 
                        pc.EquipoId == equipoId
                    select pc.ValorMinimoPedido).FirstOrDefault();
        }

        public double GetValorVentaMinimaFactura(short equipoId)
        {
            return (from pc in _db.ParametrizarCajas
                    join s in _db.Sucursals on pc.SucursalId equals s.SucursalId
                    where
                        pc.EquipoId == equipoId
                    select pc.ValorMinimoFactura).FirstOrDefault();
        }

        public ResolucionDianDb GetResolucionEquipo(short equipoId)
        {
            var fecha = DateTime.Now;

            var resolucion = (from x in _db.ResolucionDians
                              where
                                x.EquipoId == equipoId
                                && x.Estado == 1
                                && DbFunctions.TruncateTime(x.FechaResolucion) <= fecha
                                && DbFunctions.TruncateTime(x.FechaVencimiento) >= fecha
                              select new ResolucionDianDb
                              {
                                  ResolucionId = x.ResolucionId,
                                  EquipoId = x.EquipoId,
                                  FechaResolucion = x.FechaResolucion, 
                                  FechaVencimiento = x.FechaVencimiento,
                                  NoResolucion = x.NumeroResolucion,
                                  NumeroIni = x.NumeroIni,
                                  NumeroFin = x.NumeroFin,
                                  Prefijo = x.Prefijo,
                                  Resolucion = x.Resolucion
                              }).FirstOrDefault();

            return resolucion;
        }

        public short GetNroEquipoXImei(string imeiMovil)
        {
            var fecha = DateTime.Now;

            var equipo = (from x in _db.ParametrizarCajas
                              where
                                x.Imei == imeiMovil
                              select x.EquipoId).FirstOrDefault();

            if (equipo == 0)
                throw new Exception($"El dispositivo nro: {imeiMovil} no posee un nro. de equipo asignado en el sistema.");

            return equipo;
        }

        #endregion
    }
}