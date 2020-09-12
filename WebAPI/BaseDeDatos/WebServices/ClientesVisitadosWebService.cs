using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.Tools;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class ClientesVisitadosWebService : Herramientas<ClientesVisitado>
    {
        #region Constructor

        public ClientesVisitadosWebService(BDPlusEntities db) : base(db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos

        public void NuevoRegistro(ClientesVisitadosMovil nuevoRegistro)
        {
            var nextId = Consecutivo(x => x.ClienteVisitadoId);
            var visitadoServidor = EntityConverter.EntidadClientesVisitados(nuevoRegistro, nextId);
            _db.ClientesVisitados.Add(visitadoServidor);

            _db.SaveChanges();
        }

        public void NuevoRegistro(List<ClientesVisitadosMovil> nuevosRegistros)
        {
            foreach (var cVisitado in nuevosRegistros)
            {
                var cv = EntityConverter.EntidadClientesVisitados(cVisitado, 0);
                _db.ClientesVisitados.Add(cv);

                _db.SaveChanges();
            }
        }

        #endregion
    }
}