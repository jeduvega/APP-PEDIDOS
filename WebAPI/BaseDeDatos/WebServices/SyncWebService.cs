using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using Charlotte;
using Microsoft.Ajax.Utilities;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.Context.ServidorModels.Combos;
using WebAPI.BaseDeDatos.Context.ServidorModels.DescargaCambios;
using WebAPI.BaseDeDatos.Context.ServidorModels.Enums;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class SyncWebService
    {
        #region Constructor

        public SyncWebService(BDPlusEntities db)
        {
            _db = db;
            _fechaActual = DateTime.Now.Date;
            _horaActual = DateTime.Now.TimeOfDay;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;
        private readonly DateTime _fechaActual;
        private readonly TimeSpan _horaActual;

        #endregion

        #region Metodos

        public void Publicar(string mensaje, short equipo)
        {
            var conn = new MQTTConnection(
                MqttServer.MqttHost, MqttServer.MqttPort, 
                MqttServer.MqttUser, MqttServer.MqttPass);
            conn.Connect();
            conn.Publish($"{ MqttServer.MqttTopic }{ equipo }", mensaje);

            //Log.Add("publicado");
        }

        public void GenerarDb(VariablesDelEquipo v)
        {
            try
            {
                ServerLog.Add($"Iniciando generacion de BD para el equipo nro: {v.EquipoId}");
                Queries(v);

                ServerLog.Add($"Enviando mensaje al dispositivo nro: {v.EquipoId}");
                Publicar("OK", v.EquipoId);
            }
            catch (Exception ex)
            {
                //ServerLog.Add(ex);
                //ServerLog.Add($"Error en el dispositivo nro: {v.EquipoId}");
                Publicar("Error", v.EquipoId);
                throw ex;
            }            
        }

        private void Queries(VariablesDelEquipo v)
        {
            var linkedServer = (from x in _db.ParametrizarCajas
                                where x.EquipoId == v.EquipoId
                                select x.ServidorVinculado).FirstOrDefault();

            if (linkedServer == null) throw new Exception("Comuniquese con el administrador del sistema para crear el servidor vinculado del equipo movil.");

            RestoreDb(v.EquipoId);
            //Esquema de consulta en servidor vinculado "SqlCommand from OPENQUERY(SERVIDOR VINCULADO, 'select * from tblName')" (campos/columnas de la tabla sqlite) SqlCommand a ejecutar
            //SqlCommands = insert, delete, update, select

            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({ linkedServer } , 'SELECT * FROM ClienteDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({ linkedServer }, 'SELECT * FROM ClienteDb')
                                                        (ClienteId, TipoDocumento, NoIdentificacion, NombreCompleto,
                                                           PrimerNombre, PrimerApellido, SegundoNombre, SegundoApellido, Direccion,
                                                           Telefono, Email, PaisId,
                                                           DepartamentoId, CiudadId, BarrioId,
                                                           CiudadExpedicionId, TipoPersonaId,
                                                           RegimenId, TipoContribuyenteId, FechaNacimiento, FechaSistema,
                                                           AplicaDpc, UsaDatos, CanalId,
                                                           FechaInicioCanal, FechaFinCanal, ListaId,
                                                           FechaInicioLista, FechaFinLista, TipoClienteId, Jornada, Alias, NoParticipaEvento)
                                           SELECT p.PersonaId, p.TipoDeDocumentoId, p.NoIdentificacion, p.NombreCompleto, 
                                                   p.PrimerNombre, p.PrimerApellido, p.SegundoNombre, p.SegundoApellido, p.Direccion, 
                                                   p.Telefono1, p.Email, p.PaisId,
                                                   p.DepartamentoId, p.CiudadId, p.BarrioId,
                                                   p.CiudadDeExpedicionId, p.TipoPersona,
                                                   p.RegimenId, p.TipoDeContribuyenteId, p.FechaNacimiento, p.FechaDeSistema,
                                                   c.AplicaDpc, c.PermiteUsoDeDatos, c.CanalId,
                                                   c.FechaInicioCanal, c.FechaFinCanal, ccs.ListaId,
                                                   ccs.FechaInicioLista, ccs.FechaFinLista, c.ClienteTipoId, c.Jornada, p.Alias, c.NoParticipaEventos
                                           FROM dbo.Clientes c
                                           INNER JOIN dbo.Personas p ON c.PersonaId = p.PersonaId 
                                           INNER JOIN dbo.RutasClientes rc ON c.PersonaId = rc.ClienteId
                                           INNER JOIN dbo.Rutas r ON rc.RutaId= r.RutaId
                                           LEFT JOIN dbo.ClienteCaracteristicaSucursal ccs ON c.PersonaId = ccs.PersonaId AND ccs.SucursalId = {v.SucursalId}
                                           WHERE r.VendedorId = {v.IdVendedor} AND r.SucursalId = {v.SucursalId} AND c.Estado = 1
                                           GROUP BY p.PersonaId, p.TipoDeDocumentoId, p.NoIdentificacion,
                                                   p.NombreCompleto, p.PrimerNombre, p.PrimerApellido, p.SegundoNombre, p.SegundoApellido,
                                                   p.Direccion, p.Telefono1, p.Email, p.PaisId,
                                                   p.DepartamentoId, p.CiudadId, p.BarrioId,
                                                   p.CiudadDeExpedicionId, p.TipoPersona,
                                                   p.RegimenId, p.TipoDeContribuyenteId, p.FechaNacimiento, p.FechaDeSistema,
                                                   c.AplicaDpc, c.PermiteUsoDeDatos, c.CanalId,
                                                   c.FechaInicioCanal, c.FechaFinCanal, ccs.ListaId,
                                                   ccs.FechaInicioLista, ccs.FechaFinLista, c.ClienteTipoId, c.Jornada, p.Alias, c.NoParticipaEventos");
            
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, 
                $"Exec dbo.APL_InsertarProductos {v.IdVendedor}, {v.SucursalId}, {v.BodegaId}, {v.EmpresaId}, {linkedServer}");
                        
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM RutaDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM RutaDb')
                                                   (RutaId, Descripcion, SucursalId,
                                                   VendedorId, ZonaId, ZonaDescripcion, Lunes, Martes,
                                                    Miercoles, Jueves, Viernes, Sabado, Domingo) 
                                           SELECT r.RutaId, r.Descripcion, r.SucursalId,
                                                    v.PersonaId, r.ZonaId, z.Descripcion, r.Lun, r.Mar,
                                                    r.Mie, r.Jue, r.Vie, r.Sab, r.Dom
                                           FROM dbo.Rutas r
                                           INNER JOIN dbo.Zonas z ON r.ZonaId = z.ZonaId
                                           INNER JOIN dbo.Vendedores v ON r.VendedorId = v.PersonaId
                                           WHERE v.PersonaId = {v.IdVendedor} AND r.Estado = 1");
            
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM ClientesRutasDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM ClientesRutasDb')
                                                   (ClienteId, RutaId, Orden)
                                           SELECT rc.ClienteId, rc.RutaId, rc.OrdenId
                                           FROM dbo.Rutas r
                                           INNER JOIN dbo.Vendedores v ON r.VendedorId = v.PersonaId
                                           INNER JOIN dbo.RutasClientes rc ON r.RutaId = rc.RutaId
                                           WHERE r.Estado = 1 AND v.PersonaId = {v.IdVendedor}");

            //Llenar tabla de bodega
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM BodegaDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM BodegaDb')
                                                   (BodegaId, Descripcion, SucursalId)
                                           SELECT x.BodegaId, x.Descripcion, x.SucursalId
                                           FROM dbo.Bodegas x
                                           WHERE x.Estado = 1 AND x.SucursalId = {v.SucursalId}");

            //Llenar tabla de motivo inventario
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM MotivoInventarioDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM MotivoInventarioDb')
                                                   (MotivoId, Descripcion)
                                           SELECT x.MotivoId, x.Descripcion
                                           FROM dbo.Motivos x
                                           WHERE x.Estado = 1 AND x.TipoMotivo = 1");

            //ServerLog.Add("Llenando tabla Pais");
            //Llenar combos de la aplicacion
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer}  , 'SELECT * FROM PaisDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM PaisDb') 
                                                   (PaisId, Descripcion) 
                                           SELECT PaisId, Descripcion
                                           FROM dbo.Pais p
                                           WHERE p.Estado = 1");

            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer}  , 'SELECT * FROM DepartamentoDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM DepartamentoDb') 
                                                   (DepartamentoId, Descripcion, PaisId) 
                                           SELECT DepartamentoId, Descripcion, PaisId
                                           FROM dbo.Departamentos d
                                           WHERE d.Estado = 1");
            
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({ linkedServer}  , 'SELECT * FROM CiudadDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM CiudadDb') 
                                                   (CiudadId, Descripcion, DepartamentoId) 
                                           SELECT CiudadId, Descripcion, DepartamentoId
                                           FROM dbo.Ciudad c
                                           WHERE c.Estado = 1");
            
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM BarrioDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM BarrioDb') 
                                                   (BarrioId, Descripcion, CiudadId) 
                                           SELECT BarrioId, Descripcion, CiudadId
                                           FROM dbo.Barrios b
                                           WHERE b.Estado = 1");
            
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM MotivoDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM MotivoDb')
                                                   (MotivoId, Descripcion, Estado) 
                                           SELECT MotivoId, Descripcion, Estado
                                           FROM dbo.Motivos m
                                           WHERE m.Estado = 1 AND m.TipoMotivo = 11");
            
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer}, 'SELECT * FROM TipoDocumentoDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"INSERT INTO OPENQUERY({linkedServer}, 'SELECT * FROM TipoDocumentoDb')" +
                                                                                         $"(TipoDocumentoId, Descripcion) " +
                                                                                         $"SELECT TipoDeDocumentoId, Descripcion " +
                                                                                         $"FROM dbo.TipoDeDocumento " +
                                                                                         $"WHERE Estado = 1 " +
                                                                                         $"AND TipoDeDocumentoId != 2");
            
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({ linkedServer }, 'SELECT * FROM RegimenDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({ linkedServer } , 'SELECT * FROM RegimenDb') 
                                                                                            (RegimenId, Descripcion, Estado) 
                                                                                        SELECT RegimenId, Descripcion, Estado 
                                                                                        FROM dbo.Regimen r 
                                                                                        WHERE r.Estado = 1");
            
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM TipoContribuyenteDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({ linkedServer} , 'SELECT * FROM TipoContribuyenteDb') 
                                                   (TipoContribuyenteId, Descripcion, RegimenId, Estado) 
                                           SELECT TipoDeContribuyenteId, Descripcion, RegimenId, Estado
                                           FROM dbo.TipoDeContribuyente tc
                                           WHERE tc.Estado = 1");
            
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM ListaPreciosDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM ListaPreciosDb') 
                                                   (ListaId, Descripcion, SucursalId, Estado, LimitarLista, ImprimirSinIva) 
                                           SELECT ListaId, Descripcion, SucursalId, Estado, LimitarLista, ImprimirSinIva
                                           FROM dbo.ListaDePrecios lp
                                           WHERE lp.Estado = 1 AND lp.SucursalId = {v.SucursalId}");
            
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM ListaPreciosDetalleDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM ListaPreciosDetalleDb') 
                                                   (ListaId, ProductoId, Descripcion, PrecioLista) 
                                           SELECT lpd.ListaId, lpd.ProductoId, lpd.Descripcion, lpd.PrecioLista
                                           FROM dbo.ListaDePrecios lp
                                           INNER JOIN dbo.ListaDePreciosDetalle lpd ON lp.ListaId = lpd.ListaId
                                           WHERE lp.SucursalId = {v.SucursalId}");
            
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM CanalDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM CanalDb') 
                                                   (CanalId, EntregaPuntos, Descripcion, Tipo, Valor, Redondeo, Habilitado) 
                                           SELECT cp.CanalId, cp.EntregaPuntos, cp.Descripcion, cp.Tipo, cp.Valor, cp.Redondeo, cps.Habilitado
                                           FROM dbo.CanalDePrecios cp
                                           INNER JOIN dbo.CanalDePreciosSucursal cps ON cp.CanalId = cps.CanalId AND cps.SucursalId = {v.SucursalId}
                                           WHERE cp.Estado = 1");
            
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM ExcluirCanalDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM ExcluirCanalDb') 
                                                   (CanalId, CategoriaCanal, CategoriaId) 
                                           SELECT cpe.CanalId, cpe.CategoriaCanal, cpe.CategoriaId
                                           FROM dbo.CanalDePrecios cp
                                           INNER JOIN dbo.CanalDePreciosExcluir cpe ON cp.CanalId = cpe.CanalId
                                           WHERE cp.Estado = 1");
            
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM EventoDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer}  , 'SELECT * FROM EventoDb')
                                                   (EventoId, Descripcion, FechaIni, FechaFin, HoraIni, HoraFin, Lun, Mar, Mie,                                                    
                                                   Jue, Vie, Sab, Dom, SucursalId)
										   SELECT EventoId, Descripcion, FechaIni, FechaFin, HoraIni, HoraFin, 
                                                  Lun, Mar, Mie, Jue, Vie, Sab, Dom, SucursalId
                                           FROM dbo.Eventos
                                           WHERE Estado = 1 AND SucursalId = {v.SucursalId}");
            
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM EventoDetalleDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM EventoDetalleDb') 
                                                   (EventoId, ProductoId, CodigoAlterno, Margen, 
                                                   PrecioEvento, DescuentoAdicional, DescuentoTotal, TipoLiquidacionId, 
                                                   Fecha, Descuento) 
                                           SELECT ed.EventoId, ed.ProductoId, ed.CodigoAlterno, ed.Margen, 
                                                   ed.PrecioEvento, ed.DescuentoAdicional, ed.DescuentoTotal, ed.TipoLiquidacionId, 
                                                   ed.Fecha, ed.Descuento
                                           FROM dbo.Eventos e
                                           INNER JOIN dbo.EventosDescuentoDetalle ed ON e.EventoId = ed.EventoId
                                           WHERE e.Estado = 1 AND e.SucursalId = {v.SucursalId}");
            
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM IvaDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM IvaDb') 
                                                   (IvaId, Descripcion, Prefijo, Valor, TipoIva, Estado) 
                                           SELECT IvaId, Descripcion, Prefijo, Valor, TipoIva, Estado 
                                           FROM dbo.Ivas i
                                           WHERE i.Estado = 1");

            //ServerLog.Add("Llenando tabla portafolioVendedor");
            //////Llenar tabla Portafolio Vendedor
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM PortafolioVendedorDb')");
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM PortafolioVendedorDb')
            //                                       (VendedorId, EmpresaId, Tipo, Valor) 
            //                               SELECT PersonaId, EmpresaId, TipoCategoriaId, Valor
            //                               FROM dbo.VendedoresPortafolio vp
            //                               WHERE vp.PersonaId = {v.IdVendedor}");

            
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM ZonaDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM ZonaDb')
                                                   (ZonaId, Descripcion) 
                                           SELECT z.ZonaId, z.Descripcion
                                           FROM dbo.Rutas r
                                           INNER JOIN dbo.Zonas z ON r.ZonaId = z.ZonaId
                                           WHERE r.VendedorId = {v.IdVendedor} AND z.Estado = 1
                                           GROUP BY z.ZonaId, z.Descripcion, z.Estado");
            
            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM UsuarioDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM UsuarioDb')
                                                   (UsuarioId, Contrasena, NombreUsuario) 
                                           SELECT u.PersonaId, u.Contraseña, p.NombreCompleto
                                           FROM dbo.Usuarios u
                                           INNER JOIN dbo.Personas p ON u.PersonaId = p.PersonaId
                                           WHERE u.Estado = 1 AND p.PersonaId = {v.IdVendedor}");

            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM ParametrosSucursal')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM ParametrosSucursal')
                                                   (SucursalId, MultiploPrecio1, MultiploPrecio2, MultiploPrecio3, MultiploPrecio4) 
                                           SELECT SucursalId, MultiploPrecio1, MultiploPrecio2, MultiploPrecio3, MultiploPrecio4
                                           FROM dbo.SucursalParametros
                                           WHERE SucursalId = {v.SucursalId}");

            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM ResolucionDianDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM ResolucionDianDb')
                                                   (ResolucionId, NoResolucion, FechaResolucion, FechaVencimiento, NumeroIni, NumeroFin, Prefijo, Resolucion, EquipoId) 
                                           SELECT ResolucionId, NumeroResolucion, FechaResolucion, FechaVencimiento, NumeroIni, NumeroFin, Prefijo, Resolucion, EquipoId
                                           FROM dbo.ResolucionDian
                                           WHERE EquipoId = {v.EquipoId}");

            //_db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM EmpresaDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM EmpresaDb')
                                                   (EmpresaId, RegimenId, Descripcion, Nit, RevisorFiscal, RepresentanteLegal, Propietario, DigitoChequeo, NombreComercial, Direccion, RegimenDescripcion) 
                                           SELECT x.EmpresaId, x.RegimenId, x.Descripcion, x.Nit, x.RevisorFiscal, 
                                                  x.RepresentanteLegal, x.Propietario, x.DigitoChequeo, x.NombreComercial, xa.Direccion, xb.Descripcion
                                           FROM dbo.Empresas x
                                           INNER JOIN dbo.Sucursal xa on x.EmpresaId = xa.EmpresaId
                                           INNER JOIN dbo.Regimen xb on x.RegimenId = xb.RegimenId
                                           WHERE x.EmpresaId = {v.EmpresaId} AND SucursalId = {v.SucursalId}");
        }

        private void LlenarBaseDeDatosSqliteServidor()
        {
            var linkedServer = "BDM";

            //Llenar tabla de bodega
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM BodegaDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM BodegaDb')
                                                   (BodegaId, Descripcion)
                                           SELECT x.IdBodega, x.Bodega
                                           FROM dbo.Bodegas x
                                           WHERE x.Estado = 1");

            //Llenar tabla de motivo inventario
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM MotivoInventarioDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM MotivoInventarioDb')
                                                   (MotivoId, Descripcion)
                                           SELECT x.IdMotivo, x.Motivo
                                           FROM dbo.Motivos x
                                           WHERE x.Estado = 1 AND x.TipoMotivo = 1");

            //Llenar tabla de motivo productos
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM ProductoDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM ProductoDb')
                                                   (IdProducto, DescripcionLarga, IdFamilia1, IdFamilia2, IdFamilia3, ProveedorId,
                                                    PrecioPublico1, PrecioPublico2, PrecioPublico3, PrecioPublico4, Existencias, PrecioCosto,
                                                    PrecioCostoPromedio, Cantidad1, Cantidad2, Cantidad3, Cantidad4, NoManejaInventario)
                                           SELECT T1.IdProducto, T1.DescripcionLarga, T1.IdFamilia1, T1.IdFamilia2, T1.IdFamilia3, T1.IdProveedor,
                                                  T1.PrecioPublico1, T1.PrecioPublico2, T1.PrecioPublico3, T1.PrecioPublico4, T2.Existencias, T1.PrecioCosto, 
                                                    T1.PrecioCostoPromedio, T1.Cantidad1, T1.Cantidad2, T1.Cantidad3, T1.Cantidad4, T1.NoManejaInventario
                                            FROM dbo.Productos T1
                                            INNER JOIN dbo.ProductosBodegas T2 on T1.ProductoId = T2.ProductoId AND T2.BodegaId = 1
                                            WHERE T1.IdEstado = 1");

            //Llenar tabla de motivo productos alternos
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $"DELETE FROM OPENQUERY({linkedServer} , 'SELECT * FROM ProductoAlternoDb')");
            _db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, $@"INSERT INTO OPENQUERY({linkedServer} , 'SELECT * FROM ProductoAlternoDb')
                                                   (CodigoAlterno, ProductoId)
                                           SELECT CodigoAlterno, IdProducto
                                         FROM dbo.ProductosAlternos");
        }

        private void CrearCopiaTxt()
        {
            var fileName = "App_Plus.sqlite";
            var sourceTarget = @"\\aplservidor\Api Plus";
            var destTarget = @"C:\APL\APL PLUS API\DownloadTest";

            string sourceFile = System.IO.Path.Combine(sourceTarget, fileName);
            string destFile = System.IO.Path.Combine(destTarget, "AppPlusMovil.sqlite");
            string destFile2 = System.IO.Path.Combine(destTarget, fileName);

            System.IO.File.Copy(sourceFile, destFile, true);
            System.IO.File.Copy(sourceFile, destFile2, true);
        }

        public void RestoreDb(short equipoId)
        {
            try
            {
                const string fileName = "App_Plus.sqlite";
                const string sourceFolder = "CleanFiles";
                var destFolder = $"MobileDb";
                var dbFolder = $"BDM{equipoId:000}";

                var sourceTarget = $"{AppDomain.CurrentDomain.BaseDirectory}{sourceFolder}";
                var destTarget = $"{AppDomain.CurrentDomain.BaseDirectory}{destFolder}/{dbFolder}";

                var sourcePath = Path.Combine(sourceTarget, fileName);
                var targetPath = Path.Combine(destTarget, fileName);

                if (!File.Exists(sourcePath))
                    throw new FileNotFoundException($"El archivo {fileName} no existe en la carpeta indicada {sourceFolder}!");

                if (!File.Exists(targetPath))
                    throw new FileNotFoundException($"El archivo {fileName} no existe en la carpeta indicada {destFolder}/{dbFolder}!");

                File.Copy(sourcePath, targetPath, true);
            }
            catch (Exception)
            {
                throw;
            }

        }

        #region Sinronizacion Inicial

        //Descarga de datos

        public List<ClienteMovil> GetClientesXVendedor(int idVendedor, short idSucursal)
        {
            var clientes = (from c in _db.Clientes
                            join rc in _db.RutasClientes on c.PersonaId equals rc.ClienteId
                            join r in _db.Rutas on rc.RutaId equals r.RutaId
                            join ccs in _db.ClienteCaracteristicaSucursals on c.PersonaId equals ccs.PersonaId
                            where
                                r.VendedorId == idVendedor
                                && ccs.SucursalId == idSucursal
                                && r.Estado == 1
                                && r.Zona.Estado == 1
                                && c.Estado == 1
                            group c by new
                            {
                                c.PersonaId,
                                c.Persona.TipoDeDocumentoId,
                                c.Persona.NoIdentificacion,
                                c.Persona.DigitoDeChequeo,
                                c.Persona.Representante,
                                c.Persona.RazonSocial,
                                c.Persona.NombreCompleto,
                                c.Persona.PrimerNombre,
                                c.Persona.PrimerApellido,
                                c.Persona.Direccion,
                                c.Persona.Telefono1,
                                c.Persona.Email,
                                c.Persona.PaisId,
                                c.Persona.DepartamentoId,
                                c.Persona.CiudadId,
                                c.Persona.BarrioId,
                                c.Persona.CiudadDeExpedicionId,
                                c.Persona.FechaNacimiento,
                                c.Persona.TipoPersona,
                                c.Persona.RegimenId,
                                c.Persona.TipoDeContribuyenteId,
                                c.AplicaDpc,
                                c.PermiteUsoDeDatos,
                                c.CanalId,
                                c.FechaInicioCanal,
                                c.FechaFinCanal,
                                ccs.ListaId,
                                ccs.FechaInicioLista,
                                ccs.FechaFinLista,
                                c.Persona.Alias,
                                c.Persona.FechaDeSistema,
                                pedidos = c.SalidasDeMercancias.Count
                            } into g
                            select new ClienteMovil
                            {
                                ClienteId = g.Key.PersonaId,
                                TipoDocumento = g.Key.TipoDeDocumentoId,
                                NoIdentificacion = g.Key.NoIdentificacion,
                                NombreCompleto = g.Key.NombreCompleto,
                                PrimerNombre = g.Key.PrimerNombre,
                                PrimerApellido = g.Key.PrimerApellido,
                                Direccion = g.Key.Direccion,
                                Telefono = g.Key.Telefono1,
                                Email = g.Key.Email,
                                PaisId = g.Key.PaisId,
                                DepartamentoId = g.Key.DepartamentoId,
                                CiudadId = g.Key.CiudadId,
                                BarrioId = g.Key.BarrioId ?? 0,
                                CiudadExpedicionId = g.Key.CiudadDeExpedicionId,
                                FechaNacimiento = g.Key.FechaNacimiento,
                                TipoPersonaId = g.Key.TipoPersona,
                                RegimenId = g.Key.RegimenId,
                                TipoContribuyenteId = g.Key.TipoDeContribuyenteId,
                                AplicaDpc = g.Key.AplicaDpc,
                                UsaDatos = g.Key.PermiteUsoDeDatos,
                                CanalId = g.Key.CanalId,
                                FechaInicioCanal = g.Key.FechaInicioCanal,
                                FechaFinCanal = g.Key.FechaFinCanal,
                                ListaId = g.Key.ListaId,
                                FechaInicioLista = g.Key.FechaInicioLista,
                                FechaFinLista = g.Key.FechaFinLista,
                                Alias = g.Key.Alias,
                                Pedidos = g.Key.pedidos,
                                FechaSistema = g.Key.FechaDeSistema
                            }).ToList();

            return clientes;
        }

        public List<RutaMovil> GetRutasXVendedor(int idVendedor)
        {
            var rutas = (from r in _db.Rutas
                         where r.VendedorId == idVendedor
                         && r.Estado == 1
                         select new RutaMovil
                         {
                             RutaId = r.RutaId,
                             Descripcion = r.Descripcion,
                             SucursalId = r.SucursalId,
                             ZonaId = r.ZonaId,
                             ZonaDescripcion = r.Zona.Descripcion,
                             DiasRuta = new DiasDeSemana
                             {
                                 Lunes = r.Lun,
                                 Martes = r.Mar,
                                 Miercoles = r.Mie,
                                 Jueves = r.Jue,
                                 Viernes = r.Vie,
                                 Sabado = r.Sab,
                                 Domingo = r.Dom
                             }
                         }).ToList();

            return rutas;
        }

        public List<ClientesRutasMovil> GetClientesRutasXVendedor(int idVendedor, short sucursalId)
        {
            var rutas = (from r in _db.Rutas
                         join rc in _db.RutasClientes on r.RutaId equals rc.RutaId
                         join c in _db.Clientes on rc.ClienteId equals c.PersonaId
                         join ccs in _db.ClienteCaracteristicaSucursals on new { c.PersonaId, sucursalId } equals new { ccs.PersonaId, sucursalId = ccs.SucursalId}
                         where r.VendedorId == idVendedor
                         && r.Estado == 1
                         && c.Estado == 1
                         group rc by new
                         {
                             rc.ClienteId,
                             rc.OrdenId,
                             rc.RutaId
                         } into g
                         select new ClientesRutasMovil
                         {
                             ClienteId = g.Key.ClienteId,
                             RutaId = g.Key.RutaId,
                             Orden = g.Key.OrdenId
                         }).ToList();

            return rutas;
        }


        //Productos
        //public List<ProductoMovil> GetProductosVendedor(int vendedorId, short sucursalId)
        //{
        //    var portafolio = (from pv in _db.VendedoresPortafolios
        //                      where pv.PersonaId == vendedorId
        //                      select new PortafolioVendedor
        //                      {
        //                          VendedorId = pv.PersonaId,
        //                          EmpresaId = pv.EmpresaId,
        //                          TipoCategoriaId = (Categorias)pv.TipoCategoriaId,
        //                          Valor = pv.Valor
        //                      }).ToList();

        //    var casaComercial = (from pf in portafolio
        //                         join p in _db.Productos on new { CasaComercialId = pf.Valor } equals new { CasaComercialId = (int)(p.CasaComercialId ?? 0) }
        //                         where pf.TipoCategoriaId == (int)Categorias.CasaComercial
        //                         select p);

        //    var familia1 = (from pf in portafolio
        //                    join p in _db.Productos on pf.Valor equals p.Familia1Id
        //                    where pf.TipoCategoriaId == (int)Categorias.Departamento
        //                    select p);

        //    var familia = (from pf in portafolio
        //                   join p in _db.Productos on pf.Valor equals p.Familia3Id ?? 0
        //                   where pf.TipoCategoriaId == (int)Categorias.Familia
        //                   select p);

        //    var subfamilia = (from pf in portafolio
        //                      join p in _db.Productos on new { Familia4 = pf.Valor } equals new { Familia4 = (int)(p.Familia4Id ?? 0) }
        //                      where pf.TipoCategoriaId == (int)Categorias.SubFamilia
        //                      select p);

        //    var seccion = (from pf in portafolio
        //                   join p in _db.Productos on new { Familia2 = pf.Valor } equals new { Familia2 = (int)(p.Familia2Id ?? 0) }
        //                   where pf.TipoCategoriaId == (int)Categorias.Seccion
        //                   select p);

        //    var proveedor = (from pf in portafolio
        //                     join p in _db.Productos on pf.Valor equals p.ProveedorId
        //                     where pf.TipoCategoriaId == (int)Categorias.Proveedor
        //                     select p);

        //    var marca = (from pf in portafolio
        //                 join p in _db.Productos on new { MarcaId = pf.Valor } equals new { MarcaId = (int)(p.ProductosCaracteristica.MarcaId ?? 0) }
        //                 where pf.TipoCategoriaId == (int)Categorias.Marca
        //                 select p);

        //    var producto = (from pf in portafolio
        //                    join p in _db.Productos on pf.Valor equals p.ProductoId
        //                    where pf.TipoCategoriaId == (int)Categorias.Producto
        //                    select p);

        //    var productos = casaComercial.Union(familia1).Union(familia).Union(subfamilia).Union(seccion).Union(proveedor).Union(marca).Union(producto).Distinct().OrderByDescending(s => s.ProductoId);


        //    return (from p in productos
        //            join pp in _db.ProductosPrecios on p.ProductoId equals pp.ProductoId
        //            join pcs in _db.ProductosCaracteristicasSucursals on new { pp.SucursalId, pp.ProductoId } equals new { pcs.SucursalId, pcs.ProductoId }
        //            where pp.SucursalId == sucursalId
        //                  && pcs.Estado
        //                  && pcs.PermiteVender
        //            select new ProductoMovil
        //            {
        //                IdProducto = p.ProductoId,
        //                IdFamilia1 = p.Familia1Id,
        //                IdFamilia2 = p.Familia2Id,
        //                IdFamilia3 = p.Familia3Id,
        //                IdFamilia4 = p.Familia4Id,
        //                IdFamilia5 = p.Familia5Id,
        //                ProveedorId = p.ProveedorId,
        //                CasaComercialId = p.CasaComercialId,
        //                DescripcionLarga = p.DescripcionLarga,
        //                DescripcionCorta = p.DescripcionCorta,
        //                Existencias = p.ProductosBodegas.Where(y => y.ProductoId == p.ProductoId &&
        //                                                            y.Bodega.SucursalId == sucursalId).Sum(s => s.Existencia),
        //                PrecioCosto = pp.PrecioCosto,
        //                PrecioPublico1 = pp.PrecioPublico1,
        //                PrecioPublico2 = pp.PrecioPublico2,
        //                PrecioPublico3 = pp.PrecioPublico3,
        //                PrecioPublico4 = pp.PrecioPublico4,
        //                Cantidad1 = pp.Cantidad1,
        //                Cantidad2 = pp.Cantidad2,
        //                Cantidad3 = pp.Cantidad3,
        //                Cantidad4 = pp.Cantidad4,
        //                Utilidad1 = pp.Utilidad1,
        //                Utilidad2 = pp.Utilidad2,
        //                Utilidad3 = pp.Utilidad3,
        //                Utilidad4 = pp.Utilidad4,
        //                EsCombo = p.EsConjunto,
        //                Embalaje = p.Embalaje,
        //                Df1 = pp.Df1,
        //                Df2 = pp.Df2,
        //                Df3 = pp.Df3,
        //                Df4 = pp.Df4,
        //                Df5 = pp.Df5,
        //                Dc1 = pp.Dc1,
        //                Dc2 = pp.Dc2,
        //                Dc3 = pp.Dc3,
        //                Dc4 = pp.Dc4,
        //                Dc5 = pp.Dc5,
        //                IvaVentaId = p.IvaVentaId,
        //                IvaCompraId = p.IvaCompraId,
        //                //EsAlterno = p.EsAlterno,
        //                EsAncheta = p.EsAncheta,
        //                EsBolsa = p.EsBolsa,
        //                EsConcesion = p.EsConcesion,
        //                EsObsequio = p.EsObsequio,
        //                EsProduccion = p.EsProduccion,
        //                EsServicio = p.EsServicio,
        //                Interno = p.Interno,
        //                NoManejaInventario = p.NoManejaInventario,
        //                PerteneceAsociacion = p.PerteneceAsociacion,
        //                ProductoWeb = p.ProductoWeb,
        //                TieneLote = p.TieneLote,
        //                ImpoConsumo = p.ImpoConsumo,
        //                TieneSerial = p.TieneSerial,
        //                VenderXFraccion = p.VenderXFraccion,
        //                VenderXPeso = p.VenderXPeso
        //            }).OrderByDescending(x => x.IdProducto).ToList();
        //}

        public List<ProductoAlternoMovil> GetProductosAlternos()
        {
            var productosAlternos = (from pa in _db.ProductosAlternos
                                     select new ProductoAlternoMovil
                                     {
                                         ProductoId = pa.ProductoId,
                                         CodigoAlterno = pa.CodigoAlterno,
                                         //ProductoAlternoId = pa.ProductoAlternoId
                                     }).ToList();

            return productosAlternos;
        }

        public List<ProductosPrecioDb> GetProductosPrecios(short sucursalId)
        {
            var pPrecios = (from x in _db.ProductosPrecios
                            where x.SucursalId == sucursalId
                            select new ProductosPrecioDb
                            {
                                ProductoId = x.ProductoId,
                                SucursalId = x.SucursalId,
                                PrecioPublico1 = x.PrecioPublico1,
                                PrecioPublico2 = x.PrecioPublico2,
                                PrecioPublico3 = x.PrecioPublico3,
                                PrecioPublico4 = x.PrecioPublico4,
                                Cantidad1 = x.Cantidad1,
                                Cantidad2 = x.Cantidad2,
                                Cantidad3 = x.Cantidad3,
                                Cantidad4 = x.Cantidad4,
                                Utilidad1 = x.Utilidad1,
                                Utilidad2 = x.Utilidad2,
                                Utilidad3 = x.Utilidad3,
                                Utilidad4 = x.Utilidad4,
                                PrecioVenta1 = x.PrecioVenta1,
                                PrecioVenta2 = x.PrecioVenta2,
                                PrecioVenta3 = x.PrecioVenta3,
                                PrecioVenta4 = x.PrecioVenta4,
                                Dc1 = x.Dc1,
                                Dc2 = x.Dc2,
                                Dc3 = x.Dc3,
                                Dc4 = x.Dc4,
                                Dc5 = x.Dc5,
                                Df1 = x.Df1,
                                Df2 = x.Df2,
                                Df3 = x.Df3,
                                Df4 = x.Df4,
                                Df5 = x.Df5,
                                PrecioCosto = x.PrecioCosto,
                                PrecioCostoPromedio = x.PrecioCostoPromedio,
                                PrecioCostoConDescuento = x.PrecioCostoConDescuento,
                                PrecioCostoNeto = x.PrecioCostoNeto,
                                AplicaDf = x.AplicaDf,
                                Descargue = x.Descargue,
                                Flete = x.Flete
                            }).ToList();

            return pPrecios;
        }

        public List<ProductoConjuntoDb> GetProductoConjunto()
        {
            var productosConjunto = (from pc in _db.ProductosConjuntos
                                     select new ProductoConjuntoDb
                                     {
                                         ProductoId = pc.ProductoId,
                                         TipoConjunto = pc.TipoConjunto
                                     }).ToList();

            return productosConjunto;
        }

        public List<ProductoConjuntoDetalleDb> GetProductosConjuntoDetalle()
        {
            var conjuntoDetalle = (from pcd in _db.ProductosConjuntosDetalles
                                   select new ProductoConjuntoDetalleDb
                                   {
                                       ProductoId = pcd.ProductoId,
                                       Id = pcd.Id,
                                       Cantidad = pcd.Cantidad,
                                       ProductoConjuntoId = pcd.ProductoConjuntoId
                                   }).ToList();

            return conjuntoDetalle;
        }

        public List<ProductoConjuntoPreciosDb> GetProductoConjuntoPrecio()
        {
            var preciosConjunto = (from pcp in _db.ProductosConjuntosPrecios
                                   select new ProductoConjuntoPreciosDb
                                   {
                                       Id = pcp.Id,
                                       ProductoId = pcp.ProductoId,
                                       ProductoConjuntoId = pcp.ProductoConjuntoId,
                                       SucursalId = pcp.SucursalId,
                                       PrecioCosto = pcp.PrecioCosto,
                                       PrecioVenta = pcp.PrecioVenta,
                                       PrecioConjunto = pcp.PrecioConjunto
                                   }).ToList();

            return preciosConjunto;
        }


        //Eventos, Listas, Canales
        public List<CanalMovil> GetCanales()
        {
            var canales = (from x in _db.CanalDePrecios
                           where x.Estado == 1
                           select new CanalMovil
                           {
                               CanalId = x.CanalId,
                               Descripcion = x.Descripcion,
                               Valor = x.Valor,
                               Tipo = x.Tipo,
                               EntregaPuntos = x.EntregaPuntos,
                               Redondeo = x.Redondeo
                           }).ToList();

            return canales;
        }

        public List<ExcluirCanalMovil> GetCanalesExcluir()
        {
            var canalesExcluir = (from x in _db.CanalDePreciosExcluirs
                                  select new ExcluirCanalMovil
                                  {
                                      CanalId = x.CanalId,
                                      CategoriaId = x.CategoriaId,
                                      CategoriaCanal = x.CategoriaCanal
                                  }).ToList();

            return canalesExcluir;
        }

        public List<ListaPreciosMovil> GetListas(short sucursalId)
        {
            var listas = (from x in _db.ListaDePrecios
                          where x.Estado == 1
                          && x.SucursalId == sucursalId
                          select new ListaPreciosMovil
                          {
                              ListaId = x.ListaId,
                              Descripcion = x.Descripcion,
                              LimitarLista = x.LimitarLista,
                              ImprimirSinIva = x.ImprimirSinIva
                          }).ToList();

            return listas;
        }

        public List<ListaPreciosDetalleMovil> GetListasDetalle(short sucursalId)
        {
            var listas = (from x in _db.ListaDePrecios
                          join ld in _db.ListaDePreciosDetalles on x.ListaId equals ld.ListaId
                          where x.SucursalId == sucursalId
                          select new ListaPreciosDetalleMovil
                          {
                              ListaId = x.ListaId,
                              Descripcion = ld.Descripcion,
                              ProductoId = ld.ProductoId,
                              PrecioLista = ld.PrecioLista
                          }).ToList();

            return listas;
        }

        public List<EventoDb> GetEventos(short sucursalId)
        {
            var eventos = (from x in _db.Eventos
                           where x.Estado == 1
                                 && x.SucursalId == sucursalId
                           select new EventoDb
                           {
                               EventoId = x.EventoId,
                               Descripcion = x.Descripcion,
                               SucursalId = x.SucursalId,
                               FechaIni = x.FechaIni,
                               FechaFin = x.FechaFin,
                               HoraIni = x.HoraIni,
                               HoraFin = x.HoraFin,
                               Lun = x.Lun,
                               Mar = x.Mar,
                               Mie = x.Mie,
                               Jue = x.Jue,
                               Vie = x.Vie,
                               Sab = x.Sab,
                               Dom = x.Dom
                           }).ToList();

            return eventos;
        }

        public List<EventosDetalleDb> GetEventosDetalle(short sucursalId)
        {
            var eventosDetalle = (from x in _db.Eventos
                                  join edd in _db.EventosDescuentoDetalles on x.EventoId equals edd.EventoId
                                  where x.Estado == 1
                                        && x.SucursalId == sucursalId
                                  select new EventosDetalleDb
                                  {
                                      EventoId = x.EventoId,
                                      ProductoId = edd.ProductoId,
                                      CodigoAlterno = edd.CodigoAlterno,
                                      Fecha = edd.Fecha,
                                      Descuento = edd.Descuento,
                                      DescuentoTotal = edd.DescuentoTotal,
                                      DescuentoAdicional = edd.DescuentoAdicional,
                                      Margen = edd.Margen,
                                      TipoLiquidacionId = edd.TipoLiquidacionId,
                                      PrecioEvento = edd.PrecioEvento
                                  }).ToList();

            return eventosDetalle;
        }


        public List<IvaDb> GetIvas()
        {
            var ivas = (from i in _db.Ivas
                        select new IvaDb
                        {
                            IvaId = i.IvaId,
                            Estado = i.Estado,
                            Descripcion = i.Descripcion,
                            Valor = i.Valor,
                            Prefijo = i.Prefijo,
                            TipoIva = i.TipoIva
                        }).ToList();

            return ivas;
        }

        public List<MotivoMovil> GetMotivosMoviles()
        {
            var motivos = (from m in _db.Motivos
                           where m.Estado == 1
                           && m.TipoMotivo == 12
                           select new MotivoMovil
                           {
                               MotivoId = m.MotivoId,
                               Descripcion = m.Descripcion,
                               TipoMotivo = m.TipoMotivo,
                               Estado = m.Estado
                           }).ToList();

            return motivos;
        }

        public List<DepartamentoMovil> GetDepartamentos()
        {
            var dptos = (from x in _db.Departamentos
                         select new DepartamentoMovil
                         {
                             Descripcion = x.Descripcion,
                             DepartamentoId = x.DepartamentoId,
                             PaisId = x.PaisId
                         }).ToList();

            return dptos;
        }

        public List<CiudadMovil> GetCiudades()
        {
            var ciudades = (from x in _db.Ciudads
                            select new CiudadMovil
                            {
                                Descripcion = x.Descripcion,
                                DepartamentoId = x.DepartamentoId,
                                CiudadId = x.CiudadId
                            }).ToList();

            return ciudades;
        }

        public List<BarrioMovil> GetBarrios()
        {
            var barrios = (from x in _db.Barrios
                           select new BarrioMovil
                           {
                               Descripcion = x.Descripcion,
                               CiudadId = x.CiudadId,
                               BarrioId = x.BarrioId
                           }).ToList();

            return barrios;
        }

        public List<ContribuyenteMovil> GetTContribuyentes()
        {
            var tContribuyentes = (from x in _db.TipoDeContribuyentes
                                   select new ContribuyenteMovil
                                   {
                                       RegimenId = x.RegimenId,
                                       TipoContribuyenteId = x.TipoDeContribuyenteId,
                                       Descripcion = x.Descripcion
                                   }).ToList();

            return tContribuyentes;
        }

        public List<RegimenMovil> GetRegimenes()
        {
            var regimenes = (from x in _db.Regimen
                             select new RegimenMovil
                             {
                                 RegimenId = x.RegimenId,
                                 Descripcion = x.Descripcion
                             }).ToList();

            return regimenes;
        }

        public List<TipoDocumentoMovil> GetTDocumentos()
        {
            var tDocumentos = (from x in _db.TipoDeDocumentoes
                               where x.TipoDeDocumentoId != 2
                               select new TipoDocumentoMovil
                               {
                                   TipoDocumentoId = x.TipoDeDocumentoId,
                                   Descripcion = x.Descripcion
                               }).ToList();

            return tDocumentos;
        }

        public List<ZonaDb> GetZonasVendedor(int vendedorId)
        {
            var zonas = (from x in _db.Rutas
                         join z in _db.Zonas on x.ZonaId equals z.ZonaId
                         where x.VendedorId == vendedorId
                               && x.Estado == 1
                               && z.Estado == 1
                         group z by new
                         {
                             z.ZonaId,
                             z.Descripcion
                         } into g
                         select new ZonaDb
                         {
                             ZonaId = g.Key.ZonaId,
                             Descripcion = g.Key.Descripcion
                         }).ToList();

            return zonas;
        }

        #endregion

        #region Sincronizacion de cambios

        //Obtener los cambios para el equipo
        public List<int> CambiosEquipo(short equipoId)
        {
            var cambios = (from x in _db.TablasEquipos
                           where x.EquipoId == equipoId
                                 && x.Actualizar
                           select (int)x.TablaId).ToList();

            ActualizarEstadoCambios(cambios, equipoId, TipoActualizacion.General);
            return cambios;
        }

        //Cambios personas
        public List<ClienteMovil> CambiosClientes(short equipoId, short sucursalId, int intervaloDescarga)
        {
            var clientesMoviles = new List<ClienteMovil>();

            var cambios = (from x in _db.ClientesEquipos
                           where x.EquipoId == equipoId
                                 && x.Actualizar
                           select x.PersonaId).Take(intervaloDescarga).ToList();

            if (!cambios.Any()) return clientesMoviles;

            foreach (var c in cambios)
            {
                var clienteInfo = GetClienteMovil(c, sucursalId);

                if (clienteInfo != null)
                {
                    clientesMoviles.Add(clienteInfo);
                }
            }

            ActualizarEstadoCambios(cambios, equipoId, TipoActualizacion.Cliente);

            return clientesMoviles;
        }

        private ClienteMovil GetClienteMovil(int personaId, short idSucursal)
        {
            var clientes = (from c in _db.Clientes
                            join ccs in _db.ClienteCaracteristicaSucursals on c.PersonaId equals ccs.PersonaId
                            where c.PersonaId == personaId
                            && ccs.SucursalId == idSucursal
                            group c by new
                            {
                                c.PersonaId,
                                c.Persona.TipoDeDocumentoId,
                                c.Persona.NoIdentificacion,
                                c.Persona.DigitoDeChequeo,
                                c.Persona.Representante,
                                c.Persona.RazonSocial,
                                c.Persona.NombreCompleto,
                                c.Persona.PrimerNombre,
                                c.Persona.PrimerApellido,
                                c.Persona.Direccion,
                                c.Persona.Telefono1,
                                c.Persona.Email,
                                c.Persona.PaisId,
                                c.Persona.DepartamentoId,
                                c.Persona.CiudadId,
                                c.Persona.BarrioId,
                                c.Persona.CiudadDeExpedicionId,
                                c.Persona.FechaNacimiento,
                                c.Persona.TipoPersona,
                                c.Persona.RegimenId,
                                c.Persona.TipoDeContribuyenteId,
                                c.AplicaDpc,
                                c.PermiteUsoDeDatos,
                                c.CanalId,
                                c.FechaInicioCanal,
                                c.FechaFinCanal,
                                ccs.ListaId,
                                ccs.FechaInicioLista,
                                ccs.FechaFinLista,
                                c.Persona.Alias,
                                c.Persona.FechaDeSistema
                            } into g
                            select new ClienteMovil
                            {
                                ClienteId = g.Key.PersonaId,
                                TipoDocumento = g.Key.TipoDeDocumentoId,
                                NoIdentificacion = g.Key.NoIdentificacion,
                                NombreCompleto = g.Key.NombreCompleto,
                                PrimerNombre = g.Key.PrimerNombre,
                                PrimerApellido = g.Key.PrimerApellido,
                                Direccion = g.Key.Direccion,
                                Telefono = g.Key.Telefono1,
                                Email = g.Key.Email,
                                PaisId = g.Key.PaisId,
                                DepartamentoId = g.Key.DepartamentoId,
                                CiudadId = g.Key.CiudadId,
                                BarrioId = g.Key.BarrioId,
                                CiudadExpedicionId = g.Key.CiudadDeExpedicionId,
                                FechaNacimiento = g.Key.FechaNacimiento,
                                TipoPersonaId = g.Key.TipoPersona,
                                RegimenId = g.Key.RegimenId,
                                TipoContribuyenteId = g.Key.TipoDeContribuyenteId,
                                AplicaDpc = g.Key.AplicaDpc,
                                UsaDatos = g.Key.PermiteUsoDeDatos,
                                CanalId = g.Key.CanalId,
                                FechaInicioCanal = g.Key.FechaInicioCanal,
                                FechaFinCanal = g.Key.FechaFinCanal,
                                ListaId = g.Key.ListaId,
                                FechaInicioLista = g.Key.FechaInicioLista,
                                FechaFinLista = g.Key.FechaFinLista,
                                Alias = g.Key.Alias,
                                FechaSistema = g.Key.FechaDeSistema
                            }).FirstOrDefault();

            return clientes;
        }

        //Cambios productos
        public List<ProductoMovil> CambiosProductos(short equipoId, short sucursalId, int intervaloDescarga)
        {
            var productosMoviles = new List<ProductoMovil>();

            var cambios = (from x in _db.ProductosEquipos
                           where x.EquipoId == equipoId
                                 && x.Actualizar
                           select x.ProductoId).Take(intervaloDescarga).ToList();

            if (!cambios.Any()) return productosMoviles;

            foreach (var c in cambios)
            {
                var productoInfo = GetProductoMovil(c, sucursalId);

                if (productoInfo != null)
                {
                    productosMoviles.Add(productoInfo);
                }
            }

            ActualizarEstadoCambios(cambios, equipoId, TipoActualizacion.Producto);

            return productosMoviles;
        }

        public ProductoMovil GetProductoMovil(int productoId, short sucursalId)
        {
            return (from p in _db.Productos
                    join pp in _db.ProductosPrecios on p.ProductoId equals pp.ProductoId
                    join pcs in _db.ProductosCaracteristicasSucursals on new { pp.SucursalId, pp.ProductoId } equals new { pcs.SucursalId, pcs.ProductoId }
                    where pp.SucursalId == sucursalId
                          && p.ProductoId == productoId
                          && pcs.Estado
                          && pcs.PermiteVender
                    select new ProductoMovil
                    {
                        IdProducto = p.ProductoId,
                        IdFamilia1 = p.Familia1Id,
                        DescripcionLarga = p.DescripcionLarga,
                        DescripcionCorta = p.DescripcionCorta,
                        Existencias = p.ProductosBodegas.Where(y => y.ProductoId == p.ProductoId &&
                                                                    y.Bodega.SucursalId == sucursalId).Sum(s => s.Existencia),
                        PrecioCosto = pp.PrecioCosto,
                        PrecioPublico1 = pp.PrecioPublico1,
                        PrecioPublico2 = pp.PrecioPublico2,
                        PrecioPublico3 = pp.PrecioPublico3,
                        PrecioPublico4 = pp.PrecioPublico4,
                        Cantidad1 = pp.Cantidad1,
                        Cantidad2 = pp.Cantidad2,
                        Cantidad3 = pp.Cantidad3,
                        Cantidad4 = pp.Cantidad4,
                        Utilidad1 = pp.Utilidad1,
                        Utilidad2 = pp.Utilidad2,
                        Utilidad3 = pp.Utilidad3,
                        Utilidad4 = pp.Utilidad4,
                        EsCombo = p.EsConjunto,
                        Embalaje = p.Embalaje,
                        Dc1 = pp.Dc1,
                        Dc2 = pp.Dc2,
                        Dc3 = pp.Dc3,
                        Dc4 = pp.Dc4,
                        Dc5 = pp.Dc5,
                        Df1 = pp.Df1,
                        Df2 = pp.Df2,
                        Df3 = pp.Df3,
                        Df4 = pp.Df4,
                        Df5 = pp.Df5,
                        IvaVentaId = p.IvaVentaId,
                        IvaCompraId = p.IvaCompraId,
                        //EsAlterno = p.EsAlterno,
                        EsAncheta = p.EsAncheta,
                        EsBolsa = p.EsBolsa,
                        EsConcesion = p.EsConcesion,
                        EsObsequio = p.EsObsequio,
                        EsProduccion = p.EsProduccion,
                        EsServicio = p.EsServicio,
                        Interno = p.Interno,
                        NoManejaInventario = p.NoManejaInventario,
                        PerteneceAsociacion = p.PerteneceAsociacion,
                        ProductoWeb = p.ProductoWeb,
                        TieneLote = p.TieneLote,
                        ImpoConsumo = p.ImpoConsumo,
                        TieneSerial = p.TieneSerial,
                        VenderXFraccion = p.VenderXFraccion,
                        VenderXPeso = p.VenderXPeso
                    }).FirstOrDefault();
        }

        //Cambios Lista
        public List<ListaPreciosMovil> CambiosListas(short equipoId, short sucursalId, int intervalo)
        {
            var listasMovil = new List<ListaPreciosMovil>();

            var cambios = (from x in _db.ListaDePreciosEquipos
                           where x.EquipoId == equipoId
                                 && x.Actualizar
                           select (int)x.ListaId).Take(intervalo).ToList();

            if (!cambios.Any()) return listasMovil;

            foreach (var c in cambios)
            {
                var listaInfo = GetListasMovil(c, sucursalId);

                if (listaInfo != null)
                {
                    listasMovil.Add(listaInfo);
                }
            }

            ActualizarEstadoCambios(cambios, equipoId, TipoActualizacion.Lista);

            return listasMovil;
        }

        private ListaPreciosMovil GetListasMovil(int listaId, short sucursalId)
        {
            var lista = (from x in _db.ListaDePrecios
                         where x.ListaId == listaId
                         && x.SucursalId == sucursalId
                         && x.Estado == 1
                         select new ListaPreciosMovil
                         {
                             ListaId = x.ListaId,
                             Descripcion = x.Descripcion,
                             ImprimirSinIva = x.ImprimirSinIva,
                             LimitarLista = x.LimitarLista
                         }).FirstOrDefault();

            return lista;
        }

        //Cambios ListaDetalle
        public List<ListaPreciosDetalleMovil> CambiosListaDetalles(short equipoId, int intervalo)
        {
            var listaDetalleMovil = new List<ListaPreciosDetalleMovil>();

            var cambios = (from x in _db.ListaDePreciosEquiposDetalles
                           where x.EquipoId == equipoId
                                 && x.Actualizar
                           select new ListaPreciosDetalleMovil
                           {
                               ListaId = x.ListaId,
                               ProductoId = x.ProductoId
                           }).Take(intervalo).ToList();

            if (!cambios.Any()) return listaDetalleMovil;

            foreach (var c in cambios)
            {
                var listaInfo = GetListaDetalleMovil(c.ListaId, c.ProductoId);

                if (listaInfo != null)
                {
                    listaDetalleMovil.Add(listaInfo);
                }
                else
                {
                    continue;
                }

                ActualizarEstadoCambiosListasDetalle(c, equipoId);
            }


            return listaDetalleMovil;
        }

        private ListaPreciosDetalleMovil GetListaDetalleMovil(int listaId, int productoId)
        {
            var lista = (from x in _db.ListaDePreciosDetalles
                         where x.ListaId == listaId
                         && x.ProductoId == productoId
                         select new ListaPreciosDetalleMovil
                         {
                             ListaId = x.ListaId,
                             Descripcion = x.Descripcion,
                             ProductoId = x.ProductoId,
                             PrecioLista = x.PrecioLista
                         }).FirstOrDefault();

            return lista;
        }

        //Cambios Evento
        public List<EventoDb> CambiosEventos(short equipoId, short sucursalId, int intervalo)
        {
            var eventoMovil = new List<EventoDb>();

            var cambios = (from x in _db.EventosEquipos
                           where x.EquipoId == equipoId
                                 && x.Actualizar
                           select x.EventoId).Take(intervalo).ToList();

            if (!cambios.Any()) return eventoMovil;

            foreach (var c in cambios)
            {
                var eventoInfo = GetEventosMovil(c, sucursalId);

                if (eventoInfo != null)
                {
                    eventoMovil.Add(eventoInfo);
                }
            }

            ActualizarEstadoCambios(cambios, equipoId, TipoActualizacion.Evento);

            return eventoMovil;
        }

        private EventoDb GetEventosMovil(int eventoId, short sucursalId)
        {
            var evento = (from x in _db.Eventos
                         where x.EventoId == eventoId
                         && x.SucursalId == sucursalId
                         && x.Estado == 1
                         select new EventoDb
                         {
                             EventoId = x.EventoId,
                             Descripcion = x.Descripcion,
                             SucursalId = x.SucursalId,
                             FechaIni = x.FechaIni,
                             FechaFin = x.FechaFin,
                             HoraIni = x.HoraIni,
                             HoraFin = x.HoraFin,
                             Lun = x.Lun,
                             Mar = x.Mar,
                             Mie = x.Mie,
                             Jue = x.Jue,
                             Vie = x.Vie,
                             Sab = x.Sab,
                             Dom = x.Dom
                         }).FirstOrDefault();

            return evento;
        }
        
        //Cambios EventoDetalle
        public List<EventosDetalleDb> CambiosEventoDetalles(short equipoId, int intervalo)
        {
            var eventoDetalleMovil = new List<EventosDetalleDb>();

            var cambios = (from x in _db.EventosEquiposDetalles
                           where x.EquipoId == equipoId
                                 && x.Actualizar
                           select new EventosDetalleDb
                           {
                               EventoId = x.EventoId,
                               ProductoId = x.ProductoId
                           }).Take(intervalo).ToList();

            if (!cambios.Any()) return eventoDetalleMovil;

            foreach (var c in cambios)
            {
                var eventoInfo = GetEventoDetalleMovil(c.EventoId, c.ProductoId);

                if (eventoInfo != null)
                {
                    eventoDetalleMovil.Add(eventoInfo);
                }
                else
                {
                    continue;
                }

                ActualizarEstadoCambiosEventosDetalle(c, equipoId);
            }


            return eventoDetalleMovil;
        }

        private EventosDetalleDb GetEventoDetalleMovil(int eventoId, int productoId)
        {
            var eventoDetalle = (from x in _db.EventosDescuentoDetalles
                         where x.EventoId == eventoId
                         && x.ProductoId == productoId
                         select new EventosDetalleDb
                         {
                              EventoId = x.EventoId,
                              ProductoId = x.ProductoId,
                              CodigoAlterno = x.CodigoAlterno,
                              Margen = x.Margen,
                              PrecioEvento = x.PrecioEvento,
                              DescuentoAdicional = x.DescuentoAdicional,
                              DescuentoTotal = x.DescuentoTotal,
                              TipoLiquidacionId = x.TipoLiquidacionId,
                              Descuento = x.Descuento,
                              Fecha = x.Fecha
                         }).FirstOrDefault();

            return eventoDetalle;
        }

        //Cambios tipo empresa
        //public ParametrizarCajaMovil GetParametrosEquipo(short equipoId)
        //{
        //    return (from pc in _db.ParametrizarCajas
        //            join s in _db.Sucursals on pc.SucursalId equals s.SucursalId
        //            where pc.EquipoId == equipoId
        //            select new ParametrizarCajaMovil
        //            {
        //                EquipoId = pc.EquipoId,
        //                BodegaId = pc.BodegaId,
        //                SucursalId = pc.SucursalId,
        //                CentroDeCostoId = pc.CentroCostoId,
        //                EmpresaId = s.EmpresaId
        //            }).FirstOrDefault();
        //}

        private void ActualizarEstadoCambios(List<int> registroActualizar, short equipoId, TipoActualizacion tipo)
        {
            switch (tipo)
            {
                case TipoActualizacion.Cliente:

                    var updateClientes =
                            _db.ClientesEquipos.Where(x => registroActualizar.Contains(x.PersonaId) && equipoId == x.EquipoId).ToList();
                    updateClientes.ForEach(x => x.Actualizar = false);
                    _db.SaveChanges();
                    break;

                case TipoActualizacion.Producto:

                    var updateProductos =
                            _db.ProductosEquipos.Where(x => registroActualizar.Contains(x.ProductoId) && equipoId == x.EquipoId).ToList();
                    updateProductos.ForEach(x => x.Actualizar = false);
                    _db.SaveChanges();
                    break;

                case TipoActualizacion.General:
                    var updateGeneral =
                            _db.TablasEquipos.Where(x => registroActualizar.Contains(x.TablaId) && equipoId == x.EquipoId).ToList();
                    updateGeneral.ForEach(x => x.Actualizar = false);
                    _db.SaveChanges();
                    break;

                case TipoActualizacion.Lista:
                    var updateLista =
                            _db.ListaDePreciosEquipos.Where(x => registroActualizar.Contains(x.ListaId) && equipoId == x.EquipoId).ToList();
                    updateLista.ForEach(x => x.Actualizar = false);
                    _db.SaveChanges();
                    break;

                case TipoActualizacion.Evento:
                    var updateEvento =
                            _db.EventosEquipos.Where(x => registroActualizar.Contains(x.EventoId) && equipoId == x.EquipoId).ToList();
                    updateEvento.ForEach(x => x.Actualizar = false);
                    _db.SaveChanges();
                    break;
            }

        }

        private void ActualizarEstadoCambiosListasDetalle(ListaPreciosDetalleMovil registrosActualizar, short equipoId)
        {

            var updateListaDetalle =
                    _db.ListaDePreciosEquiposDetalles.First(x => x.ListaId == registrosActualizar.ListaId
                                                            && x.ProductoId == registrosActualizar.ProductoId
                                                            && equipoId == x.EquipoId);
            updateListaDetalle.Actualizar = false;
            _db.SaveChanges();

        }

        private void ActualizarEstadoCambiosEventosDetalle(EventosDetalleDb registrosActualizar, short equipoId)
        {

            var updateEventoDetalle =
                    _db.EventosEquiposDetalles.First(x => x.EventoId == registrosActualizar.EventoId
                                                            && x.ProductoId == registrosActualizar.ProductoId
                                                            && equipoId == x.EquipoId);
            updateEventoDetalle.Actualizar = false;
            _db.SaveChanges();

        }

        public bool GetExigeOrden(short equipoId)
        {
            var data = (from x in _db.ParametrizarCajas
                        where 
                            x.EquipoId == equipoId
                        select x.ExigeOrdenClientePedido).FirstOrDefault();

            return data;
        }

        #endregion

        #endregion
    }
}