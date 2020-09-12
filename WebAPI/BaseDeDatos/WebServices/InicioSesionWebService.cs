using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class InicioSesionWebService
    {
        #region Constructor

        public InicioSesionWebService(BDPlusEntities db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos

        //public ParametrizarMovil IniciarSesion(string password)
        //{
        //    var user = (from u in _db.Usuarios
        //                join v in _db.Vendedores on u.PersonaId equals v.PersonaId
        //        where u.Contraseña == password
        //                && v.Estado == 1
        //        select new VendedorMovil
        //        {
        //            VendedorId = u.PersonaId,
        //            NombreCompleto = u.Persona.NombreCompleto,
        //            Password = u.Contraseña,
        //            Estado = v.Estado,
        //            NoIdentificacion = v.Persona.NoIdentificacion
        //        }).FirstOrDefault();

        //    if (user == null)
        //    {
        //        return null;
        //    }


        //}

        #endregion
    }
}