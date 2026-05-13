using MoreLinq;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.Context.ServidorModels.Datos_cliente;
using WebAPI.BaseDeDatos.Context.ServidorModels.Enums;
using WebAPI.BaseDeDatos.Tools;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class ClienteWebService : Herramientas<Persona>
    {
        #region Constructor

        public ClienteWebService(BDPlusEntities db) : base(db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos

        //Registrar clientes
        public void NuevoCliente(ClientesNuevosDb cliente, int vendedorId, short rutaId, short equipoId)
        {
            if (cliente == null) throw new ArgumentNullException("Hay un error en el cliente que intenta guardar!");

            ServerLog.Add("iniciando insercion de nuevo cliente");
            ServerLog.Add("generando consecutivo");
            var consecutivo = GetConsecutivoClientesNuevo();

            ServerLog.Add("transformando clase ClientesNuevosDb en clientenuevo");
            var nuevoRegistro = EntityConverter.EntidadClienteNuevo(cliente, consecutivo, vendedorId, rutaId, equipoId);

            ServerLog.Add("agregando el cliente nuevo para guardar");
            _db.ClientesNuevos.Add(nuevoRegistro);

            ServerLog.Add("Creando objeto de movimiento x procesar");
            var movimientoXProcesar = new MovimientosxProcesar
            {
                Id = GetConsecutivoMovimiento(),
                SucursalId = cliente.ParamsEmpresa.SucursalId,
                BodegaId = cliente.ParamsEmpresa.BodegaId,
                EmpresaId = cliente.ParamsEmpresa.EmpresaId,
                NoDocumento = cliente.NoIdentificacion,
                UsuarioId = vendedorId,
                Procesada = false,
                Contabilizada = false,
                TipoProceso = 1,
                FechaDeProceso = DateTime.Now,
                FechaDeSistema = DateTime.Now,
                FechaDocumento = cliente.FechaSistema,
                EquipoId = cliente.ParamsEmpresa.EquipoId
            };

            ServerLog.Add("Agregando movimiento x procesar para guardar");
            _db.MovimientosxProcesars.Add(movimientoXProcesar);

            ServerLog.Add("Guardando cambios");
            _db.SaveChanges();
        }

        public void NuevoCliente(ClienteMovil cliente, int vendedorId, short rutaId, short equipoId)
        {
            var consecutivo = GetConsecutivoClientesNuevo();
            var nuevoRegistro = EntityConverter.EntidadClienteServidor(cliente, consecutivo, vendedorId, rutaId, equipoId);
            _db.ClientesNuevos.Add(nuevoRegistro);

            var movimientoXProcesar = new MovimientosxProcesar
            {
                Id = GetConsecutivoMovimiento(),
                SucursalId = cliente.ParametrosEmpresariales.SucursalId,
                BodegaId = cliente.ParametrosEmpresariales.BodegaId,
                EmpresaId = cliente.ParametrosEmpresariales.EmpresaId,
                NoDocumento = cliente.NoIdentificacion,
                UsuarioId = vendedorId,
                Procesada = false,
                Contabilizada = false,
                TipoProceso = 1,
                FechaDeProceso = DateTime.Now,
                FechaDeSistema = DateTime.Now,
                FechaDocumento = cliente.FechaSistema,
                EquipoId = cliente.ParametrosEmpresariales.EquipoId
            };

            //ServerLog.Add("agregando movimiento x procesar para guardar");
            _db.MovimientosxProcesars.Add(movimientoXProcesar);

            //ServerLog.Add("ejecutando save changes");
            _db.SaveChanges();
        }

        public List<SucursalMovil> GetSucursalesId()
        {
            var listaIdSucursales = (from x in _db.Sucursals
                                     select new SucursalMovil
                                     {
                                         SucursalId = x.SucursalId
                                     }).ToList();

            return listaIdSucursales;
        }

        //Consultas
        //Obtiene los clientes de la ruta actual
        public List<ClientesRutasMovil> GetClientesRuta(int idVendedor, int rutaId, short sucursalId, DateTime appDate)
        {
            ActualizarCoordenadas();
            converterToCoordenadas(500);

            var fecha = appDate.Date;

            var clientesVisitados = _db.ClientesVisitados
                                        .Where(x => x.RutaId == rutaId && x.VendedorId == idVendedor && DbFunctions.TruncateTime(x.FechaVisita) == fecha)
                                        .GroupBy(x => x.ClienteId)
                                        .Select(x => new { clienteId = x.Key }).ToList();
            var clientesRuta = (
                from rc in _db.RutasClientes
                join c in _db.Clientes on rc.ClienteId equals c.PersonaId
                join r in _db.Rutas on rc.RutaId equals r.RutaId
                join ccs in _db.ClienteCaracteristicaSucursals on rc.ClienteId equals ccs.PersonaId
                where
                       rc.RutaId == rutaId
                    && r.Estado == (byte)Estado.Activo
                    && r.VendedorId == idVendedor
                    && ccs.SucursalId == sucursalId
                    && c.Estado == (byte)Estado.Activo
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
                        Email = c.Persona.Email,
                        BarrioId = c.Persona.BarrioId,
                        NoIdentificacion = c.Persona.NoIdentificacion,
                        AplicaDpc = c.AplicaDpc,
                        Coordenadas = c.Coordenadas,
                        UrlGps = c.UrlGps,
                        FechaUltimoPedido= c.SalidasDeMercancias.Max(x => x.FechaDeSalida),
                    }
                }).OrderBy(y => y.Orden).ToList();

            clientesRuta.ForEach(y => y.Cliente.Visitado = clientesVisitados.Any(x => x.clienteId == y.ClienteId));
            return clientesRuta;
        }

        //Obtiene el siguiente cliente respecto al orden
        public List<ClientesRutasMovil> GetSiguienteClienteRuta(
            int idVendedor, int rutaId, short sucursalId, DateTime appDate
            )
        {
            var lista = new List<ClientesRutasMovil>();
            //var fecha = DateTime.Now.Date;
            var fecha = appDate.Date;
            //nueva manera de obtener el cliente que sigue en la ruta
            var listaVisitados = (from x in _db.ClientesVisitados
                                  where x.RutaId == rutaId
                                  && DbFunctions.TruncateTime(x.FechaVisita) == fecha
                                  && (x.ClienteId != 0 || x.ClienteId != null)
                                  //&& x.NoIdentificacionNuevo == null
                                  select x.ClienteId).ToList();

            var cr = GetTotalClientesRuta(rutaId);

            var nOrder = (from x in cr
                          join y in listaVisitados on x.ClienteId equals y into lj
                          from y in lj.DefaultIfEmpty()
                          where
                            y == null
                          select x)
                          .OrderBy(a => a.OrdenId)
                          .ToList();

            var ordenMin = nOrder.Any() ? nOrder.Min(x => x.OrdenId) : 0;

            var listClientId = nOrder.Select(x => x.ClienteId).ToHashSet();
            var listRutaId = nOrder.Select(x => x.RutaId).ToHashSet();
            var clientes = _db.Clientes.Include(x => x.Persona).Where(x => listClientId.Contains(x.PersonaId) && x.Estado == (byte)Estado.Activo).ToList();
            var rutas = _db.Rutas.Where(x => listRutaId.Contains(x.RutaId) && x.Estado == (byte)Estado.Activo && x.VendedorId == idVendedor).ToList();

            var nextCliente = (
                from x in nOrder
                join c in clientes on x.ClienteId equals c.PersonaId
                join r in rutas on x.RutaId equals r.RutaId
                where
                     x.OrdenId == ordenMin
                select new ClientesRutasMovil
                {
                    ClienteId = x.ClienteId,
                    RutaId = x.RutaId,
                    Orden = x.OrdenId,
                    Cliente = new ClienteMovil
                    {
                        Alias = c.Persona.Alias,
                        ClienteId = c.Persona.PersonaId,
                        NombreCompleto = c.Persona.NombreCompleto,
                        RegimenId = c.Persona.RegimenId,
                        TipoContribuyenteId = c.Persona.TipoDeContribuyenteId,
                        Email = c.Persona.Email,
                        BarrioId = c.Persona.BarrioId,
                        NoIdentificacion = c.Persona.NoIdentificacion,
                        AplicaDpc = c.AplicaDpc
                    }
                }).OrderBy(y => y.Orden).FirstOrDefault();

            if (nextCliente != null)
                lista.Add(nextCliente);

            return lista;
        }

        //Obtiene el primer cliente que encuentre diferente a los clientes de la ruta actual
        public ClientesRutasMovil ClienteExtraRuta(int idVendedor, int rutaId)
        {
            var clienteExtraRuta = (
                from rc in _db.RutasClientes
                join c in _db.Clientes on rc.ClienteId equals c.PersonaId
                join r in _db.Rutas on rc.RutaId equals r.RutaId
                where 
                       (rutaId == 0 || rc.RutaId != rutaId)
                    && r.VendedorId == idVendedor
                    && c.Estado == 1
                    && r.Estado == 1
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
                        Email = c.Persona.Email,
                        NoIdentificacion = c.Persona.NoIdentificacion,
                        AplicaDpc = c.AplicaDpc
                    }
                }).FirstOrDefault();

            return clienteExtraRuta;
        }

        //Obtiene los clientes visitados
        public List<ClienteMovil> GetClientesVisitadosDiario(int vendedorId, int criterio, DateTime appDate)
        {
            //var fecha = DateTime.Now.Date;
            var fecha = appDate.Date;
            var listaClientesVisitados = new List<ClienteMovil>();

            var cVisitados = (from cv in _db.ClientesVisitados
                              where
                                DbFunctions.TruncateTime(cv.FechaVisita) == fecha
                                && cv.ClienteId != null
                                && cv.VendedorId == vendedorId
                              select cv.ClienteId).ToList();

            if (!cVisitados.Any()) return listaClientesVisitados;

            foreach (var cVisitado in cVisitados)
            {
                if (cVisitado == null) continue;

                var c = GetClienteInfo(cVisitado, appDate);

                listaClientesVisitados.Add(c);
            }

            return listaClientesVisitados.OrderBy(x => x.NombreCompleto).ToList();
        }

        //Obtiene los clientes diferentes a la ruta actual o extra ruta
        public List<ClienteMovil> GetClientesExtraRuta(int vendedorId, int rutaId, short sucursalId, int criterio)
        {
            var consulta = (from c in _db.Clientes
                            join rc in _db.RutasClientes on c.PersonaId equals rc.ClienteId
                            join r in _db.Rutas on rc.RutaId equals r.RutaId
                            join ccs in _db.ClienteCaracteristicaSucursals on new { c.PersonaId, SucursalId = sucursalId } equals new { ccs.PersonaId, ccs.SucursalId }
                            where r.VendedorId == vendedorId
                                && r.Estado == 1
                                  && c.PersonaId == rc.ClienteId
                                  && c.Estado == 1
                                  && (rutaId == 0 || rc.RutaId != rutaId)
                                  && (criterio == 0 || c.PersonaId < criterio)
                            group c by c into g
                            select new ClienteMovil
                            {
                                ClienteId = g.Key.PersonaId,
                                NombreCompleto = g.Key.Persona.NombreCompleto,
                                PrimerNombre = g.Key.Persona.PrimerNombre,
                                PrimerApellido = g.Key.Persona.PrimerApellido,
                                SegundoNombre = g.Key.Persona.SegundoNombre,
                                SegundoApellido = g.Key.Persona.SegundoApellido,
                                Direccion = g.Key.Persona.Direccion,
                                TipoPersonaId = g.Key.Persona.TipoPersona,
                                RegimenId = g.Key.Persona.RegimenId,
                                TipoContribuyenteId = g.Key.Persona.TipoDeContribuyenteId,
                                Alias = g.Key.Persona.Alias,
                                NoIdentificacion = g.Key.Persona.NoIdentificacion,
                                AplicaDpc = g.Key.AplicaDpc
                            }).OrderBy(x => x.NombreCompleto).ToList();

            return consulta;
        }

        //Obtiene todos los clientes del vendedor
        public List<ClienteMovil> GetClientes(int vendedorId, short sucursalId, int criterio)
        {
            return (from c in _db.Clientes
                    join rc in _db.RutasClientes on c.PersonaId equals rc.ClienteId
                    join r in _db.Rutas on rc.RutaId equals r.RutaId
                    join ccs in _db.ClienteCaracteristicaSucursals on c.PersonaId equals ccs.PersonaId
                    where
                        r.VendedorId == vendedorId
                        && ccs.SucursalId == sucursalId
                        && r.Estado == 1
                        && r.Zona.Estado == 1
                        && c.Estado == 1
                        && (criterio == 0 || c.PersonaId < criterio)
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
                        c.Persona.SegundoNombre,
                        c.Persona.SegundoApellido,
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
                        c.Coordenadas,
                        c.UrlGps,
                        fechaUltimoPedido = c.SalidasDeMercancias.Max(x => x.FechaDeSalida),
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
                        SegundoNombre = g.Key.SegundoNombre,
                        SegundoApellido = g.Key.SegundoApellido,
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
                        Pedidos = g.Key.pedidos,
                        Coordenadas = g.Key.Coordenadas,
                        UrlGps = g.Key.UrlGps,
                        FechaUltimoPedido = g.Key.fechaUltimoPedido,
                    }).OrderBy(x => x.NombreCompleto).ToList();
        }

        public List<ClienteMovil> GetAllClientes(short sucursalId, string busqueda = "", int criterio = 0)
        {
            busqueda = busqueda.Trim().ToLower();
            var model = (
                from c in _db.Clientes
                join ccs in _db.ClienteCaracteristicaSucursals on new { c.PersonaId, s = sucursalId } equals new { ccs.PersonaId, s = ccs.SucursalId }
                where
                       c.Persona.EsCliente
                    && c.Estado == (byte)Estado.Activo
                    && c.PersonaId > criterio
                    && (busqueda == string.Empty
                        || c.Persona.NombreCompleto.ToLower().Contains(busqueda)
                        || c.Persona.NoIdentificacion.ToLower().Contains(busqueda))
                select new ClienteMovil
                {
                    ClienteId = c.Persona.PersonaId,
                    TipoDocumento = c.Persona.TipoDeDocumentoId,
                    NoIdentificacion = c.Persona.NoIdentificacion,
                    NombreCompleto = c.Persona.NombreCompleto,
                    PrimerNombre = c.Persona.PrimerNombre,
                    PrimerApellido = c.Persona.PrimerApellido,
                    SegundoNombre = c.Persona.SegundoNombre,
                    SegundoApellido = c.Persona.SegundoApellido,
                    Direccion = c.Persona.Direccion,
                    Telefono = c.Persona.Telefono1,
                    Email = c.Persona.Email,
                    PaisId = c.Persona.PaisId,
                    DepartamentoId = c.Persona.DepartamentoId,
                    CiudadId = c.Persona.CiudadId,
                    BarrioId = c.Persona.BarrioId,
                    CiudadExpedicionId = c.Persona.CiudadDeExpedicionId,
                    FechaNacimiento = c.Persona.FechaNacimiento,
                    TipoPersonaId = c.Persona.TipoPersona,
                    RegimenId = c.Persona.RegimenId,
                    TipoContribuyenteId = c.Persona.TipoDeContribuyenteId,
                    AplicaDpc = c.AplicaDpc,
                    UsaDatos = c.PermiteUsoDeDatos,
                    CanalId = c.CanalId,
                    FechaInicioCanal = c.FechaInicioCanal,
                    FechaFinCanal = c.FechaFinCanal,
                    ListaId = ccs.ListaId,
                    FechaInicioLista = ccs.FechaInicioLista,
                    FechaFinLista = ccs.FechaFinLista,
                    Alias = c.Persona.Alias
                }).OrderBy(x => x.ClienteId).Take(50).ToList();

            return model;
        }

        //Obtiene la informacion de un cliente especifico
        public ClienteMovil GetClienteInfo(int? clienteId, DateTime appDate)
        {
            //var fecha = DateTime.Now.Date;
            var fecha = appDate.Date;

            if (clienteId == null) return null;
            return (from c in _db.Clientes
                    join ccs in _db.ClienteCaracteristicaSucursals on c.PersonaId equals ccs.PersonaId into g
                    from ccs in g.DefaultIfEmpty()
                    join cv in _db.ClientesVisitados
                                .Where(x => DbFunctions.TruncateTime(x.FechaVisita) == fecha)
                                .GroupBy(x => x.ClienteId)
                                .Select(x => new { clienteId = x.Key })
                        on c.PersonaId equals cv.clienteId into ljcv
                    from cv in ljcv.DefaultIfEmpty()
                    where c.PersonaId == clienteId
                    select new ClienteMovil
                    {
                        ClienteId = c.PersonaId,
                        NombreCompleto = c.Persona.NombreCompleto,
                        RegimenId = c.Persona.RegimenId,
                        TipoContribuyenteId = c.Persona.TipoDeContribuyenteId,
                        ListaId = ccs.ListaId,
                        CanalId = c.CanalId,
                        FechaInicioLista = ccs.FechaInicioLista,
                        FechaFinLista = ccs.FechaFinLista,
                        FechaInicioCanal = c.FechaInicioCanal,
                        FechaFinCanal = c.FechaFinCanal,
                        Alias = c.Persona.Alias,
                        NoIdentificacion = c.Persona.NoIdentificacion,
                        TipoDocumento = c.Persona.TipoDeDocumentoId,
                        DepartamentoId = c.Persona.DepartamentoId,
                        CiudadId = c.Persona.CiudadId,
                        BarrioId = c.Persona.BarrioId,
                        AplicaDpc = c.AplicaDpc,
                        Visitado = cv != null
                    }).FirstOrDefault();
        }

        public ClienteMovil GetClienteData(int? clienteId, short sucursalId)
        {
            var model = (
                from c in _db.Clientes.Include(x => x.Persona)
                join ccs in _db.ClienteCaracteristicaSucursals on new { c.PersonaId, s = sucursalId } equals new { ccs.PersonaId, s = ccs.SucursalId }
                where
                    c.PersonaId == clienteId
                select new ClienteMovil
                {
                    ClienteId = c.PersonaId,
                    TipoDocumento = c.Persona.TipoDeDocumentoId,
                    NoIdentificacion = c.Persona.NoIdentificacion,
                    NombreCompleto = c.Persona.NombreCompleto,
                    PrimerNombre = c.Persona.PrimerNombre,
                    PrimerApellido = c.Persona.PrimerApellido,
                    SegundoNombre = c.Persona.SegundoNombre,
                    SegundoApellido = c.Persona.SegundoApellido,
                    Direccion = c.Persona.Direccion,
                    Telefono = c.Persona.Telefono1,
                    Email = c.Persona.Email,
                    PaisId = c.Persona.PaisId,
                    DepartamentoId = c.Persona.DepartamentoId,
                    CiudadId = c.Persona.CiudadId,
                    BarrioId = c.Persona.BarrioId,
                    CiudadExpedicionId = c.Persona.CiudadDeExpedicionId,
                    FechaNacimiento = c.Persona.FechaNacimiento,
                    TipoPersonaId = c.Persona.TipoPersona,
                    RegimenId = c.Persona.RegimenId,
                    TipoContribuyenteId = c.Persona.TipoDeContribuyenteId,
                    AplicaDpc = c.AplicaDpc,
                    UsaDatos = c.PermiteUsoDeDatos,
                    CanalId = c.CanalId,
                    FechaInicioCanal = c.FechaInicioCanal,
                    FechaFinCanal = c.FechaFinCanal,
                    ListaId = ccs.ListaId,
                    FechaInicioLista = ccs.FechaInicioLista,
                    FechaFinLista = ccs.FechaFinLista,
                    Alias = c.Persona.Alias
                }).FirstOrDefault();

            return model;
        }

        //Obtiene el siguiente consecutivo para los registros nuevos
        public int GetIdConsecutivo()
        {
            var consecutivo = Consecutivo(x => x.PersonaId);
            return consecutivo;
        }

        //Obtiene el conteo de los clientes por ruta
        public RutaSeguimiento GetConteo(int vendedorId, int rutaId, DateTime appDate)
        {
            //var fecha = DateTime.Now.Date;
            var fecha = appDate.Date;

            var totalClientes = (from rc in _db.RutasClientes
                                 join r in _db.Rutas on rc.RutaId equals r.RutaId
                                 join c in _db.Clientes on rc.ClienteId equals c.PersonaId
                                 where r.VendedorId == vendedorId
                                        && r.Estado == 1
                                        && rc.RutaId == rutaId
                                        && c.Estado == 1
                                 select rc).Distinct().ToList().Count;

            var v = (from cv in _db.ClientesVisitados
                     join cr in _db.RutasClientes on cv.ClienteId equals cr.ClienteId
                     where cv.VendedorId == vendedorId
                           && cr.RutaId == rutaId
                           && DbFunctions.TruncateTime(cv.FechaVisita) == fecha
                           && cv.ClienteId != null
                     group cv by cv.ClienteId into g
                     select g.Key).ToList().Count;

            return new RutaSeguimiento
            {
                TotalClientes = totalClientes,
                ClientesVisitados = v,
                Pendientes = totalClientes - v
            };
        }

        public List<ClienteMovil> GetClientesVisitadosServidor(short rutaId, DateTime appDate)
        {
            var cRepo = _db.Personas;
            var clRepo = _db.Clientes;
            var fecha = appDate.Date;

            var visitados = (from x in _db.ClientesVisitados
                             join y in _db.RutasClientes on x.ClienteId equals y.ClienteId
                             where
                                x.ClienteId != null
                                && DbFunctions.TruncateTime(x.FechaVisita) == fecha
                                && y.RutaId == rutaId
                             group x by new { x.ClienteId } into g
                             select new ClienteMovil
                             {
                                 ClienteId = g.Key.ClienteId,
                                 NombreCompleto = cRepo.FirstOrDefault(y => y.PersonaId == g.Key.ClienteId).NombreCompleto,
                                 Alias = cRepo.FirstOrDefault(y => y.PersonaId == g.Key.ClienteId).Alias,
                                 NoIdentificacion = cRepo.FirstOrDefault(y => y.PersonaId == g.Key.ClienteId).NoIdentificacion,
                                 AplicaDpc = clRepo.FirstOrDefault(y => y.PersonaId == g.Key.ClienteId).AplicaDpc
                             }).OrderBy(x => x.NombreCompleto).ToList();

            return visitados;
        }

        public List<ClienteMovil> GetClientesPendientesServidor(short rutaId, short sucursalId, int vendedorId, DateTime appDate)
        {
            var fecha = appDate.Date;
            var cRepo = _db.Personas;
            var clRepo = _db.Clientes;

            var totalClientes = (from rc in _db.RutasClientes
                                 join r in _db.Rutas on rc.RutaId equals r.RutaId
                                 join c in _db.Clientes on rc.ClienteId equals c.PersonaId
                                 where r.VendedorId == vendedorId
                                        && r.Estado == 1
                                        && rc.RutaId == rutaId
                                        && c.Estado == 1
                                 group rc by rc.ClienteId into g
                                 select g.Key).ToList();

            var listaVisitados = (from x in _db.ClientesVisitados
                                  where x.RutaId == rutaId
                                  && DbFunctions.TruncateTime(x.FechaVisita) == fecha
                                  && (x.ClienteId != 0 || x.ClienteId != null)
                                  select x.ClienteId).ToList();

            //var cPendientes = (from x in totalClientes
            //                   join xa in listaVisitados on x equals xa into lj
            //                   join xb in cRepo on x equals xb.PersonaId
            //                   from xa in lj.DefaultIfEmpty()
            //                   where
            //                        xa == null
            //                   group new { x, xb } by x into g
            //                   select new ClienteMovil
            //                   {
            //                       ClienteId = g.Key,
            //                       NombreCompleto = g.Select(y => y.xb).FirstOrDefault()?.NombreCompleto,
            //                       Alias = g.Select(y => y.xb).FirstOrDefault()?.Alias,
            //                       NoIdentificacion = g.Select(y => y.xb).FirstOrDefault()?.NoIdentificacion,
            //                       AplicaDpc = clRepo.FirstOrDefault(y => y.PersonaId == g.Key).AplicaDpc
            //                   }).OrderBy(x => x.NombreCompleto).ToList();

            var cPendientes = (from x in totalClientes
                               join xa in listaVisitados on x equals xa into lj
                               from xa in lj.DefaultIfEmpty()
                               where
                                    xa == null
                               group x by x into g
                               select g.Key).ToList();

            var clientes = (from x in cPendientes
                            join xa in cRepo on x equals xa.PersonaId
                            join xb in clRepo on x equals xb.PersonaId
                            where
                               cPendientes.Contains(xa.PersonaId)
                            select new ClienteMovil
                            {
                                ClienteId = x,
                                NombreCompleto = xa.NombreCompleto,
                                Alias = xa.Alias,
                                NoIdentificacion = xa.NoIdentificacion,
                                AplicaDpc = xb.AplicaDpc
                            }).ToList();

            return clientes;
        }

        public long GetConsecutivoMovimiento()
        {
            var dbContext = new Herramientas<MovimientosxProcesar>(_db);
            var consecutivo = dbContext.Consecutivo(x => x.Id);
            return consecutivo;
        }

        public int GetConsecutivoClientesNuevo()
        {
            var dbContext = new Herramientas<ClientesNuevo>(_db);
            var consecutivo = dbContext.Consecutivo(x => x.Id);
            return consecutivo;
        }

        private string GetTipoDocumento(short tDocumentoId)
        {
            var tipoDocumento = (from x in _db.TipoDeDocumentoes
                                 where x.TipoDeDocumentoId == tDocumentoId
                                 select x.Descripcion).FirstOrDefault();

            return tipoDocumento;
        }

        private string GetDepartamento(short dptoId)
        {
            var dpto = (from x in _db.Departamentos
                        where x.DepartamentoId == dptoId
                        select x.Descripcion).FirstOrDefault();

            return dpto;
        }

        private string GetCidudad(short ciudadId)
        {
            var ciudad = (from x in _db.Ciudads
                          where x.CiudadId == ciudadId
                          select x.Descripcion).FirstOrDefault();

            return ciudad;
        }

        private string GetBarrio(short barrioId)
        {
            var barrio = (from x in _db.Barrios
                          where x.BarrioId == barrioId
                          select x.Descripcion).FirstOrDefault();

            return barrio;
        }

        private string GetRegimen(short regimenId)
        {
            var regimen = (from x in _db.Regimen
                           where x.RegimenId == regimenId
                           select x.Descripcion).FirstOrDefault();

            return regimen;
        }

        private string GetTipoContribuyente(short tContribuyenteId)
        {
            var tContribuyente = (from x in _db.TipoDeContribuyentes
                                  where x.TipoDeContribuyenteId == tContribuyenteId
                                  select x.Descripcion).FirstOrDefault();

            return tContribuyente;
        }

        public ClienteData GetClienteData(short tDocumentoId, short dptoId, short ciudadId, short barrioId, short regimenId, short tContribuyenteId)
        {
            return new ClienteData
            {
                TipoDocumento = GetTipoDocumento(tDocumentoId),
                Ciudad = GetCidudad(ciudadId),
                Departamento = GetDepartamento(dptoId),
                Barrio = GetBarrio(barrioId),
                Regimen = GetRegimen(regimenId),
                TipoContribuyente = GetTipoContribuyente(tContribuyenteId)
            };
        }

        private bool GetVisitado(int? clienteId, DateTime appDate)
        {
            //var fecha = DateTime.Now.Date;
            var fecha = appDate.Date;

            var v = (from x in _db.ClientesVisitados
                     where
                        x.ClienteId == clienteId
                        && DbFunctions.TruncateTime(x.FechaVisita) == fecha
                     select x).FirstOrDefault();

            return v != null ? true : false;
        }

        public bool CheckCliente(string noIdentificacion)
        {
            var c = (from x in _db.Personas
                     where
                        x.NoIdentificacion == noIdentificacion
                     select x.PersonaId).FirstOrDefault();

            return c != 0;
        }

        private List<RutasCliente> GetTotalClientesRuta(int rutaId)
        {
            var cr = (from x in _db.RutasClientes
                      join xa in _db.Clientes on x.ClienteId equals xa.PersonaId
                      where
                            x.RutaId == rutaId
                            && xa.Estado == 1
                      select x).ToList();

            return cr;
        }

        public double GetSaldoCartera(short empresaId, int clienteId)
        {
            var registro = _db.PersonasEmpresas.FirstOrDefault(x => x.EmpresaId == empresaId && x.PersonaId == clienteId);

            if (registro == null)
                return 0;

            if (!registro.PermiteCartera)
                return 0;

            return (registro.CupoNeto - registro.SaldoCartera);
        }

        #endregion

        #region Actualizar Coordenadas

        private void ActualizarCoordenadas()
        {
            var clientesPendientes = _db.Clientes
                .Where(c => c.Coordenadas == "PENDIENTE" && !string.IsNullOrEmpty(c.UrlGps))
                .ToList();

            foreach (var cliente in clientesPendientes)
            {
                try
                {
                    if (ValidUrl(cliente.UrlGps))
                    {
                        // Llama a tu función que extrae coordenadas desde la URL
                        double? lat = null;
                        double? lng = null;
                        bool status = false;
                        var extracUrl = ExtraerUrl(cliente.UrlGps);

                        (status, lat, lng) = ExtraerCoordenadas(extracUrl);
                        if (!status)
                        {
                            (status, lat, lng) = ExtractLatLng(extracUrl);
                        }
                        if (!status)
                        {
                            (status, lat, lng) = ExtractFromMapsSearchUrl(extracUrl);
                        }
                        if (status)
                        {
                            cliente.Coordenadas = $"{lat};{lng}";
                        }
                    }
                    else
                    {
                        cliente.Coordenadas = "NO VALID";
                    }
                }
                catch (Exception ex)
                {
                    // Aquí puedes loguear el error si tienes un sistema de logs
                    // o simplemente continuar con el siguiente
                    Console.WriteLine($"Error actualizando cliente {cliente.PersonaId}: {ex.Message}");
                }
            }

            _db.SaveChanges();
        }

        public void converterToCoordenadas(int take)
        {
            var query = _db.Clientes.OrderBy(c => c.PersonaId)
                        .Where(c => !string.IsNullOrEmpty(c.UrlGps) && string.IsNullOrEmpty(c.Coordenadas))
                        .Take(take)
                        .ToList();

            query.ForEach(x =>
            {
                if (ValidUrl(x.UrlGps))
                {
                    var url = ExtraerUrl(x.UrlGps);
                    double? lat = null;
                    double? lng = null;
                    bool status = false;

                    (status, lat, lng) = ExtraerCoordenadas(url);
                    if (!status)
                    {
                        (status, lat, lng) = ExtractLatLng(url);
                    }
                    if (!status)
                    {
                        (status, lat, lng) = ExtractFromMapsSearchUrl(url);
                    }

                    if (status)
                    {
                        x.Coordenadas = $"{lat};{lng}";
                    }
                    else
                    {
                        x.Coordenadas = "NO VALID";
                    }

                }
                else
                {
                    x.Coordenadas = "NO VALID";
                }
            });

            _db.SaveChanges();
        }


        private bool ValidUrl(string url)
        {
            return !string.IsNullOrWhiteSpace(url) &&
                   Uri.TryCreate(url, UriKind.Absolute, out Uri uriResult) &&
                   (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps) &&
                   // Comprobar que el texto original coincide exactamente con la URL analizada
                   uriResult.AbsoluteUri == url.Trim();
        }

        private string ExtraerUrl(string gpsUrl)
        {
            try
            {
                var request = (HttpWebRequest)WebRequest.Create(gpsUrl);
                request.Method = "HEAD";
                request.AllowAutoRedirect = false;

                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    if ((int)response.StatusCode == 301 || (int)response.StatusCode == 302)
                    {
                        string urlFinal = response.Headers["Location"];
                        return urlFinal;
                    }
                }

                return "No Valid";
            }
            catch (Exception)
            {

                return "No Valid";
            }
        }

        public static (bool ok, double? Latitud, double? Longitud) ExtraerCoordenadas(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return (false, null, null);

            // Busca !3dLAT!4dLNG en la URL
            var regex = new Regex(@"!3d([-+]?[0-9]*\.?[0-9]+)!4d([-+]?[0-9]*\.?[0-9]+)");
            var match = regex.Match(url);

            if (match.Success && match.Groups.Count == 3)
            {
                if (double.TryParse(match.Groups[1].Value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double lat) &&
                    double.TryParse(match.Groups[2].Value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double lng))
                {
                    return (true, lat, lng);
                }
            }

            return (false, null, null);
        }

        static (bool ok, double lat, double lon) ExtractLatLng(string url)
        {
            var atPart = url.Split('@');
            if (atPart.Length < 2) return (false, 0, 0);

            var coords = atPart[1].Split(',');
            if (coords.Length < 2) return (false, 0, 0);

            if (double.TryParse(coords[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double lat) &&
                double.TryParse(coords[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double lon))
            {
                return (true, lat, lon);
            }

            return (false, 0, 0);
        }

        (bool ok, double lat, double lon) ExtractFromMapsSearchUrl(string url)
        {
            try
            {
                var uri = new Uri(url);
                var path = uri.AbsolutePath; // "/maps/search/10.473164,+-73.260362"
                var segments = path.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);

                // Buscar segmento que tenga "numbers,coordinates"
                foreach (var seg in segments)
                {
                    if (seg.Contains(","))
                    {
                        var parts = seg.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length == 2)
                        {
                            string latStr = parts[0].Replace("+", "").Trim();
                            string lonStr = parts[1].Replace("+", "").Trim();

                            if (double.TryParse(latStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double lat) &&
                                double.TryParse(lonStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double lon))
                            {
                                return (true, lat, lon);
                            }
                        }
                    }
                }
            }
            catch
            {
                // Ignorar errores de parseo
            }

            return (false, 0, 0);
        }

        #endregion
    }
}