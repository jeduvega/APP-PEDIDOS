using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Pedidos.Helpers.CustomMethodsExtensions;
using Pedidos.Interface.Android;
using Pedidos.Interface.Portable.Conexion.Clientes;
using Pedidos.Model.AppModels;
using Pedidos.Model.AppModels.Datos_cliente;
using Pedidos.Model.DBMovil;
using Pedidos.Sqlite;
using Pedidos.Tools;
using Xamarin.Forms;

namespace Pedidos.LocalServices
{
    public class ClienteLocalService : IConnectionCliente
    {
        

        public ClienteLocalService()
        {
            
        }

        public async Task RegistrarCliente(ClientesNuevosDb c)
        {
            await Task.Run(() => NuevoCliente(c));
        }

        private void NuevoCliente(ClientesNuevosDb c)
        {
            UnitOfWorkGlobal.ClientesNuevosRepository.Insert(c);
        }

        public async Task InsertCliente(ClientesNuevosDb c)
        {
            await Task.Run(() => NewCustomer(c));
        }

        private void NewCustomer(ClientesNuevosDb c)
        {
            UnitOfWorkGlobal.ClientesNuevosRepository.Insert(c);
        }

        //Obtiene los clientes de la ruta del dia
        public async Task<List<ClientesRutasMovil>> GetClientesRuta(int idVendedor, int rutaId)
        {
            return await Task.Run(() => ClientesRuta(idVendedor, rutaId));
        }

        public List<ClientesRutasMovil> ClientesRuta(int idVendedor, int rutaId)
        {
            var cr = UnitOfWorkGlobal.ClientesRutasRepository.Get(x => x.RutaId == rutaId);
            var cl = UnitOfWorkGlobal.ClienteRepository.Get();
            var vis = UnitOfWorkGlobal.ClientesVisitadosRepository.Get(x => x.FechaVisita.Date == DateTime.Now.Date && x.IdCliente != 0);

            var cRuta = (from x in cr
                         join xa in cl on x.ClienteId equals xa.ClienteId
                         select new ClientesRutasMovil
                         {
                             ClienteId = x.ClienteId,
                             RutaId = x.RutaId,
                             Orden = x.Orden,
                             Cliente = new ClienteMovil
                             {
                                 Alias = xa.Alias,
                                 ClienteId = xa.ClienteId,
                                 NombreCompleto = xa.NombreCompleto,
                                 RegimenId = xa.RegimenId,
                                 TipoContribuyenteId = xa.TipoContribuyenteId,
                                 Email = xa.Email,
                                 BarrioId = xa.BarrioId ?? 0,
                                 NoIdentificacion = xa.NoIdentificacion,
                                 AplicaDpc = xa.AplicaDpc,
                                 Visitado = vis.FirstOrDefault(y => y.IdCliente == xa.ClienteId) != null ? true : false
                             }
                         }).OrderBy(y => y.Orden).ToList();

            return cRuta;
        }

        //Obtiene el siguiente cliente en la lista de clientes de la ruta del dia
        public async Task<ClientesRutasMovil> GetClienteRuta(int idVendedor, int rutaId)
        {
            return await Task.Run(() => ClienteRuta(idVendedor, rutaId));
        }

        public ClientesRutasMovil ClienteRuta(int idVendedor, int rutaId)
        {
            var v = UnitOfWorkGlobal.ClientesVisitadosRepository.Get(x => x.FechaVisita.Date == DateTime.Now.Date
                                                                && x.IdRuta == rutaId
                                                                && x.IdCliente != 0);

            var rc = UnitOfWorkGlobal.ClientesRutasRepository.Get(x => x.RutaId == rutaId);

            var ljResult = (from x in rc
                            join y in v on x.ClienteId equals y.IdCliente into lj
                            from y in lj.DefaultIfEmpty()
                            where
                                y == null
                            select x)
                            .OrderBy(a => a.Orden)
                            .ToList();

            var ordenMax = ljResult.Any() ? ljResult.Min(x => x.Orden) : 0;

            var nextCliente = (from x in ljResult
                               join c in UnitOfWorkGlobal.ClienteRepository.GetQuerable() on x.ClienteId equals c.ClienteId
                               where
                                    x.Orden == ordenMax
                               select new ClientesRutasMovil
                               {
                                   ClienteId = x.ClienteId,
                                   RutaId = x.RutaId,
                                   Orden = x.Orden,
                                   Cliente = new ClienteMovil
                                   {
                                       Alias = c.Alias,
                                       ClienteId = c.ClienteId,
                                       NombreCompleto = c.NombreCompleto,
                                       RegimenId = c.RegimenId,
                                       TipoContribuyenteId = c.TipoContribuyenteId,
                                       Email = c.Email,
                                       BarrioId = c.BarrioId ?? 0,
                                       NoIdentificacion = c.NoIdentificacion,
                                       NoParticipaEvento = c.NoParticipaEvento,
                                       AplicaDpc = c.AplicaDpc
                                   }
                               }).OrderBy(y => y.Orden).FirstOrDefault();

            return nextCliente;
        }


        //Obtiene un cliente de extra ruta, el primero que se encuentre
        public async Task<ClientesRutasMovil> GetClienteExtraRuta(int idVendedor, int rutaId)
        {
            return await Task.Run(() => ClienteExtraRuta(idVendedor, rutaId));
        }

        public ClientesRutasMovil ClienteExtraRuta(int idVendedor, int rutaId)
        {
            var cRepo = UnitOfWorkGlobal.ClienteRepository.GetQuerable();

            var clientesExtraRuta = (from x in UnitOfWorkGlobal.ClientesRutasRepository.GetQuerable()
                                     where
                                         (rutaId == 0 || x.RutaId != rutaId)
                                     select new ClientesRutasMovil
                                     {
                                         ClienteId = x.ClienteId,
                                         RutaId = x.RutaId,
                                         Orden = x.Orden,
                                         Cliente = cRepo.Where(y => y.ClienteId == x.ClienteId).Select(ya => new ClienteMovil
                                         {
                                             Alias = ya.Alias,
                                             ClienteId = ya.ClienteId,
                                             NombreCompleto = ya.NombreCompleto,
                                             RegimenId = ya.RegimenId,
                                             TipoContribuyenteId = ya.TipoContribuyenteId,
                                             Email = ya.Email,
                                             NoIdentificacion = ya.NoIdentificacion,
                                             NoParticipaEvento = ya.NoParticipaEvento,
                                             AplicaDpc = ya.AplicaDpc
                                         }).FirstOrDefault()
                                     }).FirstOrDefault();

            return clientesExtraRuta;
        }

        //Obtiene los clientes visitados de la ruta del dia
        public async Task<List<ClienteMovil>> CargarClientesVisitados(int criterio)
        {
            return await Task.Run(() => GetClientesVisitados(criterio));
        }

        public List<ClienteMovil> GetClientesVisitados(int criterio)
        {
            var fecha = DateTime.Now.Date;
            var rId = GlobalVar.Ruta.RutaId;

            var consulta = (from x in UnitOfWorkGlobal.ClientesRutasRepository.Get(y => y.RutaId == rId)
                            join xa in UnitOfWorkGlobal.ClientesVisitadosRepository.Get(y => y.IdCliente != 0
                                                                                            && y.IdVendedor == App.LocalData.IdVendedor
                                                                                            && y.IdRuta == rId
                                                                                            && y.FechaVisita.Date == fecha)
                            on x.ClienteId equals xa.IdCliente
                            group x by x.ClienteId into g
                            select g.Key).ToList();

            var clientes = (from c in UnitOfWorkGlobal.ClienteRepository.GetQuerable().Where(x => consulta.Contains(x.ClienteId))
                            select new ClienteMovil
                            {
                                ClienteId = c.ClienteId,
                                NombreCompleto = c.NombreCompleto,
                                RegimenId = c.RegimenId,
                                TipoContribuyenteId = c.TipoContribuyenteId,
                                ListaId = c.ListaId,
                                CanalId = c.CanalId,
                                FechaInicioLista = c.FechaInicioLista,
                                FechaFinLista = c.FechaFinLista,
                                FechaInicioCanal = c.FechaInicioCanal,
                                FechaFinCanal = c.FechaFinCanal,
                                Alias = c.Alias,
                                RutaId = c.RutaId,
                                NoIdentificacion = c.NoIdentificacion,
                                TipoDocumento = c.TipoDocumento,
                                BarrioId = c.BarrioId,
                                FechaNacimiento = c.FechaNacimiento,
                                CiudadId = c.CiudadId,
                                CiudadExpedicionId = c.CiudadExpedicionId,
                                DepartamentoId = c.DepartamentoId,
                                PrimerApellido = c.PrimerApellido,
                                TipoPersonaId = c.TipoPersonaId,
                                Email = c.Email,
                                PrimerNombre = c.PrimerNombre,
                                SegundoNombre = c.SegundoNombre,
                                SegundoApellido = c.SegundoApellido,
                                PaisId = c.PaisId,
                                Direccion = c.Direccion,
                                TipoClienteId = c.TipoClienteId,
                                Procesado = c.Procesado,
                                Jornada = c.Jornada,
                                UsaDatos = c.UsaDatos,
                                AplicaDpc = c.AplicaDpc,
                                Telefono = c.Telefono,
                                FechaSistema = c.FechaSistema,
                                NoParticipaEvento = c.NoParticipaEvento
                            }).OrderBy(x => x.NombreCompleto).ToList();

            return clientes as List<ClienteMovil>;
        }

        //Cargar clientes pendientes de la ruta actual
        public async Task<List<ClienteMovil>> CargarClientesPendientes(short rutaId)
        {
            return await Task.Run(() => GetClientesPendientes(rutaId));
        }

        private List<ClienteMovil> GetClientesPendientes(short rutaId)
        {
            var fecha = DateTime.Now.Date;
            var rId = GlobalVar.Ruta.RutaId;

            var consulta = (from x in UnitOfWorkGlobal.ClientesRutasRepository.Get(y => y.RutaId == rId)
                            join xa in UnitOfWorkGlobal.ClientesVisitadosRepository.Get(y => y.IdCliente != 0
                                                                                            && y.IdVendedor == App.LocalData.IdVendedor
                                                                                            && y.IdRuta == rId
                                                                                            && y.FechaVisita.Date == fecha)
                            on x.ClienteId equals xa.IdCliente
                            into lj
                            from xa in lj.DefaultIfEmpty()
                            where
                                xa == null
                            group x by x.ClienteId into g
                            select g.Key).ToList();

            var clientes = (from c in UnitOfWorkGlobal.ClienteRepository.GetQuerable().Where(y => consulta.Contains(y.ClienteId))
                            select new ClienteMovil
                            {
                                ClienteId = c.ClienteId,
                                NombreCompleto = c.NombreCompleto,
                                RegimenId = c.RegimenId,
                                TipoContribuyenteId = c.TipoContribuyenteId,
                                ListaId = c.ListaId,
                                CanalId = c.CanalId,
                                FechaInicioLista = c.FechaInicioLista,
                                FechaFinLista = c.FechaFinLista,
                                FechaInicioCanal = c.FechaInicioCanal,
                                FechaFinCanal = c.FechaFinCanal,
                                Alias = c.Alias,
                                RutaId = c.RutaId,
                                NoIdentificacion = c.NoIdentificacion,
                                TipoDocumento = c.TipoDocumento,
                                BarrioId = c.BarrioId,
                                FechaNacimiento = c.FechaNacimiento,
                                CiudadId = c.CiudadId,
                                CiudadExpedicionId = c.CiudadExpedicionId,
                                DepartamentoId = c.DepartamentoId,
                                PrimerApellido = c.PrimerApellido,
                                TipoPersonaId = c.TipoPersonaId,
                                Email = c.Email,
                                PrimerNombre = c.PrimerNombre,
                                SegundoNombre = c.SegundoNombre,
                                SegundoApellido = c.SegundoApellido,
                                PaisId = c.PaisId,
                                Direccion = c.Direccion,
                                TipoClienteId = c.TipoClienteId,
                                Procesado = c.Procesado,
                                Jornada = c.Jornada,
                                UsaDatos = c.UsaDatos,
                                AplicaDpc = c.AplicaDpc,
                                Telefono = c.Telefono,
                                FechaSistema = c.FechaSistema,
                                NoParticipaEvento = c.NoParticipaEvento
                            }).OrderBy(x => x.NombreCompleto).ToList();

            return clientes as List<ClienteMovil>;
        }

        //Obtiene los clientes diferentes a la ruta del dia
        public async Task<List<ClienteMovil>> CargarClientesExtraRutas(int vendedorId, int rutaId, int criterio = 0)
        {
            return await Task.Run(() => GetClientesExtraRuta(vendedorId, rutaId, criterio));
        }

        public List<ClienteMovil> GetClientesExtraRuta(int vendedorId, int rutaId, int criterio)
        {
            //Consulta que trae los clientes de las rutas diferentes a la actual
            var consulta = (from x in UnitOfWorkGlobal.ClientesRutasRepository.Get(y => (rutaId == 0 || y.RutaId != rutaId))
                            where
                                (rutaId == 0 || x.RutaId != rutaId)
                            select x.ClienteId).ToList();

            if (consulta.Count == 0) return new List<ClienteMovil>();

            var extraRuta = (from x in UnitOfWorkGlobal.ClienteRepository.GetQuerable().Where(y => consulta.Contains(y.ClienteId))
                             select new ClienteMovil
                             {
                                 ClienteId = x.ClienteId,
                                 NombreCompleto = x.NombreCompleto,
                                 PrimerNombre = x.PrimerNombre,
                                 PrimerApellido = x.PrimerApellido,
                                 SegundoNombre = x.SegundoNombre,
                                 SegundoApellido = x.SegundoApellido,
                                 Direccion = x.Direccion,
                                 TipoPersonaId = x.TipoPersonaId,
                                 RegimenId = x.RegimenId,
                                 TipoContribuyenteId = x.TipoContribuyenteId,
                                 Email = x.Email,
                                 NoIdentificacion = x.NoIdentificacion,
                                 Alias = x.Alias,
                                 AplicaDpc = x.AplicaDpc,
                                 NoParticipaEvento = x.NoParticipaEvento
                             }).OrderBy(y => y.NombreCompleto).ToList();

            return extraRuta as List<ClienteMovil>;
        }

        //Obtiene todos los clientes del vendedor
        public async Task<List<ClienteMovil>> CargarClientes(int vendedorId, int criterio)
        {
            return await Task.Run(() => LoadClientes(vendedorId, criterio));
        }

        private List<ClienteMovil> LoadClientes(int idVendedor, int criterio)
        {
            var consulta = (from c in UnitOfWorkGlobal.ClienteRepository.GetQuerable()
                            where
                                (criterio == 0 || c.ClienteId < criterio)
                            select new ClienteMovil
                            {
                                ClienteId = c.ClienteId,
                                NoIdentificacion = c.NoIdentificacion,
                                TipoDocumento = c.TipoDocumento,
                                NombreCompleto = c.NombreCompleto,
                                PrimerNombre = c.PrimerNombre,
                                PrimerApellido = c.PrimerApellido,
                                SegundoNombre = c.SegundoNombre,
                                SegundoApellido = c.SegundoApellido,
                                Direccion = c.Direccion,
                                TipoPersonaId = c.TipoPersonaId,
                                RegimenId = c.RegimenId,
                                TipoContribuyenteId = c.TipoContribuyenteId,
                                Alias = c.Alias,
                                RutaId = c.RutaId,
                                ListaId = c.ListaId,
                                FechaNacimiento = c.FechaNacimiento,
                                BarrioId = c.BarrioId,
                                CiudadId = c.CiudadId,
                                CiudadExpedicionId = c.CiudadExpedicionId,
                                DepartamentoId = c.DepartamentoId,
                                CanalId = c.CanalId,
                                PaisId = c.PaisId,
                                Email = c.Email,
                                Jornada = c.Jornada,
                                UsaDatos = c.UsaDatos,
                                AplicaDpc = c.AplicaDpc,
                                Procesado = c.Procesado,
                                TipoClienteId = c.TipoClienteId,
                                Telefono = c.Telefono,
                                FechaSistema = c.FechaSistema,
                                FechaInicioLista = c.FechaInicioLista,
                                FechaFinLista = c.FechaFinLista,
                                FechaInicioCanal = c.FechaInicioCanal,
                                FechaFinCanal = c.FechaFinCanal,
                                NoParticipaEvento = c.NoParticipaEvento
                            }).OrderBy(c => c.NombreCompleto).ToList();

            return consulta as List<ClienteMovil>;
        }

        //Obtiene la informacion del cliente especificado
        public async Task<ClienteMovil> GetClienteInfo(int? clienteId, string noIdentificacion)
        {
            return await Task.Run(() => ClienteInfo(clienteId, noIdentificacion));
        }

        public ClienteMovil ClienteInfo(int? clienteId, string noIdentificacion)
        {
            if (clienteId != null && clienteId != 0)
            {
                var clienteMovil = ClienteMovilInfo(clienteId);
                if (clienteMovil != null) return clienteMovil;
            }

            var cMovil = NuevoClienteInfo(noIdentificacion);
            return cMovil;
        }

        private ClienteMovil ClienteMovilInfo(int? clienteId)
        {
            if (clienteId == null || clienteId == 0) return null;

            return (from c in UnitOfWorkGlobal.ClienteRepository.GetQuerable()
                    where c.ClienteId == clienteId
                    select new ClienteMovil
                    {
                        ClienteId = c.ClienteId,
                        NombreCompleto = c.NombreCompleto,
                        RegimenId = c.RegimenId,
                        TipoContribuyenteId = c.TipoContribuyenteId,
                        ListaId = c.ListaId,
                        CanalId = c.CanalId,
                        FechaInicioLista = c.FechaInicioLista,
                        FechaFinLista = c.FechaFinLista,
                        FechaInicioCanal = c.FechaInicioCanal,
                        FechaFinCanal = c.FechaFinCanal,
                        Alias = c.Alias,
                        RutaId = c.RutaId,
                        NoIdentificacion = c.NoIdentificacion,
                        TipoDocumento = c.TipoDocumento,
                        BarrioId = c.BarrioId,
                        FechaNacimiento = c.FechaNacimiento,
                        CiudadId = c.CiudadId,
                        CiudadExpedicionId = c.CiudadExpedicionId,
                        DepartamentoId = c.DepartamentoId,
                        PrimerApellido = c.PrimerApellido,
                        TipoPersonaId = c.TipoPersonaId,
                        Email = c.Email,
                        PrimerNombre = c.PrimerNombre,
                        SegundoNombre = c.SegundoNombre,
                        SegundoApellido = c.SegundoApellido,
                        PaisId = c.PaisId,
                        Direccion = c.Direccion,
                        TipoClienteId = c.TipoClienteId,
                        Procesado = c.Procesado,
                        Jornada = c.Jornada,
                        UsaDatos = c.UsaDatos,
                        AplicaDpc = c.AplicaDpc,
                        Telefono = c.Telefono,
                        FechaSistema = c.FechaSistema,
                        NoParticipaEvento = c.NoParticipaEvento
                    }).FirstOrDefault();
        }

        private ClienteMovil NuevoClienteInfo(string noIdentificacion)
        {
            var cl = (from c in UnitOfWorkGlobal.ClienteRepository.GetQuerable()
                      where
                            c.NoIdentificacion == noIdentificacion
                      select new ClienteMovil
                      {
                          ClienteId = c.ClienteId,
                          NombreCompleto = c.NombreCompleto,
                          RegimenId = c.RegimenId,
                          TipoContribuyenteId = c.TipoContribuyenteId,
                          ListaId = c.ListaId,
                          CanalId = c.CanalId,
                          FechaInicioLista = c.FechaInicioLista,
                          FechaFinLista = c.FechaFinLista,
                          FechaInicioCanal = c.FechaInicioCanal,
                          FechaFinCanal = c.FechaFinCanal,
                          Alias = c.Alias,
                          RutaId = c.RutaId,
                          NoIdentificacion = c.NoIdentificacion,
                          TipoDocumento = c.TipoDocumento,
                          BarrioId = c.BarrioId,
                          FechaNacimiento = c.FechaNacimiento,
                          CiudadId = c.CiudadId,
                          CiudadExpedicionId = c.CiudadExpedicionId,
                          DepartamentoId = c.DepartamentoId,
                          PrimerApellido = c.PrimerApellido,
                          TipoPersonaId = c.TipoPersonaId,
                          Email = c.Email,
                          PrimerNombre = c.PrimerNombre,
                          SegundoNombre = c.SegundoNombre,
                          SegundoApellido = c.SegundoApellido,
                          PaisId = c.PaisId,
                          Direccion = c.Direccion,
                          TipoClienteId = c.TipoClienteId,
                          Procesado = c.Procesado,
                          Jornada = c.Jornada,
                          UsaDatos = c.UsaDatos,
                          AplicaDpc = c.AplicaDpc,
                          Telefono = c.Telefono,
                          FechaSistema = c.FechaSistema,
                          NoParticipaEvento = false
                      }).FirstOrDefault();

            if (cl != null) return cl;

            var cln = (from c in UnitOfWorkGlobal.ClientesNuevosRepository.GetQuerable()
                       where c.NoIdentificacion == noIdentificacion
                       select new ClienteMovil
                       {
                           ClienteId = null,
                           NombreCompleto = c.NombreCompleto,
                           RegimenId = c.RegimenId,
                           TipoContribuyenteId = c.TipoContribuyenteId,
                           ListaId = c.ListaId,
                           CanalId = c.CanalId,
                           FechaInicioLista = c.FechaInicioLista,
                           FechaFinLista = c.FechaFinLista,
                           FechaInicioCanal = c.FechaInicioCanal,
                           FechaFinCanal = c.FechaFinCanal,
                           Alias = c.Alias,
                           RutaId = c.RutaId,
                           NoIdentificacion = c.NoIdentificacion,
                           TipoDocumento = c.TipoDocumento,
                           BarrioId = c.BarrioId,
                           FechaNacimiento = c.FechaNacimiento,
                           CiudadId = c.CiudadId,
                           CiudadExpedicionId = c.CiudadExpedicionId,
                           DepartamentoId = c.DepartamentoId,
                           PrimerApellido = c.PrimerApellido,
                           TipoPersonaId = c.TipoPersonaId,
                           Email = c.Email,
                           PrimerNombre = c.PrimerNombre,
                           SegundoNombre = c.SegundoNombre,
                           SegundoApellido = c.SegundoApellido,
                           PaisId = c.PaisId,
                           Direccion = c.Direccion,
                           TipoClienteId = c.TipoClienteId,
                           Procesado = c.Procesado,
                           Jornada = c.Jornada,
                           UsaDatos = c.UsaDatos,
                           AplicaDpc = c.AplicaDpc,
                           Telefono = c.Telefono,
                           FechaSistema = c.FechaSistema,
                           NoParticipaEvento = false
                       }).FirstOrDefault();

            return cln;
        }

        //Obtiene el siguiente Id para nuevos registros
        public async Task<int> GetNextId()
        {
            return await Task.Run(() => SiguienteId());
        }

        private int SiguienteId()
        {
            var id = UnitOfWorkGlobal.ClienteRepository.Consecutivo(x => x.ClienteId);
            return id;
        }

        //Obtiene el conteo de los clientes (visitados y faltantes)
        public async Task<RutaSeguimiento> GetConteoClientes(int vendedorId, int rutaId)
        {
            return await Task.Run(() => ConteoClientes(vendedorId, rutaId));
        }

        private RutaSeguimiento ConteoClientes(int vendedorId, int rutaId)
        {
            var totalClientes = (from rc in UnitOfWorkGlobal.ClientesRutasRepository.GetQuerable()
                                 where
                                    rc.RutaId == rutaId
                                 select new ClienteMovil
                                 {
                                     ClienteId = rc.ClienteId
                                 }).ToList();
            
            if (!totalClientes.Any())
            {
                return new RutaSeguimiento
                {
                    TotalClientes = 0,
                    ClientesVisitados = 0
                };
            }

            var totalClientesOk = totalClientes as List<ClienteMovil>;
            var visitados = UnitOfWorkGlobal.ClientesVisitadosRepository.Get(x => x.IdRuta == rutaId
                                                                        && x.FechaVisita.Date == DateTime.Now.Date
                                                                        && x.IdCliente != 0);

            var vis = (from x in totalClientesOk
                       join xa in visitados on x.ClienteId equals xa.IdCliente
                       group x by x.ClienteId
                       into g
                       select new ClientesVisitadosDb { IdCliente = (int)g.Key }).ToList().Count();

            return new RutaSeguimiento
            {
                TotalClientes = totalClientes.Count(),
                ClientesVisitados = vis,
                Pendientes = totalClientes.Count() - vis
            };
        }

        private string GetTipoDocumento(short tDocumentoId)
        {
            var tipoDocumento = (from x in UnitOfWorkGlobal.TipoDocumentoRepository.GetQuerable()
                                 where x.TipoDocumentoId == tDocumentoId
                                 select x.Descripcion).FirstOrDefault();

            return tipoDocumento;
        }

        private string GetDepartamento(short dptoId)
        {
            var dpto = (from x in UnitOfWorkGlobal.DepartamentoRepository.GetQuerable()
                        where x.DepartamentoId == dptoId
                        select x.Descripcion).FirstOrDefault();

            return dpto;
        }

        private string GetCidudad(short ciudadId)
        {
            var ciudad = (from x in UnitOfWorkGlobal.CiudadRepository.GetQuerable()
                          where x.CiudadId == ciudadId
                          select x.Descripcion).FirstOrDefault();

            return ciudad;
        }

        private string GetBarrio(short barrioId)
        {
            var barrio = (from x in UnitOfWorkGlobal.BarrioRepository.GetQuerable()
                          where x.BarrioId == barrioId
                          select x.Descripcion).FirstOrDefault();

            return barrio;
        }

        private string GetRegimen(short regimenId)
        {
            var regimen = (from x in UnitOfWorkGlobal.RegimenRepository.GetQuerable()
                           where x.RegimenId == regimenId
                           select x.Descripcion).FirstOrDefault();

            return regimen;
        }

        private string GetTipoContribuyente(short tContribuyenteId)
        {
            var tContribuyente = (from x in UnitOfWorkGlobal.TipoContribuyenteRepository.GetQuerable()
                                  where x.TipoContribuyenteId == tContribuyenteId
                                  select x.Descripcion).FirstOrDefault();

            return tContribuyente;
        }

        public async Task<ClienteData> GetClienteData(short tDocumentoId, short dptoId, short ciudadId, short barrioId, short regimenId, short tContribuyenteId)
        {
            return await Task.Run(() => ClienteData(tDocumentoId, dptoId, ciudadId, barrioId, regimenId, tContribuyenteId));
        }

        private ClienteData ClienteData(short tDocumentoId, short dptoId, short ciudadId, short barrioId, short regimenId, short tContribuyenteId)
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

        public async Task<List<ClienteMovil>> CargarClientesNuevos(int criterio)
        {
            return await Task.Run(() => ClientesNuevos(criterio));
        }

        private List<ClienteMovil> ClientesNuevos(int criterio)
        {
            var clientesNuevos = (from c in UnitOfWorkGlobal.ClientesNuevosRepository.GetQuerable()
                                  where !c.Procesado
                                  select new ClienteMovil
                                  {
                                      NoIdentificacion = c.NoIdentificacion,
                                      TipoDocumento = c.TipoDocumento,
                                      NombreCompleto = c.NombreCompleto,
                                      PrimerNombre = c.PrimerNombre,
                                      PrimerApellido = c.PrimerApellido,
                                      SegundoNombre = c.SegundoNombre,
                                      SegundoApellido = c.SegundoApellido,
                                      Direccion = c.Direccion,
                                      TipoPersonaId = c.TipoPersonaId,
                                      RegimenId = c.RegimenId,
                                      TipoContribuyenteId = c.TipoContribuyenteId,
                                      Alias = c.Alias,
                                      RutaId = c.RutaId,
                                      ListaId = c.ListaId,
                                      FechaNacimiento = c.FechaNacimiento,
                                      BarrioId = c.BarrioId,
                                      CiudadId = c.CiudadId,
                                      CiudadExpedicionId = c.CiudadExpedicionId,
                                      DepartamentoId = c.DepartamentoId,
                                      CanalId = c.CanalId,
                                      PaisId = c.PaisId,
                                      Email = c.Email,
                                      Jornada = c.Jornada,
                                      UsaDatos = c.UsaDatos,
                                      AplicaDpc = c.AplicaDpc,
                                      Procesado = c.Procesado,
                                      TipoClienteId = c.TipoClienteId,
                                      Telefono = c.Telefono,
                                      FechaSistema = c.FechaSistema,
                                      FechaInicioLista = c.FechaInicioLista,
                                      FechaFinLista = c.FechaFinLista,
                                      FechaInicioCanal = c.FechaInicioCanal,
                                      FechaFinCanal = c.FechaFinCanal,
                                      NoParticipaEvento = false
                                  }).OrderByDescending(y => y.FechaSistema).ToList();

            return clientesNuevos as List<ClienteMovil>;
        }

        public async Task<ClienteMovil> GetClienteNuevo(string criterio)
        {
            return await Task.Run(() => ClienteNuevo(criterio));
        }

        private ClienteMovil ClienteNuevo(string criterio)
        {
            var newCliente = (from c in UnitOfWorkGlobal.ClientesNuevosRepository.GetQuerable()
                              where !c.Procesado
                              && c.NoIdentificacion == criterio
                              select new ClienteMovil
                              {
                                  NoIdentificacion = c.NoIdentificacion,
                                  TipoDocumento = c.TipoDocumento,
                                  NombreCompleto = c.NombreCompleto,
                                  PrimerNombre = c.PrimerNombre,
                                  PrimerApellido = c.PrimerApellido,
                                  SegundoNombre = c.SegundoNombre,
                                  SegundoApellido = c.SegundoApellido,
                                  Direccion = c.Direccion,
                                  TipoPersonaId = c.TipoPersonaId,
                                  RegimenId = c.RegimenId,
                                  TipoContribuyenteId = c.TipoContribuyenteId,
                                  Alias = c.Alias,
                                  RutaId = c.RutaId,
                                  ListaId = c.ListaId,
                                  FechaNacimiento = c.FechaNacimiento,
                                  BarrioId = c.BarrioId,
                                  CiudadId = c.CiudadId,
                                  CiudadExpedicionId = c.CiudadExpedicionId,
                                  DepartamentoId = c.DepartamentoId,
                                  CanalId = c.CanalId,
                                  PaisId = c.PaisId,
                                  Email = c.Email,
                                  Jornada = c.Jornada,
                                  UsaDatos = c.UsaDatos,
                                  AplicaDpc = c.AplicaDpc,
                                  Procesado = c.Procesado,
                                  TipoClienteId = c.TipoClienteId,
                                  Telefono = c.Telefono,
                                  FechaSistema = c.FechaSistema,
                                  FechaInicioLista = c.FechaInicioLista,
                                  FechaFinLista = c.FechaFinLista,
                                  FechaInicioCanal = c.FechaInicioCanal,
                                  FechaFinCanal = c.FechaFinCanal,
                                  NoParticipaEvento = false,
                                  ParametrosEmpresariales = ParamsEmpresa.GetParams()
                              }).FirstOrDefault();

            if (newCliente.FechaNacimiento != null)
            {
                var a = (DateTime)(newCliente.FechaNacimiento);
                var vv = TimeZoneInfo.ConvertTime(a, TimeZoneInfo.Utc);
                newCliente.FechaNacimiento = new DateTime(vv.Ticks, DateTimeKind.Local);
            }

            return newCliente;
        }

        public ClientesNuevosDb GetClienteASubir(string noIdentificacion)
        {
            var clientePendiente = (from x in UnitOfWorkGlobal.ClientesNuevosRepository.GetQuerable()
                                    where
                                        x.NoIdentificacion == noIdentificacion
                                    select new ClientesNuevosDb
                                    {
                                        Id = x.Id,
                                        TipoDocumento = x.TipoDocumento,
                                        NoIdentificacion = x.NoIdentificacion,
                                        NombreCompleto = x.NombreCompleto,
                                        PrimerNombre = x.PrimerNombre,
                                        PrimerApellido = x.PrimerApellido,
                                        SegundoNombre = x.SegundoNombre,
                                        SegundoApellido = x.SegundoApellido,
                                        Direccion = x.Direccion,
                                        Telefono = x.Telefono,
                                        Email = x.Email,
                                        PaisId = x.PaisId,
                                        DepartamentoId = x.DepartamentoId,
                                        CiudadId = x.CiudadId,
                                        BarrioId = x.BarrioId,
                                        CiudadExpedicionId = x.CiudadExpedicionId,
                                        TipoPersonaId = x.TipoPersonaId,
                                        RegimenId = x.RegimenId,
                                        TipoContribuyenteId = x.TipoContribuyenteId,
                                        FechaNacimiento = x.FechaNacimiento,
                                        AplicaDpc = x.AplicaDpc,
                                        UsaDatos = x.UsaDatos,
                                        TipoClienteId = x.TipoClienteId,
                                        Alias = x.Alias,
                                        RutaId = x.RutaId,
                                        ListaId = null,
                                        CanalId = null,
                                        Jornada = x.Jornada,
                                        Procesado = x.Procesado,
                                        FechaInicioLista = null,
                                        FechaFinLista = null,
                                        FechaInicioCanal = null,
                                        FechaFinCanal = null,
                                        FechaSistema = DateTime.Now
                                    }).FirstOrDefault();

            if (clientePendiente.FechaNacimiento != null)
            {
                var a = (DateTime)(clientePendiente.FechaNacimiento);
                clientePendiente.FechaNacimiento = new DateTime(a.Ticks, DateTimeKind.Utc);
            }

            return clientePendiente;
        }

        public void UpdateClienteNuevo(ClientesNuevosDb cp)
        {
            cp.Procesado = true;
            UnitOfWorkGlobal.ClientesNuevosRepository.Update(cp);
        }

        public void UpdateClienteNuevo(string nId)
        {
            var c = UnitOfWorkGlobal.ClientesNuevosRepository.GetFirst(x => x.NoIdentificacion == nId);

            if (c == null) return;

            c.Procesado = true;
            UnitOfWorkGlobal.ClientesNuevosRepository.Update(c);
        }

        public async Task<bool> CheckCliente(string noIdentificacion)
        {
            return await Task.Run(() => VerificarCliente(noIdentificacion));
        }

        public bool VerificarCliente(string noIdentificacion)
        {
            var c = (from x in UnitOfWorkGlobal.ClienteRepository.GetQuerable()
                     where
                        x.NoIdentificacion == noIdentificacion
                     select x.NombreCompleto).FirstOrDefault();

            if (c != null) return true;

            var cn = (from x in UnitOfWorkGlobal.ClientesNuevosRepository.GetQuerable()
                      where
                         x.NoIdentificacion == noIdentificacion
                      select x.NombreCompleto).FirstOrDefault();

            return cn != null ? true : false;
        }

        public void DeleteCliente(string noIdentificacion)
        {
            var c = UnitOfWorkGlobal.ClienteRepository.GetFirst(x => x.NoIdentificacion == noIdentificacion);

            if (c == null)
                throw new ArgumentNullException("El cliente solicitado para eliminar<<<< no existe!");

            UnitOfWorkGlobal.ClienteRepository.Delete(c);
        }

        public async Task<ClienteMovil> GetClienteData(int? clienteId)
        {
            return await Task.Run(() => GetData(clienteId));
        }

        public ClienteMovil GetData(int? clienteId)
        {
            var cliente = (from c in UnitOfWorkGlobal.ClienteRepository.GetQuerable()
                           where
                             c.ClienteId == clienteId
                           select new ClienteMovil
                           {
                               NoIdentificacion = c.NoIdentificacion,
                               TipoDocumento = c.TipoDocumento,
                               NombreCompleto = c.NombreCompleto,
                               PrimerNombre = c.PrimerNombre,
                               PrimerApellido = c.PrimerApellido,
                               SegundoNombre = c.SegundoNombre,
                               SegundoApellido = c.SegundoApellido,
                               Direccion = c.Direccion,
                               TipoPersonaId = c.TipoPersonaId,
                               RegimenId = c.RegimenId,
                               TipoContribuyenteId = c.TipoContribuyenteId,
                               Alias = c.Alias,
                               RutaId = c.RutaId,
                               ListaId = c.ListaId,
                               FechaNacimiento = c.FechaNacimiento,
                               BarrioId = c.BarrioId,
                               CiudadId = c.CiudadId,
                               CiudadExpedicionId = c.CiudadExpedicionId,
                               DepartamentoId = c.DepartamentoId,
                               CanalId = c.CanalId,
                               PaisId = c.PaisId,
                               Email = c.Email,
                               Jornada = c.Jornada,
                               UsaDatos = c.UsaDatos,
                               AplicaDpc = c.AplicaDpc,
                               Procesado = c.Procesado,
                               TipoClienteId = c.TipoClienteId,
                               Telefono = c.Telefono,
                               FechaSistema = c.FechaSistema,
                               FechaInicioLista = c.FechaInicioLista,
                               FechaFinLista = c.FechaFinLista,
                               FechaInicioCanal = c.FechaInicioCanal,
                               FechaFinCanal = c.FechaFinCanal,
                               ParametrosEmpresariales = ParamsEmpresa.GetParams(),
                               NoParticipaEvento = c.NoParticipaEvento
                           }).FirstOrDefault();

            return cliente;
        }

        public void UpdateEstado(string idnumber)
        {
            var cliente = UnitOfWorkGlobal.ClientesNuevosRepository.GetFirst(x => x.NoIdentificacion == idnumber && !x.Procesado);

            if (cliente != null)
            {
                cliente.Procesado = true;
                UnitOfWorkGlobal.ClientesNuevosRepository.Update(cliente);
            }
        }
    }
}
