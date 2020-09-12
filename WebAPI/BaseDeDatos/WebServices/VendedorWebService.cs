using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class VendedorWebService
    {
        #region Constructor

        public VendedorWebService(BDPlusEntities db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos

        public VendedorDb GetInfoVendedor(int vendedorId)
        {
            return (from v in _db.Vendedores
                    join u in _db.Usuarios on v.PersonaId equals u.PersonaId
                    where v.PersonaId == vendedorId
                    select new VendedorDb
                    {
                        PersonaId = v.PersonaId,
                        NoIdentificacion = v.Persona.NoIdentificacion,
                        NombreCompleto = v.Persona.NombreCompleto
                    }).FirstOrDefault();
        }

        #endregion
    }
}