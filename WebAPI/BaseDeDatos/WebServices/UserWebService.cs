using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class UserWebService
    {
        #region Constructor

        public UserWebService(BDPlusEntities db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos

        public List<UsuarioMovil> GetUsuarios()
        {
            return (from u in _db.Usuarios
                    where u.Persona.EsVendedor
                          && u.Persona.Vendedore.Estado == 1
                    select new UsuarioMovil
                    {
                        UsuarioId = u.PersonaId,
                        Contrasena = u.Contraseña,
                        NombreUsuario = u.Persona.NombreCompleto
                    }).ToList();
        }

        #endregion
    }
}