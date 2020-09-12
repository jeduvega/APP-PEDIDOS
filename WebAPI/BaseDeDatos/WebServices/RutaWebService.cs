using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.Context.ServidorModels.Enums;
using DiaDeLaSemana = WebAPI.BaseDeDatos.Context.ServidorModels.DiaDeLaSemana;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class RutaWebService
    {
        #region Constructor

        public RutaWebService(BDPlusEntities db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos

        //Obtiene la ruta del dia
        public RutaMovil GetRutaDiaria(int idVendedor, int actualDay)
        {
            var rutaDiaria = (from r in _db.Rutas
                              where
                                    r.VendedorId == idVendedor
                                    && r.Estado == 1
                                    && (actualDay == 0 ||
                                        (actualDay == (int)DiaDeLaSemana.Lunes
                                            ? r.Lun
                                            : actualDay == (int)DiaDeLaSemana.Martes
                                                ? r.Mar
                                                : actualDay == (int)DiaDeLaSemana.Miercoles
                                                    ? r.Mie
                                                    : actualDay == (int)DiaDeLaSemana.Jueves
                                                        ? r.Jue
                                                        : actualDay == (int)DiaDeLaSemana.Viernes
                                                            ? r.Vie
                                                            : actualDay == (int)DiaDeLaSemana.Sabado ? r.Sab : r.Dom))
                              select new RutaMovil
                              {
                                  RutaId = r.RutaId,
                                  Descripcion = r.Descripcion,
                                  VendedorId = r.VendedorId,
                                  SucursalId = r.SucursalId,
                                  ZonaId = r.ZonaId,
                                  ZonaDescripcion = r.Zona.Descripcion,
                                  DiasRuta = new DiasDeSemana
                                  {
                                      Lunes = r.Lun,
                                      Martes = r.Mar,
                                      Miercoles = r.Mie,
                                      Jueves = r.Jue,
                                      Viernes = r.Vie,
                                      Sabado = r.Sab,
                                      Domingo = r.Dom
                                  }
                              }).FirstOrDefault();

            return rutaDiaria;
        }

        //Obtiene la lista de rutas del vendedor
        public List<RutaMovil> GetRutas(int vendedorId, int criterio, short sucursalId)
        {
            var clientes = (from r in _db.Rutas
                            join rc in _db.RutasClientes on r.RutaId equals rc.RutaId
                            join c in _db.Clientes on rc.ClienteId equals c.PersonaId
                            join ccs in _db.ClienteCaracteristicaSucursals on new { c.PersonaId, sucursalId } equals new { ccs.PersonaId, sucursalId = ccs.SucursalId }
                            where
                                r.VendedorId == vendedorId
                                  && r.SucursalId == sucursalId
                                  && c.Estado == 1
                                  && r.Estado == 1
                                  && r.Zona.Estado == 1
                            group new { r, rc } by new
                            {
                                r.RutaId,
                            } into a
                            select new RutaMovil
                            {
                                RutaId = a.Key.RutaId,
                                CantidadClientes = a.Where(y => y.rc.RutaId == a.Key.RutaId).Select(x => x.rc.ClienteId).Count(),
                            }).ToList();

            var rutas = (from r in _db.Rutas
                         where
                             r.VendedorId == vendedorId
                               && r.SucursalId == sucursalId
                               && r.Estado == 1
                               && r.Zona.Estado == 1
                         select new RutaMovil
                         {
                             RutaId = r.RutaId,
                             Descripcion = r.Descripcion,
                             VendedorId = r.VendedorId,
                             SucursalId = r.SucursalId,
                             ZonaId = r.ZonaId,
                             ZonaDescripcion = r.Zona.Descripcion,
                             DiasRuta = new DiasDeSemana
                             {
                                 Lunes = r.Lun,
                                 Martes = r.Mar,
                                 Miercoles = r.Mie,
                                 Jueves = r.Jue,
                                 Viernes = r.Vie,
                                 Sabado = r.Sab,
                                 Domingo = r.Dom
                             }

                         }).ToList();

            return (from r in rutas
                    join cl in clientes on r.RutaId equals cl.RutaId into lj
                    from cl in lj.DefaultIfEmpty()
                    select new RutaMovil
                    {
                        RutaId = r.RutaId,
                        Descripcion = r.Descripcion,
                        VendedorId = r.VendedorId,
                        SucursalId = r.SucursalId,
                        ZonaId = r.ZonaId,
                        CantidadClientes = cl != null ? cl.CantidadClientes : 0,
                        ZonaDescripcion = r.Descripcion,
                        DiasRuta = new DiasDeSemana
                        {
                            Lunes = r.DiasRuta.Lunes,
                            Martes = r.DiasRuta.Martes,
                            Miercoles = r.DiasRuta.Miercoles,
                            Jueves = r.DiasRuta.Jueves,
                            Viernes = r.DiasRuta.Viernes,
                            Sabado = r.DiasRuta.Sabado,
                            Domingo = r.DiasRuta.Domingo
                        }

                    }).ToList();
        }

        public Tuple<string, string> GetInfoRutaZona(short rutaId)
        {
            if (rutaId == 0) return new Tuple<string, string>("Extra Ruta", "Sin Zona");

            var result = (from r in _db.Rutas
                          join z in _db.Zonas on r.ZonaId equals z.ZonaId
                          where r.RutaId == rutaId
                          select new
                          {
                              ruta = r.Descripcion,
                              zona = z.Descripcion
                          }).FirstOrDefault();

            return result == null ? new Tuple<string, string>("Extra Ruta", "Sin Zona")
                                  : new Tuple<string, string>(result.ruta, result.zona);
        }

        #endregion
    }
}