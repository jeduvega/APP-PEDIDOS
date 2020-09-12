using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class EmpresaWebService
    {
        #region Constructor

        public EmpresaWebService(BDPlusEntities db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos

        public EmpresaDb GetInformacionEmpresa(short empresaId, short sucursalId)
        {
            return (from x in _db.Empresas
                    join xa in _db.Sucursals on new { x.EmpresaId, s = sucursalId } equals new { xa.EmpresaId, s = xa.SucursalId }
                    join xb in _db.Regimen on x.RegimenId equals xb.RegimenId
                    where
                        x.EmpresaId == empresaId
                    select new EmpresaDb
                    {
                        EmpresaId = x.EmpresaId,
                        Descripcion = x.Descripcion,
                        DigitoChequeo = x.DigitoChequeo,
                        Nit = x.Nit,
                        NombreComercial = x.NombreComercial,
                        Propietario = x.Propietario,
                        RegimenId = x.RegimenId,
                        RegimenDescripcion = xb.Descripcion,
                        RepresentanteLegal = x.RepresentanteLegal,
                        RevisorFiscal = x.RevisorFiscal,
                        Direccion = xa.Direccion
                    }).FirstOrDefault();
        }

        #endregion
    }
}