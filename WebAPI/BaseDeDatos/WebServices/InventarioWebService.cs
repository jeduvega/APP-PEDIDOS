using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.Context.ServidorModels.Enums;
using WebAPI.BaseDeDatos.Tools;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class InventarioWebService : Herramientas<Inventario>
    {
        #region Constructor

        public InventarioWebService(BDPlusEntities db) : base(db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos

        //Para guardar, crear una clase que contenga la entrada y la salida
        public void NuevoInventario(InventarioDb inventario)
        {
            if (inventario.TipoInventario == TipoInventario.Ninguno)
            {
                throw new Exception("El tipo de inventario en el registro es erróneo, revisar los datos en la aplicación");
            }

            AgregarNuevoInventario(inventario);
            AgregarMovimientoXProcesar(inventario);

            _db.SaveChanges();
        }

        private void AgregarNuevoInventario(InventarioDb inventarioApp)
        {
            var inventarioServidor = EntityConverter.EntidadInventarioServidor(inventarioApp, GetConsecutivoInventario());
            _db.Inventarios.Add(inventarioServidor);
        }

        private void AgregarMovimientoXProcesar(InventarioDb inventarioApp)
        {
            var movimientoXProcesar = EntityConverter.EntidadMovimientoInventario(inventarioApp, GetConsecutivoMovimiento());
            _db.MovimientosxProcesars.Add(movimientoXProcesar);
        }

        public int GetConsecutivoInventario()
        {
            var consecutivo = Consecutivo(x => x.InventarioId);
            return consecutivo;
        }
        
        public long GetConsecutivoMovimiento()
        {
            var dbContext = new Herramientas<MovimientosxProcesar>(_db);
            var consecutivo = dbContext.Consecutivo(x => x.Id);
            return consecutivo;
        }
        
        #endregion
    }
}