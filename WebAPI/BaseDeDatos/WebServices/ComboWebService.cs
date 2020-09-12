using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.Context.ServidorModels.Combos;
using WebAPI.BaseDeDatos.Context.ServidorModels.Enums;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class ComboWebService
    {
        #region Constructor

        public ComboWebService(BDPlusEntities db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos

        private List<RegimenMovil> RegimenList(short regimenId = 0)
        {
            return (from r in _db.Regimen
                where (regimenId == 0 || r.RegimenId == regimenId)
                        && r.Estado == 1
                select new RegimenMovil
                {
                    RegimenId = r.RegimenId,
                    Descripcion = r.Descripcion
                })
                .OrderByDescending(x => x.Descripcion)
                .ToList();
        }

        private List<ContribuyenteMovil> TipoContribuyenteList(short contribuyenteId = 0)
        {
            return (from tc in _db.TipoDeContribuyentes
                    where (contribuyenteId == 0 || tc.TipoDeContribuyenteId == contribuyenteId)
                            && tc.Estado == 1
                    select new ContribuyenteMovil
                    {
                        TipoContribuyenteId = tc.TipoDeContribuyenteId,
                        RegimenId = tc.RegimenId,
                        Descripcion = tc.Descripcion
                    })
                    .OrderByDescending(x => x.Descripcion)
                    .ToList();
        }

        private List<TipoDocumentoMovil> TipoDocumentoList(short tipoDocumentoId = 0)
        {
            return (from td in _db.TipoDeDocumentoes
                    where (tipoDocumentoId == 0 || td.TipoDeDocumentoId == tipoDocumentoId)
                            && td.Estado == 1
                            && td.TipoDeDocumentoId != 2
                    select new TipoDocumentoMovil
                    {
                        TipoDocumentoId = td.TipoDeDocumentoId,
                        Descripcion = td.Descripcion
                    })
                    .OrderByDescending(x => x.Descripcion)
                    .ToList();
        }

        private List<DepartamentoMovil> DepartamentoList(short departamentoId = 0)
        {
            return (from d in _db.Departamentos
                    where (departamentoId == 0 || d.DepartamentoId == departamentoId)
                    select new DepartamentoMovil
                    {
                        DepartamentoId = d.DepartamentoId,
                        Descripcion = d.Descripcion,
                        PaisId = d.PaisId
                    })
                    .OrderByDescending(x => x.Descripcion)
                    .ToList();
        }

        private List<CiudadMovil> CiudadList(short ciudadId = 0)
        {
            return (from c in _db.Ciudads
                    where (ciudadId == 0 || c.CiudadId == ciudadId)
                    select new CiudadMovil
                    {
                        CiudadId = c.CiudadId,
                        Descripcion = c.Descripcion,
                        DepartamentoId = c.DepartamentoId
                    })
                    .OrderByDescending(x => x.Descripcion)
                    .ToList();
        }

        private List<BarrioMovil> BarrioList(short barrioId = 0)
        {
            return (from b in _db.Barrios
                    where (barrioId == 0 || b.BarrioId== barrioId)
                    select new BarrioMovil
                    {
                        BarrioId = b.BarrioId,
                        Descripcion = b.Descripcion,
                        CiudadId = b.CiudadId
                    })
                    .OrderByDescending(x => x.Descripcion)
                    .ToList();
        }

        public List<RutaMovil> RutasList(int vendedorId)
        {
            return (from r in _db.Rutas
                    where r.VendedorId == vendedorId
                          && r.Estado == (int)Estado.Activo
                          && r.Zona.Estado == (int)Estado.Activo
                    select new RutaMovil
                    {
                        RutaId = r.RutaId,
                        Descripcion = r.Descripcion,
                        VendedorId = r.VendedorId,
                        SucursalId = r.SucursalId,
                        ZonaId = r.ZonaId,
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

                    })
                    .OrderByDescending(x => x.Descripcion)
                    .ToList();
        }

        public AppCombos GetAppCombos(int idVendedor)
        {
            return new AppCombos
            {
                ComboBarrio = BarrioList(),
                ComboCiudad = CiudadList(),
                ComboDepartamento = DepartamentoList(),
                ComboDocumento = TipoDocumentoList(),
                ComboRegimen = RegimenList(),
                ComboContribuyente = TipoContribuyenteList(),
                ComboRuta = RutasList(idVendedor)
            };
        }

        #endregion
    }
}