using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.Model.AppModels;
using Pedidos.Sqlite;
using Pedidos.Model.AppModels.Enums;

namespace Pedidos.LocalServices
{
    public class RutasLocalService : IConnectionRutas
    {
        

        public RutasLocalService()
        {
            
        }

        public async Task<RutaMovil> CargarRutaDiaria(int vendedorId, int actualDay)
        {
            return await Task.Run(() => GetRuta(vendedorId, actualDay));
        }

        private RutaMovil GetRuta(int vendedorId, int actualDay)
        {
            var ruta =  (from r in UnitOfWorkGlobal.RutasRepository.GetQuerable()
                    from rc in UnitOfWorkGlobal.ClientesRutasRepository.GetQuerable()
                    where 
                        rc.RutaId == r.RutaId
                        && r.VendedorId == vendedorId
                          && (actualDay == 0 ||
                             (actualDay == (int)DiaDeLaSemana.Lunes ? r.Lunes :
                              actualDay == (int)DiaDeLaSemana.Martes ? r.Martes :
                              actualDay == (int)DiaDeLaSemana.Miercoles ? r.Miercoles :
                              actualDay == (int)DiaDeLaSemana.Jueves ? r.Jueves :
                              actualDay == (int)DiaDeLaSemana.Viernes ? r.Viernes :
                              actualDay == (int)DiaDeLaSemana.Sabado ? r.Sabado : r.Domingo))
                    group rc by new
                    {
                        r.RutaId,
                        r.Descripcion,
                        r.VendedorId,
                        r.SucursalId,
                        r.ZonaId,
                        r.ZonaDescripcion,
                        r.Lunes,
                        r.Martes,
                        r.Miercoles,
                        r.Jueves,
                        r.Viernes,
                        r.Sabado,
                        r.Domingo
                    } into a
                    select new RutaMovil
                    {
                        RutaId = a.Key.RutaId,
                        Descripcion = a.Key.Descripcion,
                        CantidadClientes = a.Select(x => x.ClienteId).Count(),
                        VendedorId = a.Key.VendedorId,
                        SucursalId = a.Key.SucursalId,
                        ZonaId = a.Key.ZonaId,
                        ZonaDescripcion = a.Key.ZonaDescripcion,
                        DiasRuta = new DiasDeSemana
                        {
                            Lunes = a.Key.Lunes,
                            Martes = a.Key.Martes,
                            Miercoles = a.Key.Miercoles,
                            Jueves = a.Key.Jueves,
                            Viernes = a.Key.Viernes,
                            Sabado = a.Key.Sabado,
                            Domingo = a.Key.Domingo
                        }

                    }).FirstOrDefault();

            return ruta;
        }

        public async Task<List<RutaMovil>> CargarRutas(int idVendedor, int criterio)
        {
            return await Task.Run(() => GetRutas(idVendedor ,criterio));
        }

        private List<RutaMovil> GetRutas(int vendedorId, int criterio)
        {
            var cRepo = UnitOfWorkGlobal.ClientesRutasRepository.GetQuerable();
            var rts = UnitOfWorkGlobal.RutasRepository.Get();

            var rutas = (from r in UnitOfWorkGlobal.RutasRepository.GetQuerable()
                         where 
                            r.VendedorId == vendedorId
                         select new RutaMovil
                         {
                             RutaId = r.RutaId,
                             Descripcion = r.Descripcion,
                             VendedorId = r.VendedorId,
                             SucursalId = r.SucursalId,
                             ZonaId = r.ZonaId,
                             ZonaDescripcion = r.ZonaDescripcion,
                             CantidadClientes = cRepo.Count(cc => cc.RutaId == r.RutaId),
                             DiasRuta = new DiasDeSemana
                             {
                                 Lunes = r.Lunes,
                                 Martes = r.Martes,
                                 Miercoles = r.Miercoles,
                                 Jueves = r.Jueves,
                                 Viernes = r.Viernes,
                                 Sabado = r.Sabado,
                                 Domingo = r.Domingo
                             }

                         }).ToList();

            return rutas;
        }

        public async Task<Tuple<string, string>> GetInfoRuta(short rutaId)
        {
            return await Task.Run(() => InfoRutaZona(rutaId));
        }

        public Tuple<string, string> InfoRutaZona(short rutaId)
        {
            if (rutaId == 0) return new Tuple<string, string>("Extra Ruta", "Sin Zona");

            var result = (from r in UnitOfWorkGlobal.RutasRepository.GetQuerable()
                          from z in UnitOfWorkGlobal.ZonaRepository.GetQuerable()
                          where r.RutaId == rutaId
                          && r.ZonaId == z.ZonaId
                          select new
                          {
                              ruta = r.Descripcion,
                              zona = z.Descripcion
                          }).FirstOrDefault();

            return result == null ? new Tuple<string, string>("Extra Ruta", "Sin Zona")
                                  : new Tuple<string, string>(result.ruta, result.zona);
        }
    }
}
