using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class GeneralInfoWebService
    {
        #region Constructor

        public GeneralInfoWebService(BDPlusEntities db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos

        public GlobalInfo GetGlobalInfo(short equipoId, int vendedorId)
        {
            var paramsEquipo = (from pc in _db.ParametrizarCajas
                                where pc.EquipoId == equipoId
                                select new
                                {
                                    EquipoId = pc.EquipoId,
                                    BodegaId = pc.BodegaId,
                                    SucursalId = pc.SucursalId,
                                    CentroDeCostoId = pc.CentroCostoId
                                }).First();

            var empresaId = (from ve in _db.VendedoresEmpresas
                             where ve.PersonaId == vendedorId
                             select new
                             {
                                 EmpresaId = ve.EmpresaId
                             }).First();

            return new GlobalInfo
            {
                EquipoId = paramsEquipo.EquipoId,
                SucursalId = paramsEquipo.SucursalId,
                CentroDeCostoId = paramsEquipo.CentroDeCostoId,
                BodegaId = paramsEquipo.BodegaId,
                EmpresaId = empresaId.EmpresaId
            };
        }

        #endregion
    }
}