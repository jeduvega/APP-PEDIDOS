using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.Tools;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class RutaClientesWebService
    {
        #region Constructor

        public RutaClientesWebService(BDPlusEntities db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos

        //public List<ClientesRutasMovil> GetClientesRuta(int rutaId, int clienteId)
        //{
        //    var fecha = DateTime.Now.Date;

        //    return (from rc in _db.RutasClientes
        //            join c in _db.Clientes on rc.ClienteId equals c.PersonaId
        //            join p in _db.SalidasDeMercancias on c.PersonaId equals p.ClienteId
        //            where rc.RutaId == rutaId
        //                    && DbFunctions.TruncateTime(p.FechaDeSalida) == fecha
        //                    && c.SalidasDeMercancias.Count == 0
        //            select new ClientesRutasMovil
        //            {
        //                ClienteId = rc.ClienteId,
        //                RutaId = rc.RutaId,
        //                Orden = rc.OrdenId,
        //                Cliente = new ClienteMovil
        //                {
        //                    Alias = c.Persona.Alias,
        //                    ClienteId = c.Persona.PersonaId,
        //                    NombreCompleto = c.Persona.NombreCompleto,
        //                    Estado = c.Estado,
        //                    RegimenId = c.Persona.RegimenId,
        //                    TipoContribuyenteId = c.Persona.TipoDeContribuyenteId,
        //                    Email = c.Persona.Email
        //                }
        //            }).OrderBy(y => y.Orden).ToList();
        //}

        public void NuevoClienteRuta(ClientesRutasMovil clienteRuta)
        {
            var rCliente = EntityConverter.EntidadClienteRuta(clienteRuta);

            _db.RutasClientes.Add(rCliente);
            _db.SaveChanges();
        }

        public List<ClientesRutasMovil> GetClienteSiguiente(int rutaId, int clienteId)
        {
            var fecha = DateTime.Now.Date;

            var clienteAnterior = (from rc in _db.RutasClientes
                    join c in _db.Clientes on rc.ClienteId equals c.PersonaId
                    join p in _db.SalidasDeMercancias on c.PersonaId equals p.ClienteId
                    where rc.RutaId == rutaId
                            && DbFunctions.TruncateTime(p.FechaDeSalida) == fecha
                            && c.SalidasDeMercancias.Count != 0
                    select new ClientesRutasMovil
                    {
                        Orden = rc.OrdenId
                    }).ToList();

            var ordenMax = clienteAnterior.Any() ? clienteAnterior.Max(x => x.Orden) : 0;

            var nextCliente = (from rc in _db.RutasClientes
                               join c in _db.Clientes on rc.ClienteId equals c.PersonaId
                               where rc.RutaId == rutaId
                                       && rc.OrdenId > ordenMax
                               select new ClientesRutasMovil
                               {
                                   ClienteId = rc.ClienteId,
                                   RutaId = rc.RutaId,
                                   Orden = rc.OrdenId,
                                   Cliente = new ClienteMovil
                                   {
                                       Alias = c.Persona.Alias,
                                       ClienteId = c.Persona.PersonaId,
                                       NombreCompleto = c.Persona.NombreCompleto,
                                       RegimenId = c.Persona.RegimenId,
                                       TipoContribuyenteId = c.Persona.TipoDeContribuyenteId,
                                       Email = c.Persona.Email
                                   }
                               }).OrderBy(y => y.Orden).ToList();

            return nextCliente;
        }

        #endregion
    }
}