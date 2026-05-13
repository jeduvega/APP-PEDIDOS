using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.Models.Tools;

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
            var user = (from u in _db.Usuarios
                    where (u.Persona.Vendedore.Estado == 1 || u.Persona.Conductor.Estado == 1 )
                    select new UsuarioMovil
                    {
                        UsuarioId = u.PersonaId,
                        Contrasena = u.Contraseña,
                        NombreUsuario = u.Persona.NombreCompleto
                    }).ToList();

            foreach (var usuario in user)
            {
                usuario.ContrasenaNew = usuario.Contrasena;
                usuario.Contrasena = usuario.Contrasena.ToNewDecrypt(usuario.UsuarioId);          
            }
            return user;
        }
        #endregion
    }
}