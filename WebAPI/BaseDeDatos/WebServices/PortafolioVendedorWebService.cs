using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class PortafolioVendedorWebService
    {
        #region Constructor

        public PortafolioVendedorWebService(BDPlusEntities db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos

        public List<PortafolioVendedor> GetPortafolioVendedor(int vendedorId)
        {
            return new List<PortafolioVendedor>();
        } 

        #endregion
    }
}