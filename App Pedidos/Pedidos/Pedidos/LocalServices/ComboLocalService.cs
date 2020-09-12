using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.Model.AppModels;
using Pedidos.Model.AppModels.Combos;
using Pedidos.Sqlite;

namespace Pedidos.LocalServices
{
    public class ComboLocalService : IConnectionCombos
    {
        

        public ComboLocalService()
        {
            
        }

        private List<RegimenMovil> RegimenList(short regimenId = 0)
        {
            return (from r in UnitOfWorkGlobal.RegimenRepository.GetQuerable()
                    where (regimenId == 0 || r.RegimenId == regimenId)
                    select new RegimenMovil
                    {
                        RegimenId = r.RegimenId,
                        Descripcion = r.Descripcion
                    })
                    .OrderBy(y => y.Descripcion)
                    .ToList();
        }

        private List<ContribuyenteMovil> TipoContribuyenteList(short contribuyenteId = 0)
        {
            return (from tc in UnitOfWorkGlobal.TipoContribuyenteRepository.GetQuerable()
                    where (contribuyenteId == 0 || tc.TipoContribuyenteId == contribuyenteId)
                    select new ContribuyenteMovil
                    {
                        TipoContribuyenteId = tc.TipoContribuyenteId,
                        RegimenId = tc.RegimenId,
                        Descripcion = tc.Descripcion
                    })
                    .OrderBy(y => y.Descripcion)
                    .ToList();
        }

        //private List<TipoDocumentoMovil> TipoDocumentoList(short tipoDocumentoId = 0)
        //{
        //    return (from td in 
        //            where (tipoDocumentoId == 0 || td.TipoDeDocumentoId == tipoDocumentoId)
        //                    && td.Estado == 1
        //            select new TipoDocumentoMovil
        //            {
        //                TipoDocumentoId = td.TipoDeDocumentoId,
        //                Descripcion = td.Descripcion
        //            }).ToList();
        //}

        private List<DepartamentoMovil> DepartamentoList(short departamentoId = 0)
        {
            return (from d in UnitOfWorkGlobal.DepartamentoRepository.GetQuerable()
                    where (departamentoId == 0 || d.DepartamentoId == departamentoId)
                    select new DepartamentoMovil
                    {
                        DepartamentoId = d.DepartamentoId,
                        Descripcion = d.Descripcion,
                        PaisId = d.PaisId
                    })
                    .OrderBy(y => y.Descripcion)
                    .ToList();
        }

        private List<CiudadMovil> CiudadList(short ciudadId = 0)
        {
            return (from c in UnitOfWorkGlobal.CiudadRepository.GetQuerable()
                    where (ciudadId == 0 || c.CiudadId == ciudadId)
                    select new CiudadMovil
                    {
                        CiudadId = c.CiudadId,
                        Descripcion = c.Descripcion,
                        DepartamentoId = c.DepartamentoId
                    })
                    .OrderBy(y => y.Descripcion)
                    .ToList();
        }

        private List<BarrioMovil> BarrioList(short barrioId = 0)
        {
            return (from b in UnitOfWorkGlobal.BarrioRepository.GetQuerable()
                    where (barrioId == 0 || b.BarrioId == barrioId)
                    select new BarrioMovil
                    {
                        BarrioId = b.BarrioId,
                        Descripcion = b.Descripcion,
                        CiudadId = b.CiudadId
                    })
                    .OrderBy(y => y.Descripcion)
                    .ToList();
        }

        private List<TipoDocumentoMovil> DocumentoList(short tDocumento = 0)
        {
            return (from td in UnitOfWorkGlobal.TipoDocumentoRepository.GetQuerable()
                    where (tDocumento == 0 || td.TipoDocumentoId == tDocumento)
                    select new TipoDocumentoMovil
                    {
                        TipoDocumentoId = td.TipoDocumentoId,
                        Descripcion = td.Descripcion
                    })
                    .OrderBy(y => y.Descripcion)
                    .ToList();
        }

        private List<RutaMovil> RutasList()
        {
            return (from r in UnitOfWorkGlobal.RutasRepository.GetQuerable()
                    where
                        r.VendedorId == App.LocalData.IdVendedor
                    select new RutaMovil
                    {
                        RutaId = r.RutaId,
                        Descripcion = r.Descripcion,
                        SucursalId = r.SucursalId,
                        ZonaId = r.ZonaId
                    })
                    .OrderBy(y => y.Descripcion)
                    .ToList();
        }

        public async Task<AppCombos> GetAppCombos(int idVendedor)
        {
            return await Task.Run(() => CombosData());
        }

        private AppCombos CombosData()
        {
            var combos = new AppCombos
            {
                ComboBarrio = BarrioList(),
                ComboCiudad = CiudadList(),
                ComboDepartamento = DepartamentoList(),
                ComboDocumento = DocumentoList(),
                ComboRegimen = RegimenList(),
                ComboContribuyente = TipoContribuyenteList(),
                ComboRuta = RutasList()
            };

            return combos;
        }
    }
}
