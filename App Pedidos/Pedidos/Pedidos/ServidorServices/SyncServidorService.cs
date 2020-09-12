using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PCLStorage;
using Pedidos.Helpers.CustomExceptions;
using Pedidos.Interface.Android;
using Pedidos.Interface.Portable.Parametrizar;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Model.AppModels.Enums;
using Pedidos.Model.AppModels.GenerarBd;
using Pedidos.Model.DBMovil;
using Pedidos.Sqlite;
using Pedidos.Tools;
using Xamarin.Forms;

namespace Pedidos.ServidorServices
{
    public class SyncServidorService
    {
        #region Constructor

        public SyncServidorService()
        {
            
            procesarLocalService = new RegistrosParaServidorLocalService();
            pedidoLocalService = new PedidoLocalService();
            cVisitadosLocalService = new ClientesVisitadosLocalService();
            clienteLocalService = new ClienteLocalService();
        }

        #endregion

        #region Variables 

        
        private RegistrosParaServidorLocalService procesarLocalService;
        private PedidoLocalService pedidoLocalService;
        private ClientesVisitadosLocalService cVisitadosLocalService;
        private ClienteLocalService clienteLocalService;

        #endregion

        public async Task GenerarBdServidor(VariablesDelEquipo v)
        {
            const string url = "WebApi/Vendedores/Sync/GenerarDb";
            await HttpService.PostAsync(url, v);
        }

        public async Task GetDb(string url, string fileName, IFolder folder)
        {
            await HttpService.DownloadFileAsync(url, fileName, folder);
        }

        //----------------------------------------  DESCARGAS  -------------------------------------
        public async Task<GlobalInfo> GetInfoEmpresa(short equipoId)
        {
            var url = $"WebApi/Vendedores/VendedorEmpresa/GetInfo/{equipoId}";
            var datos = await HttpService.GetAsync<GlobalInfo>(url);
            return datos;
        }

        public async Task GetClientesVendedor()
        {
            var pendientes = ArchivosPorSubir();

            if (pendientes.Any()) throw new EmptyListException("Hay registros pendientes por subir.");

            var url = $"WebApi/Vendedores/Sync/Clientes/{App.LocalData.IdVendedor}/{App.LocalData.SucursalId}";
            var datos = await HttpService.GetAsyncList<ClienteMovil>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.ClienteRepository.DeleteAll();

            if (datos.Any())
            {
                var clientesDb = datos.Select(x => new ClienteDb
                {
                    ClienteId = x.ClienteId ?? 0,
                    TipoDocumento = x.TipoDocumento,
                    NoIdentificacion = x.NoIdentificacion,
                    NombreCompleto = x.NombreCompleto,
                    PrimerNombre = x.PrimerNombre,
                    PrimerApellido = x.PrimerApellido,
                    Direccion = x.Direccion,
                    Telefono = x.Telefono,
                    Email = x.Email,
                    PaisId = x.PaisId,
                    DepartamentoId = x.DepartamentoId,
                    CiudadId = x.CiudadId,
                    BarrioId = x.BarrioId,
                    FechaNacimiento = x.FechaNacimiento,
                    TipoPersonaId = x.TipoPersonaId,
                    RegimenId = x.RegimenId,
                    TipoContribuyenteId = x.TipoContribuyenteId,
                    AplicaDpc = x.AplicaDpc,
                    UsaDatos = x.UsaDatos,
                    CanalId = x.CanalId,
                    FechaInicioCanal = x.FechaInicioCanal,
                    FechaFinCanal = x.FechaFinCanal,
                    ListaId = x.ListaId,
                    FechaInicioLista = x.FechaInicioLista,
                    FechaFinLista = x.FechaFinLista,
                    TipoClienteId = x.TipoClienteId,
                    Alias = x.Alias,
                    CiudadExpedicionId = x.CiudadExpedicionId,
                    FechaSistema = x.FechaSistema
                }).ToList();

                UnitOfWorkGlobal.ClienteRepository.InsertAll(clientesDb);
            }
        }

        //Descarga de Rutas y clientes por ruta
        public async Task GetRutasVendedor()
        {
            var url = $"WebApi/Vendedores/Sync/Rutas/{App.LocalData.IdVendedor}";
            var datos = await HttpService.GetAsyncList<RutaMovil>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.RutasRepository.DeleteAll();

            if (datos.Any())
            {
                var rutasDb = datos.Select(x => new RutaDb
                {
                    RutaId = x.RutaId,
                    Descripcion = x.Descripcion,
                    SucursalId = x.SucursalId,
                    ZonaId = x.ZonaId,
                    ZonaDescripcion = x.ZonaDescripcion,
                    Lunes = x.DiasRuta.Lunes,
                    Martes = x.DiasRuta.Martes,
                    Miercoles = x.DiasRuta.Miercoles,
                    Jueves = x.DiasRuta.Jueves,
                    Viernes = x.DiasRuta.Viernes,
                    Sabado = x.DiasRuta.Sabado,
                    Domingo = x.DiasRuta.Domingo,
                }).ToList();

                UnitOfWorkGlobal.RutasRepository.InsertAll(rutasDb);
            }
        }

        public async Task GetZonasVendedor()
        {
            var url = $"WebApi/Vendedores/Sync/Zonas/{App.LocalData.IdVendedor}";
            var datos = await HttpService.GetAsyncList<ZonaDb>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.ZonaRepository.DeleteAll();

            if (datos.Any())
            {
                var zonasDb = datos.Select(x => new ZonaDb
                {
                    Descripcion = x.Descripcion,
                    ZonaId = x.ZonaId
                }).ToList();

                UnitOfWorkGlobal.ZonaRepository.InsertAll(zonasDb);
            }
        }

        public async Task GetClientesRutasVendedor()
        {
            var url = $"WebApi/Vendedores/Sync/RutasClientes/{App.LocalData.IdVendedor}/{App.LocalData.SucursalId}";
            var datos = await HttpService.GetAsyncList<ClientesRutasMovil>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.ClientesRutasRepository.DeleteAll();

            if (datos.Any())
            {
                var clientesRutasDb = datos.Select(x => new ClientesRutasDb
                {
                    RutaId = x.RutaId,
                    ClienteId = x.ClienteId,
                    Orden = x.Orden
                }).ToList();

                UnitOfWorkGlobal.ClientesRutasRepository.InsertAll(clientesRutasDb);
            }

            //return datos;
        }

        public async Task GetAllRutas(IMensajeDeEspera msgEspera)
        {
            var pendientes = ArchivosPorSubir();

            if (pendientes.Any()) throw new EmptyListException("Hay registros pendientes por subir.");

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando Rutas...");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descargando rutas");
            });
            await GetRutasVendedor();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando Zonas...");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descargando zonas");
            });
            await GetZonasVendedor();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Asignando clientes en rutas...");
                //DependencyService.Get<IAndroidToast>().ShowToast("Asignando clientes en rutas");
            });
            await GetClientesRutasVendedor();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descarga Finalizada!");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descarga Finalizada");
            });
        }


        //Descarga de productos
        //Descargar Ivas
        public async Task GetIvas()
        {
            var url = $"WebApi/Vendedores/Sync/Ivas";
            var datos = await HttpService.GetAsyncList<IvaDb>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.IvaRepository.DeleteAll();

            if (datos.Any())
            {
                var ivasDb = datos.Select(x => new IvaDb
                {

                    IvaId = x.IvaId,
                    Estado = x.Estado,
                    Descripcion = x.Descripcion,
                    Valor = x.Valor,
                    Prefijo = x.Prefijo,
                    TipoIva = x.TipoIva
                }).ToList();

                UnitOfWorkGlobal.IvaRepository.InsertAll(ivasDb);
            }
        }

        public async Task GetProductosVendedor()
        {
            var url = $"WebApi/Vendedores/Sync/Productos/{App.LocalData.IdVendedor}/{App.LocalData.SucursalId}";
            var datos = await HttpService.GetAsyncList<ProductoMovil>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.ProductoRepository.DeleteAll();

            if (datos.Any())
            {
                var productosDb = datos.Select(x => new ProductoDb
                {
                    IdProducto = x.IdProducto,
                    DescripcionCorta = x.DescripcionCorta,
                    DescripcionLarga = x.DescripcionLarga,
                    IdFamilia1 = x.IdFamilia1,
                    IdFamilia2 = x.IdFamilia2,
                    IdFamilia3 = x.IdFamilia3,
                    IdFamilia4 = x.IdFamilia4,
                    IdFamilia5 = x.IdFamilia5,
                    CasaComercialId = x.CasaComercialId,
                    ProveedorId = x.ProveedorId,
                    MarcaId = x.MarcaId,
                    PrecioCosto = x.PrecioCosto,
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
                    Embalaje = x.Embalaje,
                    EsAlterno = x.EsAlterno,
                    EsAncheta = x.EsAncheta,
                    EsBolsa = x.EsBolsa,
                    EsCombo = x.EsCombo,
                    ImpoConsumo = x.ImpoConsumo,
                    Existencias = x.Existencias,
                    IvaCompraId = x.IvaCompraId,
                    IvaVentaId = x.IvaVentaId,
                    EsProduccion = x.EsProduccion,
                    NoManejaInventario = x.NoManejaInventario,
                    EsConcesion = x.EsConcesion,
                    EsServicio = x.EsServicio,
                    TieneSerial = x.TieneSerial,
                    ProductoWeb = x.ProductoWeb,
                    Interno = x.Interno,
                    VenderXPeso = x.VenderXPeso,
                    PerteneceAsociacion = x.PerteneceAsociacion,
                    VenderXFraccion = x.VenderXFraccion,
                    EsObsequio = x.EsObsequio,
                    TieneLote = x.TieneLote
                }).ToList();

                UnitOfWorkGlobal.ProductoRepository.InsertAll(productosDb);
            }
        }

        public async Task GetProductosAlternos()
        {
            var url = $"WebApi/Vendedores/Sync/ProductosAlternos";
            var datos = await HttpService.GetAsyncList<ProductoAlternoMovil>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.ProductoAlternoRepository.DeleteAll();

            if (datos.Any())
            {
                var productosDb = datos.Select(x => new ProductoAlternoDb
                {
                    ProductoId = x.ProductoId,
                    CodigoAlterno = x.CodigoAlterno,
                    ProductoAlternoId = x.ProductoAlternoId
                }).ToList();

                UnitOfWorkGlobal.ProductoAlternoRepository.InsertAll(productosDb);
            }
        }

        public async Task GetProductosPrecios()
        {
            var url = $"WebApi/Vendedores/Sync/ProductosPrecios/{App.LocalData.SucursalId}";
            var datos = await HttpService.GetAsyncList<ProductosPrecioDb>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.ProductosPrecioRepository.DeleteAll();

            if (datos.Any())
            {
                var productosPreciosDb = datos.Select(x => new ProductosPrecioDb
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

                UnitOfWorkGlobal.ProductosPrecioRepository.InsertAll(productosPreciosDb);
            }

            //return datos;
        }

        public async Task GetAllProductos(IMensajeDeEspera msgEspera)
        {
            var pendientes = ArchivosPorSubir();

            if (pendientes.Any()) throw new EmptyListException("Hay registros pendientes por subir.");

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando Productos...");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descargando Productos");
            });
            await GetIvas();
            await Task.Delay(1500);


            await GetProductosVendedor();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando Productos Alternos...");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descargando Productos Alternos");
            });
            await GetProductosAlternos();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando Precios de Productos...");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descargando Precios de Productos");
            });
            await GetProductosPrecios();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descarga Finalizada");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descarga Finalizada");
            });
        }


        //Descarga de Productos Combo
        public async Task GetProductosCombo()
        {
            var url = $"WebApi/Vendedores/Sync/ProductosCombo";
            var datos = await HttpService.GetAsyncList<ProductoConjuntoDb>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.ProductoConjuntoRepository.DeleteAll();

            if (datos.Any())
            {
                var productosDb = datos.Select(x => new ProductoConjuntoDb
                {
                    ProductoId = x.ProductoId,
                    TipoConjunto = x.TipoConjunto
                }).ToList();

                UnitOfWorkGlobal.ProductoConjuntoRepository.InsertAll(productosDb);
            }
        }

        public async Task GetProductosComboDetalle()
        {
            var url = $"WebApi/Vendedores/Sync/ProductosComboDetalle";
            var datos = await HttpService.GetAsyncList<ProductoConjuntoDetalleDb>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.ProductoConjuntoDetalleRepository.DeleteAll();

            if (datos.Any())
            {
                var productosDb = datos.Select(x => new ProductoConjuntoDetalleDb
                {
                    ProductoId = x.ProductoId,
                    Id = x.Id,
                    Cantidad = x.Cantidad,
                    ProductoConjuntoId = x.ProductoConjuntoId
                }).ToList();

                UnitOfWorkGlobal.ProductoConjuntoDetalleRepository.InsertAll(productosDb);
            }
        }

        public async Task GetProductosComboPrecios()
        {
            var url = $"WebApi/Vendedores/Sync/ProductosComboPrecios";
            var datos = await HttpService.GetAsyncList<ProductoConjuntoPreciosDb>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.ProductoConjuntoPreciosRepository.DeleteAll();

            if (datos.Any())
            {
                var productosDb = datos.Select(x => new ProductoConjuntoPreciosDb
                {
                    ProductoId = x.ProductoId,
                    Id = x.Id,
                    ProductoConjuntoId = x.ProductoConjuntoId,
                    SucursalId = x.SucursalId,
                    PrecioCosto = x.PrecioCosto,
                    PrecioVenta = x.PrecioVenta,
                    PrecioConjunto = x.PrecioConjunto
                }).ToList();

                UnitOfWorkGlobal.ProductoConjuntoPreciosRepository.InsertAll(productosDb);
            }
        }

        public async Task GetAllProductosCombo(IMensajeDeEspera msgEspera)
        {
            var pendientes = ArchivosPorSubir();

            if (pendientes.Any()) throw new EmptyListException("Hay registros pendientes por subir.");

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando información de Combos...");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descargando Información de combos");
            });
            await GetProductosCombo();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando detalle de Combos...");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descargando detalle de combos.");
            });
            await GetProductosComboDetalle();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando precios de combos...");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descargando precios de combos.");
            });
            await GetProductosComboPrecios();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descarga Finalizada!");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descarga Finalizada");
            });
        }



        //Descargar ciudades
        public async Task GetCiudades()
        {
            var url = $"WebApi/Vendedores/Sync/Ciudades";
            var datos = await HttpService.GetAsyncList<CiudadMovil>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.CiudadRepository.DeleteAll();

            if (datos.Any())
            {
                var ciudadesDb = datos.Select(x => new CiudadDb
                {
                    CiudadId = x.CiudadId,
                    Descripcion = x.Descripcion,
                    DepartamentoId = x.DepartamentoId
                }).ToList();

                UnitOfWorkGlobal.CiudadRepository.InsertAll(ciudadesDb);
            }
        }

        //Descargar ciudades
        public async Task GetTDocumentos()
        {
            var url = $"WebApi/Vendedores/Sync/TiposDocumentos";
            var datos = await HttpService.GetAsyncList<TipoDocumentoMovil>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.TipoDocumentoRepository.DeleteAll();

            if (datos.Any())
            {
                var tDocumentosDb = datos.Select(x => new TipoDocumentoDb
                {
                    TipoDocumentoId = x.TipoDocumentoId,
                    Descripcion = x.Descripcion,
                }).ToList();

                UnitOfWorkGlobal.TipoDocumentoRepository.InsertAll(tDocumentosDb);
            }
        }

        //Descargar departamentos
        public async Task GetDepartamentos()
        {
            var url = $"WebApi/Vendedores/Sync/Departamentos";
            var datos = await HttpService.GetAsyncList<DepartamentoMovil>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.DepartamentoRepository.DeleteAll();

            if (datos.Any())
            {
                var dptosDb = datos.Select(x => new DepartamentoDb
                {
                    PaisId = x.PaisId,
                    Descripcion = x.Descripcion,
                    DepartamentoId = x.DepartamentoId
                }).ToList();

                UnitOfWorkGlobal.DepartamentoRepository.InsertAll(dptosDb);
            }
        }

        //Descargar barrios
        public async Task GetBarrios()
        {
            var url = $"WebApi/Vendedores/Sync/Barrios";
            var datos = await HttpService.GetAsyncList<BarrioMovil>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.BarrioRepository.DeleteAll();

            if (datos.Any())
            {
                var barriosDb = datos.Select(x => new BarrioDb
                {
                    BarrioId = x.BarrioId,
                    Descripcion = x.Descripcion,
                    CiudadId = x.CiudadId
                }).ToList();

                UnitOfWorkGlobal.BarrioRepository.InsertAll(barriosDb);
            }
        }

        //Descargar motivos
        public async Task GetMotivos()
        {
            var url = $"WebApi/Vendedores/Sync/Motivos";
            var datos = await HttpService.GetAsyncList<MotivoMovil>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.MotivoRepository.DeleteAll();

            if (datos.Any())
            {
                var motivosDb = datos.Select(x => new MotivoDb
                {
                    MotivoId = x.MotivoId,
                    Descripcion = x.Descripcion,
                    Estado = x.Estado
                }).ToList();

                UnitOfWorkGlobal.MotivoRepository.InsertAll(motivosDb);
            }
        }

        public async Task GetRegimenes()
        {
            var url = $"WebApi/Vendedores/Sync/Regimenes";
            var datos = await HttpService.GetAsyncList<RegimenMovil>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.RegimenRepository.DeleteAll();

            if (datos.Any())
            {
                var regimenesDb = datos.Select(x => new RegimenDb
                {
                    RegimenId = x.RegimenId,
                    Descripcion = x.Descripcion
                }).ToList();

                UnitOfWorkGlobal.RegimenRepository.InsertAll(regimenesDb);
            }
        }

        public async Task GetTContribuytentes()
        {
            var url = $"WebApi/Vendedores/Sync/TiposContribuyentes";
            var datos = await HttpService.GetAsyncList<ContribuyenteMovil>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.TipoContribuyenteRepository.DeleteAll();

            if (datos.Any())
            {
                var tContribuyenteDb = datos.Select(x => new TipoContribuyenteDb
                {
                    TipoContribuyenteId = x.TipoContribuyenteId,
                    Descripcion = x.Descripcion,
                    RegimenId = x.RegimenId
                }).ToList();

                UnitOfWorkGlobal.TipoContribuyenteRepository.InsertAll(tContribuyenteDb);
            }
        }

        //Sincronizar informacion de ubicacion y motivos
        public async Task GetData(IMensajeDeEspera msgEspera)
        {
            var pendientes = ArchivosPorSubir();

            if (pendientes.Any()) throw new EmptyListException("Hay registros pendientes por subir.");

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando tipos de documentos...");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descargando Tipos de Documentos");
            });
            await GetTDocumentos();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando departamentos...");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descargando Departamentos");
            });
            await GetDepartamentos();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando ciudades...");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descargando Ciudades.");
            });
            await GetCiudades();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando barrios...");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descargando Barrios.");
            });
            await GetBarrios();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando motivos...");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descargando Motivos.");
            });
            await GetMotivos();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando regimenes...");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descargando Regimenes.");
            });
            await GetRegimenes();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando tipos de contribuyente...");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descargando Tipos de Contribuyente.");
            });
            await GetTContribuytentes();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descarga Finalizada!");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descarga Finalizada");
            });
        }


        //Descargar Canales
        public async Task GetCanales()
        {
            var url = $"WebApi/Vendedores/Sync/Canales";
            var datos = await HttpService.GetAsyncList<CanalMovil>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.CanalPreciosRepository.DeleteAll();

            if (datos.Any())
            {
                var canalesDb = datos.Select(x => new CanalDb
                {
                    CanalId = x.CanalId,
                    Descripcion = x.Descripcion,
                    Valor = x.Valor,
                    Tipo = x.Tipo,
                    Redondeo = x.Redondeo,
                    EntregaPuntos = x.EntregaPuntos
                }).ToList();

                UnitOfWorkGlobal.CanalPreciosRepository.InsertAll(canalesDb);
            }
        }

        //Descargar CanalesExcluir
        public async Task GetCanalesExcluir()
        {
            var url = $"WebApi/Vendedores/Sync/CanalesExcluir";
            var datos = await HttpService.GetAsyncList<ExcluirCanalMovil>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.ExcluirCanalRepository.DeleteAll();

            if (datos.Any())
            {
                var canalesDb = datos.Select(x => new ExcluirCanalDb
                {
                    CanalId = x.CanalId,
                    CategoriaId = x.CategoriaId,
                    CategoriaCanal = x.CategoriaCanal
                }).ToList();

                UnitOfWorkGlobal.ExcluirCanalRepository.InsertAll(canalesDb);
            }
        }

        //Descargar Lista de precios
        public async Task GetListaPrecios()
        {
            var url = $"WebApi/Vendedores/Sync/ListaPrecios/{App.LocalData.SucursalId}";
            var datos = await HttpService.GetAsyncList<ListaPreciosMovil>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.ListaPreciosRepository.DeleteAll();

            if (datos.Any())
            {
                var listasDb = datos.Select(x => new ListaPreciosDb
                {
                    ListaId = x.ListaId,
                    Descripcion = x.Descripcion,
                    ImprimirSinIva = x.ImprimirSinIva,
                    LimitarLista = x.LimitarLista,
                    SucursalId = x.SucursalId
                }).ToList();

                UnitOfWorkGlobal.ListaPreciosRepository.InsertAll(listasDb);
            }
        }

        //Descargar Lista de precios detalle
        public async Task GetListaPreciosDetalle()
        {
            var url = $"WebApi/Vendedores/Sync/ListaPreciosDetalle/{App.LocalData.SucursalId}";
            var datos = await HttpService.GetAsyncList<ListaPreciosDetalleMovil>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.ListaPreciosDetalleRepository.DeleteAll();

            if (datos.Any())
            {
                var listasDetalleDb = datos.Select(x => new ListaPreciosDetalleDb
                {
                    ListaId = x.ListaId,
                    Descripcion = x.Descripcion,
                    ProductoId = x.ProductoId,
                    PrecioLista = x.PrecioLista
                }).ToList();

                UnitOfWorkGlobal.ListaPreciosDetalleRepository.InsertAll(listasDetalleDb);
            }
        }

        //Descargar Lista de eventos
        public async Task GetEventos()
        {
            var url = $"WebApi/Vendedores/Sync/Eventos/{App.LocalData.SucursalId}";
            var datos = await HttpService.GetAsyncList<EventoDb>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.EventoRepository.DeleteAll();

            if (datos.Any())
            {
                var eventosDb = datos.Select(x => new EventoDb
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

                UnitOfWorkGlobal.EventoRepository.InsertAll(eventosDb);
            }
        }

        //Descargar Lista de eventos detalle
        public async Task GetEventosDetalle()
        {
            var url = $"WebApi/Vendedores/Sync/EventosDetalle/{App.LocalData.SucursalId}";
            var datos = await HttpService.GetAsyncList<EventoDetalleDb>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.EventoDetalleRepository.DeleteAll();

            if (datos.Any())
            {
                var eventosDetalleDb = datos.Select(x => new EventoDetalleDb
                {
                    EventoId = x.EventoId,
                    ProductoId = x.ProductoId,
                    CodigoAlterno = x.CodigoAlterno,
                    Fecha = x.Fecha,
                    Descuento = x.Descuento,
                    DescuentoAdicional = x.DescuentoAdicional,
                    DescuentoTotal = x.DescuentoTotal,
                    Margen = x.Margen,
                    PrecioEvento = x.PrecioEvento,
                    TipoLiquidacionId = x.TipoLiquidacionId
                }).ToList();

                UnitOfWorkGlobal.EventoDetalleRepository.InsertAll(eventosDetalleDb);
            }
        }

        public async Task GetInformacionVentas(IMensajeDeEspera msgEspera)
        {
            var pendientes = ArchivosPorSubir();

            if (pendientes.Any()) throw new EmptyListException("Hay registros pendientes por subir.");

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando listas de precios...");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descargando información de Listas de precios.");
            });
            await GetListaPrecios();
            await Task.Delay(1500);
            await GetListaPreciosDetalle();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando canales...");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descargando información de Canales.");
            });
            await GetCanales();
            await Task.Delay(1500);
            await GetCanalesExcluir();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando eventos...");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descargando información de Eventos.");
            });
            await GetEventos();
            await Task.Delay(1500);
            await GetEventosDetalle();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descarga Finalizada!");
                //DependencyService.Get<IAndroidToast>().ShowToast("Descarga Finalizada");
            });
        }

        public async Task GetAllInfo(IMensajeDeEspera msgEspera)
        {
            var pendientes = ArchivosPorSubir();

            if (pendientes.Any()) throw new EmptyListException("Hay registros pendientes por subir.");

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando Clientes...");
            });
            await GetClientesVendedor();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando Rutas...");
            });
            await GetRutasVendedor();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando Zonas...");
            });
            await GetZonasVendedor();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Asignando clientes en rutas...");
            });
            await GetClientesRutasVendedor();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando Productos...");
            });
            await GetIvas();
            await Task.Delay(1500);

            await GetProductosVendedor();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando Productos Alternos...");
            });
            await GetProductosAlternos();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando Precios de Productos...");
            });
            await GetProductosPrecios();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando información de combos...");
            });
            await GetProductosCombo();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando detalle de combos...");
            });
            await GetProductosComboDetalle();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando precios de combos...");
            });
            await GetProductosComboPrecios();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando tipos de documentos...");
            });
            await GetTDocumentos();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando departamentos...");
            });
            await GetDepartamentos();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando ciudades...");
            });
            await GetCiudades();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando barrios...");
            });
            await GetBarrios();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando motivos...");
            });
            await GetMotivos();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando regimenes...");
            });
            await GetRegimenes();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando tipos de contribuyente...");
            });
            await GetTContribuytentes();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando listas de precios...");
            });
            await GetListaPrecios();
            await Task.Delay(1500);
            await GetListaPreciosDetalle();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando canales...");
            });
            await GetCanales();
            await Task.Delay(1500);
            await GetCanalesExcluir();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descargando eventos...");
            });
            await GetEventos();
            await Task.Delay(1500);
            await GetEventosDetalle();
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Descarga Finalizada!");
            });
        }

        //Subir un cliente
        public async Task SubirCliente(ClienteMovil cliente)
        {
            var url = $"WebApi/Vendedores/Nuevo/ClienteMovil/{App.LocalData.IdVendedor}/{cliente.RutaId}/{App.LocalData.IdEquipo}";
            await HttpService.PostAsync(url, cliente);
        }

        //Subir pedido
        public async Task SubirPedido(PedidoMovil pedido)
        {
            var url = $"WebApi/Vendedores/Nuevo/Pedido/{false}";
            await HttpService.PostAsync(url, pedido);
        }

        //Subir cliente visitado sin pedidos
        public async Task SubirClientesSaltados(ClientesVisitadosMovil noVisitado)
        {
            var url = $"WebApi/Vendedores/SubirDatos/ClienteNoVisitado";
            await HttpService.PostListAsync(url, noVisitado);
        }

        public async Task SubirInformacionServidor(IMensajeDeEspera msgEspera)
        {
            var registrosPendientes = ArchivosPorSubir();
            var porSubir = registrosPendientes.Count();

            if (!registrosPendientes.Any()) throw new EmptyListException("No hay registros pendientes por subir.");

            foreach (var pendiente in registrosPendientes)
            {
                switch (pendiente.TipoSubida)
                {
                    case TipoSubida.Pedido:

                        msgEspera.SetMensajeEspera("Subiendo pedido.");

                        await UploadPedido(pendiente);

                        break;

                    case TipoSubida.Cliente:

                        msgEspera.SetMensajeEspera("Subiendo cliente.");
                        
                        await UploadCliente(pendiente);

                        break;

                    case TipoSubida.ClienteVisitado:
                        break;

                    case TipoSubida.Saltado:

                        await UploadSaltado(pendiente);

                        break;
                }
            }

        }

        private async Task UploadPedido(RegistrosParaServidor registro)
        {
            UnitOfWorkGlobal.InitTransaction();

            await ActualizarRegistros(registro);
            await GetPedidoASubir(registro.NoRegistro);

            UnitOfWorkGlobal.EndTransaction();
        }

        private async Task UploadCliente(RegistrosParaServidor registro)
        {
            UnitOfWorkGlobal.InitTransaction();

            await ActualizarRegistros(registro);
            await GetClienteASubir(registro.NoRegistro);

            UnitOfWorkGlobal.EndTransaction();
        }

        private async Task UploadSaltado(RegistrosParaServidor registro)
        {
            UnitOfWorkGlobal.InitTransaction();

            await ActualizarRegistros(registro);
            await GetClienteVisitadoASubir(registro.NoRegistro);

            UnitOfWorkGlobal.EndTransaction();
        }

        private async Task ActualizarRegistros(RegistrosParaServidor registro)
        {
            await procesarLocalService.UpdateRecord(registro.Id);

            switch (registro.TipoSubida)
            {
                case TipoSubida.Pedido:

                    pedidoLocalService.UpdateEstadoPedido(registro.NoRegistro);
                    break;

                case TipoSubida.Cliente:

                    clienteLocalService.UpdateClienteNuevo(registro.NoRegistro);
                    break;

                case TipoSubida.ClienteVisitado:
                    break;

                case TipoSubida.Saltado:

                    var idClienteSaltado = Convert.ToInt32(registro.NoRegistro);
                    await cVisitadosLocalService.UpdateVisitado(idClienteSaltado);
                    break;

                default:
                    break;
            }
        }

        private List<RegistrosParaServidor> ArchivosPorSubir()
        {
            var registrosPendientes = (from x in UnitOfWorkGlobal.RegistrosParaServidorRepository.GetQuerable()
                                       where
                                            !x.Procesado
                                       select new RegistrosParaServidor
                                       {
                                           Id = x.Id,
                                           Procesado = x.Procesado,
                                           TipoSubida = x.TipoSubida,
                                           NoRegistro = x.NoRegistro,
                                           FechaRegistro = x.FechaRegistro
                                       }).OrderBy(y => y.Id).ToList();

            return registrosPendientes;
        }

        public async Task GetPedidoASubir(string pedidoId)
        {
            var visitado = UnitOfWorkGlobal.ClientesVisitadosRepository.GetQuerable()
                                     .Where(x => x.IdPedido == pedidoId && !x.SubidoAServidor)
                                     .Select(xa => xa).FirstOrDefault();

            var v = visitado != null ? EntityConverterMovil.VisitadosDbToVisitadosMovil(visitado) : null;

            var registro = (from p in UnitOfWorkGlobal.PedidoRepository.GetQuerable()
                            where p.PedidoId == pedidoId
                            select new PedidoMovil
                            {
                                PedidoId = p.PedidoId,
                                RutaId = p.RutaId,
                                IdCliente = p.IdCliente,
                                MotivoId = p.MotivoId,
                                Observacion = p.Observacion,
                                FechaPedido = p.FechaPedido,
                                UsuarioId = p.UsuarioId,
                                BodegaId = p.BodegaId,
                                CentroDeCostoId = p.CentroDeCostoId,
                                EmpresaId = p.EmpresaId,
                                IdEquipo = p.IdEquipo,
                                NombreCliente = p.NombreCliente,
                                TotalIva = p.TotalIva,
                                TotalUtilidad = p.TotalUtilidad,
                                TotalPedido = p.TotalPedido,
                                NoIdentificacionCliente = p.NoIdentificacionCliente,
                                VendedorId = App.LocalData.IdVendedor,
                                ParamsEmpresa = ParamsEmpresa.GetParams(),
                                Consecutivo = p.Consecutivo,
                                PedidoDetalle = UnitOfWorkGlobal.PedidoDetalleRepository.GetQuerable().Where(x => x.PedidoId == p.PedidoId)
                                                 .Select(y => new PedidoDetalleMovil
                                                 {
                                                     PedidoId = y.PedidoId,
                                                     IdProducto = y.IdProducto,
                                                     PedidoDetalleId = y.PedidoDetalleId,
                                                     Descripcion = y.Descripcion,
                                                     Cantidad = y.Cantidad,
                                                     Precio = y.Precio,
                                                     Total = y.Total,
                                                     EsCombo = y.EsCombo,
                                                     UsuarioId = y.UsuarioId,
                                                     VendedorId = y.VendedorId,
                                                     EquipoId = y.EquipoId,
                                                     CanalId = y.CanalId,
                                                     ListaId = y.ListaId,
                                                     EventoId = y.EventoId,
                                                     PrecioVenta = y.PrecioVenta,
                                                     CodigoAlterno = y.CodigoAlterno,
                                                     PrecioCosto = y.PrecioCosto,
                                                     PrecioCostoPromedio = y.PrecioCostoPromedio,
                                                     DescuentoProducto = y.DescuentoProducto,
                                                     CantidadDpc = y.CantidadDpc,
                                                     AplicaPuntos = y.AplicaPuntos,
                                                     DescripcionCorta = y.DescripcionCorta,
                                                     Df1 = y.Df1,
                                                     Df2 = y.Df2,
                                                     Df3 = y.Df3,
                                                     Df4 = y.Df4,
                                                     Df5 = y.Df5,
                                                     Dc1 = y.Dc1,
                                                     Dc2 = y.Dc2,
                                                     Dc3 = y.Dc3,
                                                     Dc4 = y.Dc4,
                                                     Dc5 = y.Dc5,
                                                     MargenVenta = y.MargenVenta,
                                                     MargenProducto = y.MargenProducto,
                                                     MargenLiquidacion = y.MargenLiquidacion,
                                                     ImpoConsumo = y.ImpoConsumo,
                                                     PrefijoIvaCompra = y.PrefijoIvaCompra,
                                                     ValorIvaCompra = y.ValorIvaCompra,
                                                     ValorIvaVenta = y.ValorIvaVenta,
                                                     PrefijoIvaVenta = y.PrefijoIvaVenta,
                                                     IvaVentaId = y.IvaVentaId,
                                                     IvaCompraId = y.IvaCompraId,
                                                     PrecioPublicoReal = y.PrecioPublicoReal,
                                                     ProductosCombo = y.EsCombo ? UnitOfWorkGlobal.PedidoComboRepository.GetQuerable().Where(z => z.NoPedido == y.PedidoId && z.ProductoId == y.IdProducto)
                                                                                  .Select(c => new PedidoComboDb
                                                                                  {
                                                                                      Id = c.Id,
                                                                                      NoPedido = c.NoPedido,
                                                                                      ProductoId = c.ProductoId,
                                                                                      ProductoComboId = c.ProductoComboId,
                                                                                      ValorIvaVenta = c.ValorIvaVenta,
                                                                                      ValorIvaCompra = c.ValorIvaCompra,
                                                                                      PrefijoIvaVenta = c.PrefijoIvaVenta,
                                                                                      PrefijoIvaCompra = c.PrefijoIvaCompra,
                                                                                      PrecioCosto = c.PrecioCosto,
                                                                                      PrecioCostoPromedio = c.PrecioCostoPromedio,
                                                                                      PrecioPublico = c.PrecioPublico,
                                                                                      Cantidad = c.Cantidad
                                                                                  }).ToList()
                                                                      : new List<PedidoComboDb>()
                                                 }).ToList(),
                                Visitado = v
                            }).FirstOrDefault();

            if (registro == null) throw new Exception("Hubo un error buscando el pedido, contacte con el administrador del sistema.");
            
            await cVisitadosLocalService.UpdateVisitado(v.Id);
            await SubirPedido(registro);
        }

        private async Task GetClienteASubir(string noIdentificacion)
        {
            var clientePendiente = (from x in UnitOfWorkGlobal.ClientesNuevosRepository.GetQuerable()
                                    where x.NoIdentificacion == noIdentificacion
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
                                        FechaSistema = DateTime.Now.Date
                                    }).FirstOrDefault();

            if (clientePendiente == null) throw new Exception("Hubo un error buscando el cliente, contacte con el administrador del sistema.");

            var clienteMovil = EntityConverterMovil.ClienteNuevoToClienteMovil(clientePendiente);

            await SubirCliente(clienteMovil);
        }

        private async Task GetClienteVisitadoASubir(string id)
        {
            var Idvisitado = Convert.ToInt32(id);

            var cNoVisitado = (from x in UnitOfWorkGlobal.ClientesVisitadosRepository.GetQuerable()
                               where x.Id == Idvisitado
                               select new ClientesVisitadosMovil
                               {
                                   Id = x.Id,
                                   IdVendedor = x.IdVendedor,
                                   IdCliente = x.IdCliente,
                                   Observacion = x.Observacion,
                                   FechaVisita = x.FechaVisita,
                                   IdRuta = x.IdRuta,
                                   IdMotivo = x.IdMotivo,
                                   IdPedido = x.IdPedido,
                                   SubidoAServidor = x.SubidoAServidor,
                                   NoIdentificacionCliente = x.NoIdentificacionCliente
                               }).FirstOrDefault();

            if (cNoVisitado == null) throw new Exception("Hubo un error buscando el registro de visita, contacte con el administrador del sistema.");

            await SubirClientesSaltados(cNoVisitado);
        }

        #region Sincronizacion de cambios

        //Baja los cambios relacionado a los clientes

        /// <summary>
        /// Descarga los cambios de los clientes desde el servidor en intervalos especificados.
        /// </summary>
        /// <param name="intervalo">El numero de registros que se descargará por cada ciclo.</param>
        /// <returns></returns>
        public async Task SincronizarCambiosClientes(int intervalo)
        {
            //var url = $"WebApi/Vendedores/Sync/CambiosCliente/{App.LocalData.IdEquipo}/{App.LocalData.SucursalId}";
            //var datos = await HttpService.GetAsyncList<ClienteMovil>(url);

            //if (!datos.Any()) return;
            //await UpdateClientes(datos);

            await Task.Run(async () =>
            {
                do
                {
                    var url = $"WebApi/Vendedores/Sync/CambiosCliente/{App.LocalData.IdEquipo}/{App.LocalData.SucursalId}/{intervalo}";
                    var datos = await HttpService.GetAsyncList<ClienteMovil>(url);

                    if (datos == null || datos.Count == 0) break;
                    await UpdateClientes(datos);

                } while (true);
            });
        }

        //Baja los cambios relacionado a los productos

        /// <summary>
        /// Descarga los cambios de los productos desde el servidor en intervalos especificados.
        /// </summary>
        /// <param name="intervalo">El numero de registros que se descargará por cada ciclo.</param>
        /// <returns></returns>
        public async Task SincronizarCambiosProductos(int intervalo)
        {
            await Task.Run(async () =>
            {
                do
                {
                    var url = $"WebApi/Vendedores/Sync/CambiosProductos/{App.LocalData.IdEquipo}/{App.LocalData.SucursalId}/{intervalo}";
                    var datos = await HttpService.GetAsyncList<ProductoMovil>(url);

                    if (datos == null || datos.Count == 0) break;
                    await UpdateProductos(datos);
                } while (true);
            });
        }

        //Baja los cambios generales para los datos de uso de la app
        public async Task SincronizarCambiosGenerales()
        {
            var url = $"WebApi/Vendedores/Sync/CambiosGenerales/{App.LocalData.IdEquipo}";
            var datos = await HttpService.GetAsyncList<int>(url);

            if (!datos.Any()) return;

            foreach (var d in datos)
            {
                switch (d)
                {
                    case (int)TipoTabla.Personas:
                        await UpdateDatosClientes();
                        break;

                    case (int)TipoTabla.Contabilidad:
                        await UpdateCambiosContables();
                        break;
                }
            }
        }

        //Baja los cambios de las listas
        public async Task SincronizarCambiosListas(int intervalo)
        {
            //var url = $"WebApi/Vendedores/Sync/CambiosListas/{App.LocalData.IdEquipo}/{App.LocalData.SucursalId}";
            //var datos = await HttpService.GetAsyncList<ListaPreciosMovil>(url);

            //if (!datos.Any()) return;
            //await UpdateListas(datos);

            await Task.Run(async () =>
            {
                do
                {
                    var url = $"WebApi/Vendedores/Sync/CambiosListas/{App.LocalData.IdEquipo}/{App.LocalData.SucursalId}/{intervalo}";
                    var datos = await HttpService.GetAsyncList<ListaPreciosMovil>(url);

                    if (datos == null || datos.Count == 0) break;
                    await UpdateListas(datos);
                } while (true);
            });
        }

        //Baja los cambios de los detalles las listas
        public async Task SincronizarCambiosListasDetalles(int intervalo)
        {
            //var url = $"WebApi/Vendedores/Sync/CambiosListasDetalles/{App.LocalData.IdEquipo}/{App.LocalData.SucursalId}";
            //var datos = await HttpService.GetAsyncList<ListaPreciosDetalleMovil>(url);

            //if (!datos.Any()) return;
            //await UpdateListasDetalle(datos);

            await Task.Run(async () =>
            {
                do
                {
                    var url = $"WebApi/Vendedores/Sync/CambiosListasDetalles/{App.LocalData.IdEquipo}/{App.LocalData.SucursalId}/{intervalo}";
                    var datos = await HttpService.GetAsyncList<ListaPreciosDetalleMovil>(url);

                    if (datos == null || datos.Count == 0) break;
                    await UpdateListasDetalle(datos);
                } while (true);
            });
        }

        public async Task SincronizarCambiosEventos(int intervalo)
        {
            //var url = $"WebApi/Vendedores/Sync/CambiosEventos/{App.LocalData.IdEquipo}/{App.LocalData.SucursalId}";
            //var datos = await HttpService.GetAsyncList<EventoDb>(url);

            //if (!datos.Any()) return;
            //await UpdateEventos(datos);

            await Task.Run(async () =>
            {
                do
                {
                    var url = $"WebApi/Vendedores/Sync/CambiosEventos/{App.LocalData.IdEquipo}/{App.LocalData.SucursalId}/{intervalo}";
                    var datos = await HttpService.GetAsyncList<EventoDb>(url);

                    if (datos == null || datos.Count == 0) break;
                    await UpdateEventos(datos);
                } while (true);
            });
        }

        //Baja los cambios de los detalles los eventos
        public async Task SincronizarCambiosEventosDetalles(int intervalo)
        {
            //var url = $"WebApi/Vendedores/Sync/CambiosEventosDetalles/{App.LocalData.IdEquipo}/{App.LocalData.SucursalId}";
            //var datos = await HttpService.GetAsyncList<EventoDetalleDb>(url);

            //if (!datos.Any()) return;
            //await UpdateEventosDetalle(datos);

            await Task.Run(async () =>
            {
                do
                {
                    var url = $"WebApi/Vendedores/Sync/CambiosEventosDetalles/{App.LocalData.IdEquipo}/{App.LocalData.SucursalId}/{intervalo}";
                    var datos = await HttpService.GetAsyncList<EventoDetalleDb>(url);

                    if (datos == null || datos.Count == 0) break;
                    await UpdateEventosDetalle(datos);
                } while (true);
            });
        }

        //Cambios tipo empresa - pendiente por asignar
        public async Task UpdateParametrosEquipo()
        {
            var url = $"WebApi/Vendedores/Sync/Cambios/ParametrosEquipo/{App.LocalData.IdEquipo}";
            var datos = await HttpService.GetAsync<ParametrizarCajaMovil>(url);

            if (datos == null) return;

            UnitOfWorkGlobal.PCajaRepository.Delete(x => x.EquipoId == App.LocalData.IdEquipo);

            var pCajaNuevo = new ParametrizarCajaDb
            {
                EquipoId = datos.EquipoId,
                SucursalId = datos.SucursalId,
                EmpresaId = datos.EmpresaId,
                BodegaId = datos.BodegaId,
                CentroDeCostoId = datos.BodegaId
            };

            UnitOfWorkGlobal.PCajaRepository.Insert(pCajaNuevo);
        }

        public async Task UpdateCambiosContables()
        {
            await GetIvas();
            await GetTContribuytentes();
            await GetRegimenes();
            await GetMotivos();
        }

        public async Task UpdateDatosClientes()
        {
            await GetTDocumentos();
            await GetCiudades();
            await GetDepartamentos();
            await GetBarrios();
        }

        //Actualiza los registros de los clientes de la base de datos local
        public async Task UpdateClientes(List<ClienteMovil> clientes)
        {
            await Task.Run(() =>
            {
                foreach (var c in clientes)
                {
                    var cliente = UnitOfWorkGlobal.ClienteRepository.Get(x => x.ClienteId == c.ClienteId);

                    if (cliente != null) UnitOfWorkGlobal.ClienteRepository.Delete(x => x.ClienteId == c.ClienteId);

                    var clienteActualizado = new ClienteDb
                    {
                        ClienteId = c.ClienteId ?? 0,
                        TipoDocumento = c.TipoDocumento,
                        NoIdentificacion = c.NoIdentificacion,
                        NombreCompleto = c.NombreCompleto,
                        PrimerNombre = c.PrimerNombre,
                        PrimerApellido = c.PrimerApellido,
                        Direccion = c.Direccion,
                        Telefono = c.Telefono,
                        Email = c.Email,
                        PaisId = c.PaisId,
                        DepartamentoId = c.DepartamentoId,
                        CiudadId = c.CiudadId,
                        BarrioId = c.BarrioId,
                        FechaNacimiento = c.FechaNacimiento,
                        TipoPersonaId = c.TipoPersonaId,
                        RegimenId = c.RegimenId,
                        TipoContribuyenteId = c.TipoContribuyenteId,
                        AplicaDpc = c.AplicaDpc,
                        UsaDatos = c.UsaDatos,
                        CanalId = c.CanalId,
                        FechaInicioCanal = c.FechaInicioCanal,
                        FechaFinCanal = c.FechaFinCanal,
                        ListaId = c.ListaId,
                        FechaInicioLista = c.FechaInicioLista,
                        FechaFinLista = c.FechaFinLista,
                        TipoClienteId = c.TipoClienteId,
                        Alias = c.Alias,
                        CiudadExpedicionId = c.CiudadExpedicionId,
                        FechaSistema = c.FechaSistema,
                        RutaId = c.RutaId
                    };

                    UnitOfWorkGlobal.ClienteRepository.Insert(clienteActualizado);
                }
            });
        }

        //Actualiza los registros de los productos de la base de datos local
        public async Task UpdateProductos(List<ProductoMovil> productos)
        {
            await Task.Run(() =>
            {
                foreach (var p in productos)
                {
                    var producto = UnitOfWorkGlobal.ProductoRepository.Get(x => x.IdProducto == p.IdProducto);

                    if (producto != null) UnitOfWorkGlobal.ProductoRepository.Delete(x => x.IdProducto == p.IdProducto);

                    var productoActualizado = new ProductoDb
                    {
                        IdProducto = p.IdProducto,
                        DescripcionCorta = p.DescripcionCorta,
                        DescripcionLarga = p.DescripcionLarga,
                        IdFamilia1 = p.IdFamilia1,
                        IdFamilia2 = p.IdFamilia2,
                        IdFamilia3 = p.IdFamilia3,
                        IdFamilia4 = p.IdFamilia4,
                        IdFamilia5 = p.IdFamilia5,
                        CasaComercialId = p.CasaComercialId,
                        ProveedorId = p.ProveedorId,
                        MarcaId = p.MarcaId,
                        PrecioCosto = p.PrecioCosto,
                        PrecioPublico1 = p.PrecioPublico1,
                        PrecioPublico2 = p.PrecioPublico2,
                        PrecioPublico3 = p.PrecioPublico3,
                        PrecioPublico4 = p.PrecioPublico4,
                        Cantidad1 = p.Cantidad1,
                        Cantidad2 = p.Cantidad2,
                        Cantidad3 = p.Cantidad3,
                        Cantidad4 = p.Cantidad4,
                        Utilidad1 = p.Utilidad1,
                        Utilidad2 = p.Utilidad2,
                        Utilidad3 = p.Utilidad3,
                        Utilidad4 = p.Utilidad4,
                        Dc1 = p.Dc1,
                        Dc2 = p.Dc2,
                        Dc3 = p.Dc3,
                        Dc4 = p.Dc4,
                        Dc5 = p.Dc5,
                        Df1 = p.Df1,
                        Df2 = p.Df2,
                        Df3 = p.Df3,
                        Df4 = p.Df4,
                        Df5 = p.Df5,
                        Embalaje = p.Embalaje,
                        EsAlterno = p.EsAlterno,
                        EsAncheta = p.EsAncheta,
                        EsBolsa = p.EsBolsa,
                        EsCombo = p.EsCombo,
                        ImpoConsumo = p.ImpoConsumo,
                        Existencias = p.Existencias,
                        IvaCompraId = p.IvaCompraId,
                        IvaVentaId = p.IvaVentaId,
                        EsProduccion = p.EsProduccion,
                        NoManejaInventario = p.NoManejaInventario,
                        EsConcesion = p.EsConcesion,
                        EsServicio = p.EsServicio,
                        TieneSerial = p.TieneSerial,
                        ProductoWeb = p.ProductoWeb,
                        Interno = p.Interno,
                        VenderXPeso = p.VenderXPeso,
                        PerteneceAsociacion = p.PerteneceAsociacion,
                        VenderXFraccion = p.VenderXFraccion,
                        EsObsequio = p.EsObsequio,
                        TieneLote = p.TieneLote
                    };

                    UnitOfWorkGlobal.ProductoRepository.Insert(productoActualizado);
                }
            });
        }

        //Actualiza los registros de las listas de la base de datos local
        public async Task UpdateListas(List<ListaPreciosMovil> listas)
        {
            await Task.Run(() =>
            {
                foreach (var l in listas)
                {
                    var lista = UnitOfWorkGlobal.ListaPreciosRepository.Get(x => x.ListaId == l.ListaId);

                    if (lista != null) UnitOfWorkGlobal.ListaPreciosRepository.Delete(x => x.ListaId == l.ListaId);

                    var listaActualizada = new ListaPreciosDb
                    {
                        ListaId = l.ListaId,
                        Descripcion = l.Descripcion,
                        SucursalId = l.SucursalId,
                        ImprimirSinIva = l.ImprimirSinIva,
                        LimitarLista = l.LimitarLista
                    };

                    UnitOfWorkGlobal.ListaPreciosRepository.Insert(listaActualizada);
                }
            });
        }

        public async Task UpdateListasDetalle(List<ListaPreciosDetalleMovil> listasDetalle)
        {
            await Task.Run(() =>
            {
                foreach (var ld in listasDetalle)
                {
                    var detalle = UnitOfWorkGlobal.ListaPreciosDetalleRepository.Get(x => x.ListaId == ld.ListaId && x.ProductoId == ld.ProductoId);

                    if (detalle != null) UnitOfWorkGlobal.ListaPreciosDetalleRepository.Delete(x => x.ListaId == ld.ListaId && x.ProductoId == ld.ProductoId);

                    var detalleActualizado = new ListaPreciosDetalleDb
                    {
                        ListaId = ld.ListaId,
                        Descripcion = ld.Descripcion,
                        ProductoId = ld.ProductoId,
                        PrecioLista = ld.PrecioLista
                    };

                    UnitOfWorkGlobal.ListaPreciosDetalleRepository.Insert(detalleActualizado);
                }
            });
        }

        public async Task UpdateEventos(List<EventoDb> eventos)
        {
            await Task.Run(() =>
            {
                foreach (var e in eventos)
                {
                    var evento = UnitOfWorkGlobal.EventoRepository.Get(x => x.EventoId == e.EventoId);

                    if (evento != null) UnitOfWorkGlobal.EventoRepository.Delete(x => x.EventoId == e.EventoId);

                    var eventoActualizado = new EventoDb
                    {
                        EventoId = e.EventoId,
                        Descripcion = e.Descripcion,
                        SucursalId = e.SucursalId,
                        FechaIni = e.FechaIni,
                        FechaFin = e.FechaFin,
                        HoraIni = e.HoraIni,
                        HoraFin = e.HoraFin,
                        Lun = e.Lun,
                        Mar = e.Mar,
                        Mie = e.Mie,
                        Jue = e.Jue,
                        Vie = e.Vie,
                        Sab = e.Sab,
                        Dom = e.Dom
                    };

                    UnitOfWorkGlobal.EventoRepository.Insert(eventoActualizado);
                }
            });
        }

        public async Task UpdateEventosDetalle(List<EventoDetalleDb> eventoDetalle)
        {
            await Task.Run(() =>
            {
                foreach (var ed in eventoDetalle)
                {
                    var detalle = UnitOfWorkGlobal.EventoDetalleRepository.Get(x => x.EventoId == ed.EventoId && x.ProductoId == ed.ProductoId);

                    if (detalle != null) UnitOfWorkGlobal.EventoDetalleRepository.Delete(x => x.EventoId == ed.EventoId && x.ProductoId == ed.ProductoId);

                    var detalleActualizado = new EventoDetalleDb
                    {
                        EventoId = ed.EventoId,
                        ProductoId = ed.ProductoId,
                        CodigoAlterno = ed.CodigoAlterno,
                        Margen = ed.Margen,
                        PrecioEvento = ed.PrecioEvento,
                        DescuentoAdicional = ed.DescuentoAdicional,
                        DescuentoTotal = ed.DescuentoTotal,
                        TipoLiquidacionId = ed.TipoLiquidacionId,
                        Descuento = ed.Descuento,
                        Fecha = ed.Fecha
                    };

                    UnitOfWorkGlobal.EventoDetalleRepository.Insert(detalleActualizado);
                }
            });
        }

        //public async Task UpdateCliente(int clienteId)
        //{
        //    var url = $"WebApi/Vendedores/Sync/ClienteCambio/{App.LocalData.IdEquipo}/{App.LocalData.SucursalId}";
        //    var data = await HttpService.GetAsync<ClienteMovil>(url);

        //    if (data == null) return;

        //    await Task.Run(() =>
        //    {
        //        UnitOfWorkGlobal.ClienteRepository.Delete(x => x.ClienteId == data.ClienteId);

        //        var clienteActualizado = new ClienteDb
        //        {
        //            ClienteId = data.ClienteId ?? 0,
        //            TipoDocumento = data.TipoDocumento,
        //            NoIdentificacion = data.NoIdentificacion,
        //            NombreCompleto = data.NombreCompleto,
        //            PrimerNombre = data.PrimerNombre,
        //            PrimerApellido = data.PrimerApellido,
        //            Direccion = data.Direccion,
        //            Telefono = data.Telefono,
        //            Email = data.Email,
        //            PaisId = data.PaisId,
        //            DepartamentoId = data.DepartamentoId,
        //            CiudadId = data.CiudadId,
        //            BarrioId = data.BarrioId,
        //            FechaNacimiento = data.FechaNacimiento,
        //            TipoPersonaId = data.TipoPersonaId,
        //            RegimenId = data.RegimenId,
        //            TipoContribuyenteId = data.TipoContribuyenteId,
        //            AplicaDpc = data.AplicaDpc,
        //            UsaDatos = data.UsaDatos,
        //            CanalId = data.CanalId,
        //            FechaInicioCanal = data.FechaInicioCanal,
        //            FechaFinCanal = data.FechaFinCanal,
        //            ListaId = data.ListaId,
        //            FechaInicioLista = data.FechaInicioLista,
        //            FechaFinLista = data.FechaFinLista,
        //            TipoClienteId = data.TipoClienteId,
        //            Alias = data.Alias,
        //            CiudadExpedicionId = data.CiudadExpedicionId,
        //            FechaSistema = data.FechaSistema,
        //            RutaId = data.RutaId
        //        };

        //        UnitOfWorkGlobal.ClienteRepository.Insert(clienteActualizado);
        //    });
        //}

        ////Cambios tipo producto
        //public async Task UpdateProducto(int productoId)
        //{
        //    var url = $"WebApi/Vendedores/Sync/ProductoCambio/{App.LocalData.IdEquipo}/{App.LocalData.SucursalId}";
        //    var data = await HttpService.GetAsync<ProductoMovil>(url);

        //    if (data == null) return;

        //    await Task.Run(() =>
        //    {
        //        UnitOfWorkGlobal.ProductoRepository.Delete(x => x.IdProducto == data.IdProducto);

        //        var productoActualizado = new ProductoDb
        //        {
        //            IdProducto = data.IdProducto,
        //            DescripcionCorta = data.DescripcionCorta,
        //            DescripcionLarga = data.DescripcionLarga,
        //            IdFamilia1 = data.IdFamilia1,
        //            IdFamilia2 = data.IdFamilia2,
        //            IdFamilia3 = data.IdFamilia3,
        //            IdFamilia4 = data.IdFamilia4,
        //            IdFamilia5 = data.IdFamilia5,
        //            CasaComercialId = data.CasaComercialId,
        //            ProveedorId = data.ProveedorId,
        //            MarcaId = data.MarcaId,
        //            PrecioCosto = data.PrecioCosto,
        //            PrecioPublico1 = data.PrecioPublico1,
        //            PrecioPublico2 = data.PrecioPublico2,
        //            PrecioPublico3 = data.PrecioPublico3,
        //            PrecioPublico4 = data.PrecioPublico4,
        //            Cantidad1 = data.Cantidad1,
        //            Cantidad2 = data.Cantidad2,
        //            Cantidad3 = data.Cantidad3,
        //            Cantidad4 = data.Cantidad4,
        //            Utilidad1 = data.Utilidad1,
        //            Utilidad2 = data.Utilidad2,
        //            Utilidad3 = data.Utilidad3,
        //            Utilidad4 = data.Utilidad4,
        //            Dc1 = data.Dc1,
        //            Dc2 = data.Dc2,
        //            Dc3 = data.Dc3,
        //            Dc4 = data.Dc4,
        //            Dc5 = data.Dc5,
        //            Df1 = data.Df1,
        //            Df2 = data.Df2,
        //            Df3 = data.Df3,
        //            Df4 = data.Df4,
        //            Df5 = data.Df5,
        //            Embalaje = data.Embalaje,
        //            EsAlterno = data.EsAlterno,
        //            EsAncheta = data.EsAncheta,
        //            EsBolsa = data.EsBolsa,
        //            EsCombo = data.EsCombo,
        //            ImpoConsumo = data.ImpoConsumo,
        //            Existencias = data.Existencias,
        //            IvaCompraId = data.IvaCompraId,
        //            IvaVentaId = data.IvaVentaId,
        //            EsProduccion = data.EsProduccion,
        //            NoManejaInventario = data.NoManejaInventario,
        //            EsConcesion = data.EsConcesion,
        //            EsServicio = data.EsServicio,
        //            TieneSerial = data.TieneSerial,
        //            ProductoWeb = data.ProductoWeb,
        //            Interno = data.Interno,
        //            VenderXPeso = data.VenderXPeso,
        //            PerteneceAsociacion = data.PerteneceAsociacion,
        //            VenderXFraccion = data.VenderXFraccion,
        //            EsObsequio = data.EsObsequio,
        //            TieneLote = data.TieneLote
        //        };

        //        UnitOfWorkGlobal.ProductoRepository.Insert(productoActualizado);
        //    });
        //}

        public async Task GetCambios(IMensajeDeEspera msgEspera)
        {
            var pendientes = ArchivosPorSubir();

            if (pendientes.Any()) throw new EmptyListException("Hay registros pendientes por subir.");

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Actualizando Datos...\n Espere Por Favor...");
            });
            await SincronizarCambiosClientes(5000);
            await Task.Delay(1500);

            await SincronizarCambiosProductos(5000);
            await Task.Delay(1500);

            await SincronizarCambiosGenerales();
            await Task.Delay(1500);

            await SincronizarCambiosListas(5000);
            await Task.Delay(1500);

            await SincronizarCambiosListasDetalles(5000);
            await Task.Delay(1500);

            await SincronizarCambiosEventos(5000);
            await Task.Delay(1500);

            await SincronizarCambiosEventosDetalles(5000);
            await Task.Delay(1500);

            Device.BeginInvokeOnMainThread(() =>
            {
                msgEspera.SetMensajeEspera("Actualización Finalizada!");
            });
            await Task.Delay(1000);
        }

        public async Task<bool> CheckExigeOrden()
        {
            var url = $"WebApi/Vendedores/Sync/CheckExigeOrden/{App.LocalData.IdEquipo}";
            var dato = await HttpService.GetAsyncBool(url);
            return dato;
        }

        #endregion
    }
}
