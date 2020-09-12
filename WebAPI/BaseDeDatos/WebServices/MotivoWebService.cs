using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class MotivoWebService
    {
        #region Constructor

        public MotivoWebService(BDPlusEntities db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos

        public List<MotivoMovil> GetMotivos()
        {

            return (from m in _db.Motivos
                    where m.Estado == 1
                    && m.TipoMotivo == 11
                    select new MotivoMovil
                    {
                        MotivoId = m.MotivoId,
                        Descripcion = m.Descripcion,
                        TipoMotivo = m.TipoMotivo,
                        Estado = m.Estado
                    }).ToList();
        }

        #endregion
    }
}