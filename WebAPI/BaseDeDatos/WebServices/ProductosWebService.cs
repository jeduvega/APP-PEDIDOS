using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Data.Entity;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.Context.ServidorModels.EnSas;
using WebAPI.BaseDeDatos.Context.ServidorModels.Enums;
using WebAPI.BaseDeDatos.Tools;
using MoreLinq;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class ProductosWebService
    {
        #region Constructor

        public ProductosWebService(BDPlusEntities db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos

        public ProductoMovil GetProducto(
            int productoId, short sucursalId, short bodegaId,
            int vendedorId, bool manejaPortafolio = false, bool esCambio = false
            )
        {
            var productos = manejaPortafolio ? GetProductoPortafolio(vendedorId) : _db.Productos.AsQueryable();

            var model = (
                from p in productos
                join pp in _db.ProductosPrecios on new { p.ProductoId, s = sucursalId } equals new { pp.ProductoId, s = pp.SucursalId }
                join pb in _db.ProductosBodegas on new { p.ProductoId, b = bodegaId } equals new { pb.ProductoId, b = pb.BodegaId }
                join pe in _db.Personas on p.ProveedorId equals pe.PersonaId
                where
                       p.ProductoId == productoId
                    && pp.SucursalId == sucursalId
                    && pb.BodegaId == bodegaId
                select new ProductoMovil
                {
                    IdProducto = p.ProductoId,
                    IdFamilia1 = p.Familia1Id,
                    IdFamilia2 = p.Familia2Id,
                    IdFamilia3 = p.Familia3Id,
                    IdFamilia4 = p.Familia4Id,
                    IdFamilia5 = p.Familia5Id,
                    CasaComercialId = p.CasaComercialId,
                    ProveedorId = p.ProveedorId,
                    DescripcionLarga = p.DescripcionLarga,
                    DescripcionCorta = p.DescripcionCorta,
                    Existencias = (!p.EsConjunto || !p.EsAncheta) ? pb.Existencia : 0,
                    PrecioCosto = pp.PrecioCostoNeto,
                    PrecioCostoPromedio = pp.PrecioCostoPromedio,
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
                    VenderXPeso = p.VenderXPeso,
                    NombreProveedor = pe.NombreCompleto
                }).FirstOrDefault();

            return model;
        }

        internal object DesglosarPedidoMovil(object p)
        {
            throw new NotImplementedException();
        }

        private IQueryable<Producto> GetProductoPortafolio(int vendedorId)
        {
            var portafolio = (
                from pv in _db.VendedoresPortafolios
                where pv.PersonaId == vendedorId
                select new PortafolioVendedor
                {
                    TipoCategoriaId = (Categorias)pv.TipoCategoriaId,
                    Valor = pv.Valor
                }).ToList();

            var list = new
            {
                Proveedor = portafolio.Where(x => x.TipoCategoriaId == Categorias.Proveedor).Select(x => x.Valor).ToHashSet(),
                CasaComercial = portafolio.Where(x => x.TipoCategoriaId == Categorias.CasaComercial).Select(x => x.Valor).ToHashSet(),
                Marca = portafolio.Where(x => x.TipoCategoriaId == Categorias.Marca).Select(x => x.Valor).ToHashSet(),
                Departamento = portafolio.Where(x => x.TipoCategoriaId == Categorias.Departamento).Select(x => x.Valor).ToHashSet(),
                Seccion = portafolio.Where(x => x.TipoCategoriaId == Categorias.Seccion).Select(x => x.Valor).ToHashSet(),
                Familia = portafolio.Where(x => x.TipoCategoriaId == Categorias.Familia).Select(x => x.Valor).ToHashSet(),
                SubFamilia = portafolio.Where(x => x.TipoCategoriaId == Categorias.SubFamilia).Select(x => x.Valor).ToHashSet(),
                Producto = portafolio.Where(x => x.TipoCategoriaId == Categorias.Producto).Select(x => x.Valor).ToHashSet(),
            };

            IQueryable<Producto> mar = null;
            if (list.Marca.Any())
            {
                mar = (
                    from p in _db.Productos
                    join pc in _db.ProductosCaracteristicas on new { Key = p.ProductoId } equals new { Key = pc.ProductoId }
                    where
                        list.Marca.Contains(pc.MarcaId ?? 0)
                    select p
                    );
            }

            var result = (
                from p in _db.Productos
                where
                       list.Proveedor.Contains(p.ProveedorId)
                    || list.CasaComercial.Contains(p.CasaComercialId ?? 0)
                    || list.Departamento.Contains(p.Familia1Id)
                    || list.Seccion.Contains(p.Familia2Id ?? 0)
                    || list.Familia.Contains(p.Familia3Id ?? 0)
                    || list.SubFamilia.Contains(p.Familia4Id ?? 0)
                    || list.Producto.Contains(p.ProductoId)
                select p
                ).Distinct();

            if (mar != null)
                result = result.Union(mar);

            return result.AsQueryable();
        }

        private List<ProductoMovil> GetListaProductos(
            short sucursalId, int vendedorId, int criterio,
            string busqueda, short bodegaId, bool hasPortafolio
            )
        {
            // Son tres búsquedas
            // 1.- Una normal
            // 2.- Una por productos alternos
            var productoAlternoId = (
                from pa in _db.ProductosAlternos
                where pa.CodigoAlterno.Trim().ToLower() == busqueda
                select pa.ProductoId
                ).FirstOrDefault(); // Da cero (0) si no existe

            // 3.- Por proveedor
            var proveedorId = (
                from x in _db.Personas
                where x.NombreCompleto.Trim().ToLower().Contains(busqueda)
                   && x.EsProveedor
                select x.PersonaId
                ).FirstOrDefault();

            var productos = hasPortafolio ? GetProductoPortafolio(vendedorId) : _db.Productos.AsQueryable();

            // Consulta la query de Productos
            var model = (
                from p in productos
                join pp in _db.ProductosPrecios on new { p.ProductoId, Key2 = sucursalId } equals new { pp.ProductoId, Key2 = pp.SucursalId }
                join pe in _db.Personas on p.ProveedorId equals pe.PersonaId
                join pcs in _db.ProductosCaracteristicasSucursals
                    on new { pp.SucursalId, pp.ProductoId } equals new { pcs.SucursalId, pcs.ProductoId }
                join pb in _db.ProductosBodegas on new { p.ProductoId, b = bodegaId } equals new { pb.ProductoId, b = pb.BodegaId }
                where
                       //(criterio == 0 || p.ProductoId < criterio) && 
                       // *** Condición de búsqueda para traerme cualquiera que coincida
                       (p.DescripcionLarga.ToLower().Contains(busqueda)
                       || (productoAlternoId != 0 && p.ProductoId == productoAlternoId)
                       || (proveedorId != 0 && p.ProveedorId == proveedorId))
                    && pcs.Estado
                    && pcs.PermiteVender
                select new ProductoMovil
                {
                    IdProducto = p.ProductoId,
                    IdFamilia1 = p.Familia1Id,
                    IdFamilia2 = p.Familia2Id,
                    IdFamilia3 = p.Familia3Id,
                    IdFamilia4 = p.Familia4Id,
                    IdFamilia5 = p.Familia5Id,
                    CasaComercialId = p.CasaComercialId,
                    ProveedorId = p.ProveedorId,
                    DescripcionLarga = p.DescripcionLarga,
                    DescripcionCorta = p.DescripcionCorta,
                    Existencias = (!p.EsConjunto || !p.EsAncheta) ? pb.Existencia : 0,
                    PrecioCosto = pp.PrecioCostoNeto,
                    PrecioCostoPromedio = pp.PrecioCostoPromedio,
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
                    VenderXPeso = p.VenderXPeso,
                    NombreProveedor = pe.NombreCompleto
                }).Take(50).ToList();

            return model;
        }

        //public List<ProductoMovil> GetAllProducts(
        //    short sucursalId, int vendedorId,
        //    string busqueda, short bodegaId, bool esEnsa)
        //{
        //    return (
        //        from p in _db.Productos
        //            join pp in _db.ProductosPrecios on p.ProductoId equals pp.ProductoId
        //            join pe in _db.Personas on p.ProveedorId equals pe.PersonaId
        //            join pcs in _db.ProductosCaracteristicasSucursals
        //                on new { pp.SucursalId, pp.ProductoId } equals new { pcs.SucursalId, pcs.ProductoId }
        //            join pb in _db.ProductosBodegas on new { p.ProductoId, b = bodegaId } equals new { pb.ProductoId, b = pb.BodegaId }
        //            where
        //                p.DescripcionLarga.ToLower().Contains(busqueda.ToLower())
        //                && pp.SucursalId == sucursalId
        //                && pcs.Estado
        //                && pcs.PermiteVender
        //                && (!esEnsa || (!p.EsConjunto || !p.EsAncheta))
        //            select new ProductoMovil
        //            {
        //                IdProducto = p.ProductoId,
        //                IdFamilia1 = p.Familia1Id,
        //                IdFamilia2 = p.Familia2Id,
        //                IdFamilia3 = p.Familia3Id,
        //                IdFamilia4 = p.Familia4Id,
        //                IdFamilia5 = p.Familia5Id,
        //                CasaComercialId = p.CasaComercialId,
        //                ProveedorId = p.ProveedorId,
        //                DescripcionLarga = p.DescripcionLarga,
        //                DescripcionCorta = p.DescripcionCorta,
        //                Existencias = (!p.EsConjunto || !p.EsAncheta) ? pb.Existencia : 0,
        //                PrecioCosto = pp.PrecioCostoNeto,
        //                PrecioCostoPromedio = pp.PrecioCostoPromedio,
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
        //                Dc1 = pp.Dc1,
        //                Dc2 = pp.Dc2,
        //                Dc3 = pp.Dc3,
        //                Dc4 = pp.Dc4,
        //                Dc5 = pp.Dc5,
        //                Df1 = pp.Df1,
        //                Df2 = pp.Df2,
        //                Df3 = pp.Df3,
        //                Df4 = pp.Df4,
        //                Df5 = pp.Df5,
        //                IvaVentaId = p.IvaVentaId,
        //                IvaCompraId = p.IvaCompraId,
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
        //                VenderXPeso = p.VenderXPeso,
        //                NombreProveedor = pe.NombreCompleto
        //            }).OrderByDescending(x => x.IdProducto).ToList();
        //}

        //public List<ProductoMovil> GetListaProductoAlterno(
        //    short sucursalId, int vendedorId, int productoId,
        //    short bodegaId, bool hasPortafolio
        //    )
        //{
        //    var productos = hasPortafolio ? GetProductoPortafolio(vendedorId) : _db.Productos.AsQueryable();

        //    var model = (
        //        from p in productos
        //        join pp in _db.ProductosPrecios on p.ProductoId equals pp.ProductoId
        //        join pcs in _db.ProductosCaracteristicasSucursals
        //            on new { pp.SucursalId, pp.ProductoId } equals new { pcs.SucursalId, pcs.ProductoId }
        //        join pb in _db.ProductosBodegas on new { p.ProductoId, b = bodegaId } equals new { pb.ProductoId, b = pb.BodegaId }
        //        join pe in _db.Personas on p.ProveedorId equals pe.PersonaId
        //        where
        //               pp.SucursalId == sucursalId
        //            && p.ProductoId == productoId
        //            && pcs.Estado
        //            && pcs.PermiteVender
        //        select new ProductoMovil
        //        {
        //            IdProducto = p.ProductoId,
        //            IdFamilia1 = p.Familia1Id,
        //            IdFamilia2 = p.Familia2Id,
        //            IdFamilia3 = p.Familia3Id,
        //            IdFamilia4 = p.Familia4Id,
        //            IdFamilia5 = p.Familia5Id,
        //            CasaComercialId = p.CasaComercialId,
        //            ProveedorId = p.ProveedorId,
        //            DescripcionLarga = p.DescripcionLarga,
        //            DescripcionCorta = p.DescripcionCorta,
        //            Existencias = (!p.EsConjunto || !p.EsAncheta) ? pb.Existencia : 0,
        //            PrecioCosto = pp.PrecioCostoNeto,
        //            PrecioCostoPromedio = pp.PrecioCostoPromedio,
        //            PrecioPublico1 = pp.PrecioPublico1,
        //            PrecioPublico2 = pp.PrecioPublico2,
        //            PrecioPublico3 = pp.PrecioPublico3,
        //            PrecioPublico4 = pp.PrecioPublico4,
        //            Cantidad1 = pp.Cantidad1,
        //            Cantidad2 = pp.Cantidad2,
        //            Cantidad3 = pp.Cantidad3,
        //            Cantidad4 = pp.Cantidad4,
        //            Utilidad1 = pp.Utilidad1,
        //            Utilidad2 = pp.Utilidad2,
        //            Utilidad3 = pp.Utilidad3,
        //            Utilidad4 = pp.Utilidad4,
        //            EsCombo = p.EsConjunto,
        //            Embalaje = p.Embalaje,
        //            Dc1 = pp.Dc1,
        //            Dc2 = pp.Dc2,
        //            Dc3 = pp.Dc3,
        //            Dc4 = pp.Dc4,
        //            Dc5 = pp.Dc5,
        //            Df1 = pp.Df1,
        //            Df2 = pp.Df2,
        //            Df3 = pp.Df3,
        //            Df4 = pp.Df4,
        //            Df5 = pp.Df5,
        //            IvaVentaId = p.IvaVentaId,
        //            IvaCompraId = p.IvaCompraId,
        //            EsAncheta = p.EsAncheta,
        //            EsBolsa = p.EsBolsa,
        //            EsConcesion = p.EsConcesion,
        //            EsObsequio = p.EsObsequio,
        //            EsProduccion = p.EsProduccion,
        //            EsServicio = p.EsServicio,
        //            Interno = p.Interno,
        //            NoManejaInventario = p.NoManejaInventario,
        //            PerteneceAsociacion = p.PerteneceAsociacion,
        //            ProductoWeb = p.ProductoWeb,
        //            TieneLote = p.TieneLote,
        //            ImpoConsumo = p.ImpoConsumo,
        //            TieneSerial = p.TieneSerial,
        //            VenderXFraccion = p.VenderXFraccion,
        //            VenderXPeso = p.VenderXPeso,
        //            NombreProveedor = pe.NombreCompleto
        //        }).OrderByDescending(x => x.IdProducto).ToList();

        //    return model;
        //}

        //public List<ProductoMovil> GetListaProductoAlternoEnsa(
        //    short sucursalId, int vendedorId, int productoId, short bodegaId
        //    )
        //{
        //    return (from p in _db.Productos
        //            join pp in _db.ProductosPrecios on p.ProductoId equals pp.ProductoId
        //            join pcs in _db.ProductosCaracteristicasSucursals
        //                on new { pp.SucursalId, pp.ProductoId } equals new { pcs.SucursalId, pcs.ProductoId }
        //            join pb in _db.ProductosBodegas on new { p.ProductoId, b = bodegaId } equals new { pb.ProductoId, b = pb.BodegaId }
        //            join pe in _db.Personas on p.ProveedorId equals pe.PersonaId
        //            where pp.SucursalId == sucursalId
        //                  && p.ProductoId == productoId
        //                  && pcs.Estado
        //                  && pcs.PermiteVender
        //                  && pp.SucursalId == sucursalId
        //                  && (!p.EsAncheta || !p.EsConjunto)
        //            select new ProductoMovil
        //            {
        //                IdProducto = p.ProductoId,
        //                IdFamilia1 = p.Familia1Id,
        //                IdFamilia2 = p.Familia2Id,
        //                IdFamilia3 = p.Familia3Id,
        //                IdFamilia4 = p.Familia4Id,
        //                IdFamilia5 = p.Familia5Id,
        //                CasaComercialId = p.CasaComercialId,
        //                ProveedorId = p.ProveedorId,
        //                DescripcionLarga = p.DescripcionLarga,
        //                DescripcionCorta = p.DescripcionCorta,
        //                Existencias = (!p.EsConjunto || !p.EsAncheta) ? pb.Existencia : 0,
        //                PrecioCosto = pp.PrecioCostoNeto,
        //                PrecioCostoPromedio = pp.PrecioCostoPromedio,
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
        //                EsCombo = false,
        //                Embalaje = p.Embalaje,
        //                Dc1 = pp.Dc1,
        //                Dc2 = pp.Dc2,
        //                Dc3 = pp.Dc3,
        //                Dc4 = pp.Dc4,
        //                Dc5 = pp.Dc5,
        //                Df1 = pp.Df1,
        //                Df2 = pp.Df2,
        //                Df3 = pp.Df3,
        //                Df4 = pp.Df4,
        //                Df5 = pp.Df5,
        //                IvaVentaId = p.IvaVentaId,
        //                IvaCompraId = p.IvaCompraId,
        //                EsAncheta = false,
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
        //                VenderXPeso = p.VenderXPeso,
        //                NombreProveedor = pe.NombreCompleto
        //            }).OrderByDescending(x => x.IdProducto).ToList();
        //}

        //public List<ProductoMovil> GetProductoAlternoFacturacion(
        //    short sucursalId, int vendedorId, 
        //    string busqueda, short bodegaId, bool esEnsa = false
        //    )
        //{
        //    var pCodigoAlterno = (from pa in _db.ProductosAlternos
        //                          where pa.CodigoAlterno == busqueda
        //                          select pa).FirstOrDefault();

        //    if (pCodigoAlterno == null) return new List<ProductoMovil>();

        //    var productoABuscar = pCodigoAlterno.ProductoId;

        //    if (!esEnsa)
        //    {
        //        return GetListaProductoAlterno(sucursalId, vendedorId, productoABuscar, bodegaId, false);
        //    }
        //    else
        //    {
        //        return GetListaProductoAlternoEnsa(sucursalId, vendedorId, productoABuscar, bodegaId);
        //    }
        //}


        /// <summary>
        /// Saca los posibles productos (junto con el resto que se mande) que se encuentran en una lista de precios especiales
        /// </summary>
        /// <param name="listProd"></param>
        /// <param name="clienteId"></param>
        /// <param name="sucursalId"></param>
        /// <returns></returns>
        private List<ProductoEspecial> GetProductoListaEspecial(
            List<ProductoMovil> listProd, int clienteId, int sucursalId
            )
        {
            var fecha = DateTime.Today;
            var listaIds = listProd.Select(x => x.IdProducto).ToHashSet();

            var hasList = (
                from x in _db.ClienteCaracteristicaSucursals
                where
                    x.PersonaId == clienteId
                    && DbFunctions.TruncateTime(x.FechaInicioLista) <= fecha
                    && DbFunctions.TruncateTime(x.FechaFinLista) >= fecha
                select x.ListaId).FirstOrDefault() ?? 0;

            if (hasList == 0 || _db.ListaDePrecios.Where(x => x.ListaId == hasList).Select(x => x.Estado != (byte)Estado.Activo).FirstOrDefault())
                return new List<ProductoEspecial>();

            var ivas = _db.Ivas.ToList();
            var listaPrecioProductos = _db.ListaDePreciosDetalles.Where(x => listaIds.Contains(x.ProductoId)).ToList();

            var model = (
                from p in listProd
                join ld in listaPrecioProductos on p.IdProducto equals ld.ProductoId into ljl
                from ld in ljl.DefaultIfEmpty()
                join iv in ivas on p.IvaVentaId equals iv.IvaId
                join ic in ivas on p.IvaCompraId equals ic.IvaId
                select new ProductoEspecial
                {
                    ProductoId = p.IdProducto,
                    IvaVentaId = (byte)p.IvaVentaId,
                    IvaCompraId = (byte)p.IvaCompraId,
                    IvaVentaValor = iv.Valor,
                    IvaVenta = iv.Prefijo,
                    IvaCompraValor = ic.Valor,
                    IvaCompra = ic.Prefijo,
                    ImpoConsumo = p.ImpoConsumo,
                    MargenProducto = p.Utilidad1,
                    MargenVenta = ld != null ? (100.0 - (100.0 * (p.PrecioCosto / ld.PrecioLista))) : p.Utilidad1,
                    DescuentoProducto = 0,
                    CantidadEntrada = 0,
                    CantidadSalida = p.Cantidad1,
                    PrecioCosto = p.PrecioCosto,
                    PrecioCostoPromedio = p.PrecioCostoPromedio,
                    PrecioPublico = p.PrecioPublico1,
                    PrecioPublicoReal = p.PrecioPublico1,
                    PrecioVenta = ld != null ? ld.PrecioLista : p.PrecioPublico1,
                    CantidadDpc = p.Cantidad1,
                    NoRemision = string.Empty,
                    NoApartado = string.Empty,
                    ListaId = ld != null ? ld.ListaId : 0,
                    CanalId = 0,
                    EventoId = 0
                }).ToList();

            return model;
        }

        /// <summary>
        /// Saca los posibles productos (junto con el resto que se mande) que se encuentran en un Canal de precios especiales
        /// </summary>
        /// <param name="listProd"></param>
        /// <param name="clienteId"></param>
        /// <param name="sucursalId"></param>
        /// <returns></returns>
        private List<ProductoEspecial> GetProductoCanalEspecial(
            List<ProductoMovil> listProd, int clienteId, int sucursalId)
        {
            var fecha = DateTime.Today;

            var canalCliente = (
                from x in _db.CanalDePrecios
                join xa in _db.Clientes on x.CanalId equals xa.CanalId
                where
                      xa.PersonaId == clienteId
                      && x.Estado == (byte)Estado.Activo
                      && xa.FechaInicioCanal <= fecha
                      && xa.FechaFinCanal >= fecha
                select new CanalMovil
                {
                    CanalId = x.CanalId,
                    Redondeo = x.Redondeo,
                    Tipo = x.Tipo,
                    Valor = x.Valor
                }).FirstOrDefault();

            if (canalCliente == null)
                return new List<ProductoEspecial>();

            var excluidosCanales = (
                from x in _db.CanalDePreciosExcluirs
                where
                    x.CanalId == canalCliente.CanalId
                select new ExcluirCanalMovil
                {
                    CategoriaCanal = x.CategoriaCanal,
                    CategoriaId = x.CategoriaId
                }).ToList();

            var list = new
            {
                CasaComercial = excluidosCanales.Where(x => x.CategoriaCanal == (byte)CategoriaCanal.CasaComercial).Select(x => x.CategoriaId).ToHashSet(),
                Departamento = excluidosCanales.Where(x => x.CategoriaCanal == (byte)CategoriaCanal.Departamento).Select(x => x.CategoriaId).ToHashSet(),
                Seccion = excluidosCanales.Where(x => x.CategoriaCanal == (byte)CategoriaCanal.Seccion).Select(x => x.CategoriaId).ToHashSet(),
                Familia = excluidosCanales.Where(x => x.CategoriaCanal == (byte)CategoriaCanal.Familia).Select(x => x.CategoriaId).ToHashSet(),
                SubFamilia = excluidosCanales.Where(x => x.CategoriaCanal == (byte)CategoriaCanal.SubFamilia).Select(x => x.CategoriaId).ToHashSet(),
                Producto = excluidosCanales.Where(x => x.CategoriaCanal == (byte)CategoriaCanal.Producto).Select(x => x.CategoriaId).ToHashSet(),
            };

            var excluidos = (
                from p in listProd
                where
                       list.CasaComercial.Contains(p.CasaComercialId ?? 0)
                    || list.Departamento.Contains(p.IdFamilia1)
                    || list.Seccion.Contains(p.IdFamilia2 ?? 0)
                    || list.Familia.Contains(p.IdFamilia3 ?? 0)
                    || list.SubFamilia.Contains(p.IdFamilia4 ?? 0)
                    || list.Producto.Contains(p.IdProducto)
                select p.IdProducto
                ).ToHashSet();

            var noCifras = _db.SucursalParametros.FirstOrDefault(x => x.SucursalId == sucursalId)?.MultiploPrecio1 ?? 0;

            var ivas = _db.Ivas.ToList();

            var model = (
                    from p in listProd
                    join pe in excluidos on p.IdProducto equals pe into ljpe
                    from pe in ljpe.DefaultIfEmpty()
                    let result = pe == 0
                        ? CalcPrecioCanal(canalCliente, p, (short)sucursalId)
                        : new Tuple<double, double>(p.PrecioPublico1, p.Utilidad1)
                    join iv in ivas on p.IvaVentaId equals iv.IvaId
                    join ic in ivas on p.IvaCompraId equals ic.IvaId
                    select new ProductoEspecial
                    {
                        ProductoId = p.IdProducto,
                        IvaVentaId = (byte)p.IvaVentaId,
                        IvaCompraId = (byte)p.IvaCompraId,
                        IvaVentaValor = iv.Valor,
                        IvaVenta = iv.Prefijo,
                        IvaCompraValor = ic.Valor,
                        IvaCompra = ic.Prefijo,
                        ImpoConsumo = p.ImpoConsumo,
                        MargenProducto = p.Utilidad1,
                        MargenVenta = result.Item2,
                        DescuentoProducto = 0,
                        CantidadDpc = p.Cantidad1,
                        CantidadEntrada = 0,
                        CantidadSalida = p.Cantidad1,
                        PrecioCosto = p.PrecioCosto,
                        PrecioCostoPromedio = p.PrecioCostoPromedio,
                        PrecioPublico = p.PrecioPublico1,
                        PrecioPublicoReal = p.PrecioPublico1,
                        PrecioVenta = pe == 0 ? (canalCliente.Redondeo
                            ? CalcRedondeoCanal(result.Item1, noCifras) : result.Item1)
                            : p.PrecioPublico1,
                        NoRemision = string.Empty,
                        NoApartado = string.Empty,
                        CanalId = canalCliente.CanalId,
                        ListaId = 0,
                        EventoId = 0
                    }).ToList();

            return model;
        }

        /// <summary>
        /// Calcula precio canal dado arriba
        /// </summary>
        /// <param name="canalProductos"></param>
        /// <param name="producto"></param>
        /// <param name="sucursalId"></param>
        /// <returns></returns>
        private Tuple<double, double> CalcPrecioCanal(CanalMovil canalProductos, ProductoMovil producto, short sucursalId)
        {
            var pInfo = (from pp in _db.ProductosPrecios
                         where
                            pp.ProductoId == producto.IdProducto
                            && pp.SucursalId == sucursalId
                         select new
                         {
                             PrecioCosto = pp.PrecioCostoNeto,
                             pp.PrecioCostoPromedio,
                             pp.Cantidad1
                         }).FirstOrDefault();

            var margen = producto.Utilidad1;
            var precioVenta = producto.PrecioPublico1;

            switch (canalProductos.Tipo)
            {
                case (byte)TipoCanal.PuntosAlMargen:
                    margen = margen + canalProductos.Valor;
                    precioVenta = precioVenta * (1 + (margen / 100));
                    break;
                case (byte)TipoCanal.AplicarPorcentajeConIvaPrecioventa:
                    precioVenta = precioVenta * (1 + (canalProductos.Valor / 100));
                    margen = precioVenta != 0 ? (100.0 - (100.0 * producto.PrecioCosto) / precioVenta) : 0;
                    break;
                case (byte)TipoCanal.AplicarPorcentajeSinIvaPrecioventa:
                    var ivaRepository = _db.Ivas.AsQueryable();
                    var valorIva = ivaRepository.FirstOrDefault(x => x.IvaId == producto.IvaVentaId)?.Valor;
                    var baseIva = precioVenta * (double)(1 / (1 + (valorIva / 100.0)));
                    var porcentaje = (1 + (canalProductos.Valor / 100));
                    var porcentajeIva = (1 + ((byte)valorIva / 100));
                    precioVenta = (baseIva * porcentaje) * porcentajeIva;
                    var dd = precioVenta != 0 ? (100.0 * producto.PrecioCosto / precioVenta) : 0;
                    margen = 100.0 - dd;
                    break;
                case (byte)TipoCanal.CostoPromedio:
                    var precioCostoPromedio = pInfo.PrecioCostoPromedio *
                                              (1 + (canalProductos.Valor / 100));
                    precioVenta = precioCostoPromedio * (1 + (margen / 100));
                    break;
                case (byte)TipoCanal.AplicarMargen:
                    margen = canalProductos.Valor;
                    precioVenta = precioVenta * (1 + (margen / 100));
                    break;
                case (byte)TipoCanal.UltimoCosto:
                    var precioCosto = producto.PrecioCosto * (1 + (canalProductos.Valor / 100));
                    precioVenta = precioCosto * (1 + (margen / 100));
                    break;
                case (byte)TipoCanal.VenderAlCosto:
                    margen = 0;
                    precioVenta = producto.PrecioCosto;
                    break;
                case (byte)TipoCanal.VenderSinIva:
                    var ivaRepo = _db.Ivas.AsQueryable();
                    var vIva = ivaRepo.FirstOrDefault(x => x.IvaId == producto.IvaVentaId)?.Valor ?? 0;
                    precioVenta = precioVenta * (1 / (1 + (vIva / 100.0)));
                    var ee = precioVenta != 0 ? (100.0 * producto.PrecioCosto / precioVenta) : 0;
                    margen = (100.0 - ee);
                    break;
                case (byte)TipoCanal.PrecioEspecial:
                    // Malísimo este switch allí
                    int valor;
                    if (!int.TryParse(canalProductos.Valor.ToString(), out valor))
                        throw new FormatException(
                            $@"No se pudo convertir el valor '{canalProductos.Valor}' de la variable 
                            '{nameof(canalProductos.Valor)}' a un entero en ""/ProductosWebService/CalcPrecioCanal"". ");
                    switch (valor)
                    {
                        case 1:
                            margen = producto.Utilidad1;
                            precioVenta = producto.PrecioPublico1;
                            break;
                        case 2:
                            margen = producto.Utilidad2;
                            precioVenta = producto.PrecioPublico2;
                            break;
                        case 3:
                            margen = producto.Utilidad3;
                            precioVenta = producto.PrecioPublico3;
                            break;
                        case 4:
                            margen = producto.Utilidad4;
                            precioVenta = producto.PrecioPublico4;
                            break;
                        default:
                            throw new ArgumentOutOfRangeException(
                                nameof(valor), valor,
                                @"Argumento Enum fuera del rango en ""/ProductosWebService/CalcPrecioCanal"". ");
                    }
                    break;
            }

            return new Tuple<double, double>(precioVenta, margen);
        }

        /// <summary>
        /// Calcula redondeo canal descrito arriba
        /// </summary>
        /// <param name="valor"></param>
        /// <param name="noCifras"></param>
        /// <returns></returns>
        public double CalcRedondeoCanal(double valor, int noCifras)
        {
            if (noCifras == 1 || noCifras == 0) return valor;

            var min = Math.Pow(noCifras, 1);
            var valorRedondeo = (double)(Convert.ToInt32(Math.Round((Convert.ToDouble(valor) / min), 0) * min));
            //
            return valorRedondeo;
        }

        /// <summary>
        /// Saca los posibles productos (junto con el resto que se mande) que se encuentran en un Evento de sucursal
        /// </summary>
        /// <param name="listProd"></param>
        /// <param name="sucursalId"></param>
        /// <param name="equipoId"></param>
        /// <param name="clienteId"></param>
        /// <returns></returns>
        private List<ProductoEspecial> GetEventosProducto(
            List<ProductoMovil> listProd, int sucursalId,
            short equipoId, int? clienteId
            )
        {
            var noParticipaEventos = false;

            if (clienteId != null)
            {
                noParticipaEventos = (
                    from x in _db.Clientes
                    where
                        x.PersonaId == clienteId
                    select x.NoParticipaEventos
                    ).FirstOrDefault();

                if (noParticipaEventos)
                    return new List<ProductoEspecial>();
            }

            var fecha = DateTime.Today;
            var hora = DateTime.Now.TimeOfDay;

            var hasEvento = (
                from e in _db.Eventos
                where
                      DbFunctions.TruncateTime(e.FechaIni) <= fecha
                      && DbFunctions.TruncateTime(e.FechaFin) >= fecha
                      && e.HoraIni <= hora
                      && e.HoraFin >= hora
                      && e.Estado == (byte)Estado.Activo
                      && e.SucursalId == sucursalId
                      && (fecha.DayOfWeek == DayOfWeek.Monday
                          ? e.Lun
                          : (fecha.DayOfWeek == DayOfWeek.Tuesday
                              ? e.Mar
                              : (fecha.DayOfWeek == DayOfWeek.Wednesday
                                  ? e.Mie
                                  : (fecha.DayOfWeek == DayOfWeek.Thursday
                                      ? e.Jue
                                      : (fecha.DayOfWeek == DayOfWeek.Friday
                                          ? e.Vie
                                          : (fecha.DayOfWeek == DayOfWeek.Saturday
                                              ? e.Sab
                                              : e.Dom))))))
                select e.EventoId
                ).ToHashSet();

            if (!hasEvento.Any())
                return new List<ProductoEspecial>();

            var listaIds = listProd.Select(x => x.IdProducto).ToHashSet();
            var listPreciosEvento = _db.EventosDescuentoDetalles.Where(x => hasEvento.Contains(x.EventoId) && listaIds.Contains(x.ProductoId)).ToList();
            var ivas = _db.Ivas.ToList();

            if (!listPreciosEvento.Any())
                return new List<ProductoEspecial>();

            var productoEvento = (
                from p in listProd
                join ed in listPreciosEvento on p.IdProducto equals ed.ProductoId into lje
                from ed in lje.DefaultIfEmpty()
                join iv in ivas on p.IvaVentaId equals iv.IvaId
                join ic in ivas on p.IvaCompraId equals ic.IvaId
                select new ProductoEspecial
                {
                    ProductoId = p.IdProducto,
                    IvaVentaId = (byte)p.IvaVentaId,
                    IvaVentaValor = iv.Valor,
                    IvaVenta = iv.Prefijo,
                    IvaCompraId = (byte)p.IvaCompraId,
                    IvaCompraValor = ic.Valor,
                    IvaCompra = ic.Prefijo,
                    ImpoConsumo = p.ImpoConsumo,
                    MargenProducto = p.Utilidad1,
                    MargenLiquidacion = ed != null ? ed.Descuento : 0,
                    MargenVenta = ed != null ? ed.DescuentoTotal : 0,
                    DescuentoProducto = 0,
                    CantidadEntrada = 0,
                    CantidadSalida = p.Cantidad1,
                    PrecioCosto = p.PrecioCosto,
                    PrecioCostoPromedio = p.PrecioCostoPromedio,
                    PrecioPublicoReal = p.PrecioPublico1,
                    PrecioPublico = p.PrecioPublico1,
                    PrecioVenta = ed != null ? ed.PrecioEvento : p.PrecioPublico1,
                    CantidadDpc = p.Cantidad1,
                    NoRemision = string.Empty,
                    NoApartado = string.Empty,
                    CanalId = 0,
                    ListaId = 0,
                    EventoId = ed != null ? ed.EventoId : 0
                }).ToList();

            return productoEvento;
        }

        /// <summary>
        /// Convierte ListProductoMovil a ListProductoEspecial
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        private List<ProductoEspecial> ListProductoMovilToListProductoEspecial(
            List<ProductoMovil> query
            )
        {
            var ivas = _db.Ivas.ToList();

            var model = (
                from p in query
                join iv in ivas on p.IvaVentaId equals iv.IvaId
                join ic in ivas on p.IvaCompraId equals ic.IvaId
                select new ProductoEspecial
                {
                    ProductoId = p.IdProducto,
                    IvaVentaId = (byte)p.IvaVentaId,
                    IvaCompraId = (byte)p.IvaCompraId,
                    IvaVentaValor = iv.Valor,
                    IvaVenta = iv.Prefijo,
                    IvaCompraValor = ic.Valor,
                    IvaCompra = ic.Prefijo,
                    ImpoConsumo = p.ImpoConsumo,
                    MargenProducto = p.Utilidad1,
                    MargenVenta = p.Utilidad1,
                    DescuentoProducto = 0,
                    CantidadEntrada = 0,
                    CantidadSalida = p.Cantidad1,
                    PrecioCosto = p.PrecioCosto,
                    PrecioCostoPromedio = p.PrecioCostoPromedio,
                    PrecioPublico = p.PrecioPublico1,
                    PrecioPublicoReal = p.PrecioPublico1,
                    PrecioVenta = p.PrecioPublico1,
                    CantidadDpc = p.Cantidad1,
                    NoRemision = string.Empty,
                    NoApartado = string.Empty,
                    ListaId = 0,
                    CanalId = 0,
                    EventoId = 0
                }).ToList();

            return model;
        }

        /// <summary>
        /// Calcula los productos conprecios especiales en sucursal (lista - canal - evento)
        /// </summary>
        /// <param name="productos"></param>
        /// <param name="clienteId"></param>
        /// <param name="sucursalId"></param>
        /// <param name="equipoId"></param>
        /// <returns></returns>
        public List<ProductoEspecial> GetProductoEspecial(
            List<ProductoMovil> productos, int? clienteId,
            int sucursalId, short equipoId
            )
        {
            var listaIds = productos.Select(x => x.IdProducto).ToHashSet();

            if (clienteId != null)
            {
                var validarListaCanal = _db.ParametrizarCajas.FirstOrDefault(x => x.EquipoId == equipoId);

                if (validarListaCanal == null)
                    throw new Exception($@"Equipo No Paramentrizado en ""/ProductosWebService/GetProductoEspecial"". Número de equipo: {equipoId}");

                if (validarListaCanal.VenderConLista)
                {
                    var productoLista = GetProductoListaEspecial(productos, clienteId ?? 0, sucursalId);
                    if (productoLista.Any())
                        return productoLista;
                }
                if (validarListaCanal.VenderConCanal)
                {
                    var productoCanal = GetProductoCanalEspecial(productos, clienteId ?? 0, sucursalId);
                    if (productoCanal.Any())
                        return productoCanal;
                }
            }

            var productoEvento = GetEventosProducto(productos, sucursalId, equipoId, clienteId);
            if (productoEvento.Any())
                return productoEvento;

            return ListProductoMovilToListProductoEspecial(productos);
        }

        /// <summary>
        /// BUG: Se quiere eliminar este método --- Vamos a ver
        /// </summary>
        /// <param name="pId"></param>
        /// <returns></returns>
        private ProductoEspecial GetDefaultEspecial(
            int pId
            )
        {
            var iva = _db.Ivas.ToList();

            return (from p in _db.Productos
                    join pp in _db.ProductosPrecios on p.ProductoId equals pp.ProductoId
                    where
                        p.ProductoId == pId
                    select new ProductoEspecial
                    {
                        ProductoId = p.ProductoId,
                        IvaVentaId = p.IvaVentaId,
                        IvaVentaValor = iva.FirstOrDefault(x => x.IvaId == p.IvaVentaId).Valor,
                        IvaVenta = iva.FirstOrDefault(x => x.IvaId == p.IvaVentaId).Prefijo,
                        IvaCompraId = p.IvaCompraId,
                        IvaCompraValor = iva.FirstOrDefault(x => x.IvaId == p.IvaCompraId).Valor,
                        IvaCompra = iva.FirstOrDefault(x => x.IvaId == p.IvaCompraId).Prefijo,
                        ImpoConsumo = p.ImpoConsumo,
                        MargenProducto = pp.Utilidad1,
                        MargenVenta = pp.Utilidad1,
                        DescuentoProducto = 0,
                        CantidadDpc = pp.Cantidad1,
                        CantidadEntrada = 0,
                        CantidadSalida = pp.Cantidad1,
                        PrecioCosto = pp.PrecioCostoNeto,
                        PrecioCostoPromedio = pp.PrecioCostoPromedio,
                        PrecioPublicoReal = pp.PrecioPublico1,
                        PrecioPublico = pp.PrecioPublico1,
                        PrecioVenta = pp.PrecioPublico1,
                        NoRemision = string.Empty,
                        NoApartado = string.Empty,
                        CanalId = 0,
                        ListaId = 0,
                        EventoId = 0
                    }).FirstOrDefault();
        }


        public string GetCodigoAlternoProducto(int productoId)
        {
            return (from pa in _db.ProductosAlternos
                    where pa.ProductoId == productoId
                          && pa.Principal
                    select pa.CodigoAlterno).FirstOrDefault();
        }

        /// <summary>
        /// Método central para buscar productos
        /// </summary>
        /// <param name="sucursalId"></param>
        /// <param name="vendedorId"></param>
        /// <param name="criterio"></param>
        /// <param name="busqueda"></param>
        /// <param name="bodegaId"></param>
        /// <param name="equipoId"></param>
        /// <param name="clienteId"></param>
        /// <returns></returns>
        public List<ProductoMovilResumido> GetBusqueda(
            short sucursalId, int vendedorId, int criterio,
            string busqueda, short bodegaId, short equipoId,
            int? clienteId = null
            )
        {
            busqueda = busqueda.ToLower().Trim();
            // El Vendedor Maneja Portafolio?
            var hasPortafolio = (
                from x in _db.VendedoresPortafolios
                where x.PersonaId == vendedorId
                select true
                ).FirstOrDefault();

            var dpc = true;

            // Aplica DPC Si El Cliente Existe????
            if (clienteId != null)
            {
                dpc = _db.Clientes.FirstOrDefault(x => x.PersonaId == clienteId).AplicaDpc;
            }

            // Lista de Productos disponibles a vender
            var productos = GetListaProductos(sucursalId, vendedorId, criterio, busqueda, bodegaId, hasPortafolio);

            if (productos.Any())
            {
                var sw = new Stopwatch();
                sw.Start();
                var pEspecial = GetProductoEspecial(productos, clienteId, sucursalId, equipoId);
                sw.Stop();

                productos.ForEach(i =>
                {
                    // Asigno ProductoEspecial al objeto ProductoMovil
                    var pp = pEspecial.Where(x => x.ProductoId == i.IdProducto).Select(y => y).FirstOrDefault();
                    i.InformacionVenta = pp;
                    // Compruebo si tiene dpc
                    i = CheckDpc(i, dpc);
                });

                // Retorna la existencia de los productos
                var productosExistenciaFinal = SetExistencia(productos);
                var productosResumidos = EntityConverter.EntidadProductoResumido(productosExistenciaFinal);
                return productosResumidos;
            }

            return new List<ProductoMovilResumido>();
        }

        /// <summary>
        /// Lista todos los productos y NO CALCULA productos con portafolio
        /// </summary>
        /// <param name="sucursalId"></param>
        /// <param name="vendedorId"></param>
        /// <param name="busqueda"></param>
        /// <param name="bodegaId"></param>
        /// <param name="esEnsa"></param>
        /// <returns></returns>
        public List<ProductoMovil> GetTodosProductos(
            short sucursalId, int vendedorId, string busqueda,
            short bodegaId, bool esEnsa
            )
        {
            var productos = GetListaProductos(sucursalId, vendedorId, 0, busqueda, bodegaId, false);

            return productos.Any() ? productos : new List<ProductoMovil>();
        }


        public ProductoMovil GetInfoAdicionalProducto(
            int productoId, short sucursalId, int vendedorId,
            short bodegaId, short equipoId, int? clienteId = null
            )
        {
            var portafolio = (
                from x in _db.VendedoresPortafolios
                where x.PersonaId == vendedorId
                select true
                ).FirstOrDefault();

            var dpc = true;

            if (clienteId != null)
            {
                dpc = _db.Clientes.Where(x => x.PersonaId == clienteId).Select(x => x.AplicaDpc).FirstOrDefault();
            }

            var producto = GetProducto(productoId, sucursalId, bodegaId, vendedorId, portafolio);

            if (producto == null)
                throw new ArgumentNullException("No existe el producto en la base de datos");

            var list = producto.ToListExt();

            var pEspecial = GetProductoEspecial(list, clienteId, sucursalId, equipoId);

            list.ForEach(
            i =>
            {
                var pp = pEspecial.FirstOrDefault(x => x.ProductoId == i.IdProducto);
                i.InformacionVenta = pp;
                i = CheckDpc(i, dpc);
            });

            var pArmado = SetExistencia(list);

            return pArmado.FirstOrDefault(x => x.IdProducto == productoId);
        }

        public ProductoMovil GetInformacionProducto(
            int productoId, short sucursalId, int vendedorId,
            short bodegaId, bool esCambio
            )
        {
            var producto = GetProducto(productoId, sucursalId, bodegaId, vendedorId, false, esCambio);

            if (producto == null)
                throw new ArgumentNullException("No existe el producto en la base de datos");

            return producto;
        }

        private ProductoMovil CheckDpc(ProductoMovil p, bool dpc)
        {
            if (p.EsCombo || p.EsAncheta) return p;

            if (!dpc 
                || p.InformacionVenta.CanalId != 0
                || p.InformacionVenta.ListaId != 0
                || p.InformacionVenta.EventoId != 0)
            {
                p.PrecioPublico1 = p.InformacionVenta.PrecioVenta;
                p.PrecioPublico2 = p.InformacionVenta.PrecioVenta;
                p.PrecioPublico3 = p.InformacionVenta.PrecioVenta;
                p.PrecioPublico4 = p.InformacionVenta.PrecioVenta;
            }

            return p;
        }

        //private List<ProductoMovil> GetProductosProveedorFacturacion(
        //    short sucursalId, int vendedorId, string busqueda, short bodegaId, bool esEnsa
        //    )
        //{
        //    var proveedor = (from x in _db.Personas
        //                     where x.NombreCompleto.ToUpper().Contains(busqueda.ToUpper())
        //                        && x.EsProveedor
        //                     select x.PersonaId).FirstOrDefault();

        //    if (proveedor == 0) return new List<ProductoMovil>();

        //    var pProveedor = (from p in _db.Productos
        //                      join pp in _db.ProductosPrecios on p.ProductoId equals pp.ProductoId
        //                      join pe in _db.Personas on p.ProveedorId equals pe.PersonaId
        //                      join pcs in _db.ProductosCaracteristicasSucursals
        //                            on new { pp.SucursalId, pp.ProductoId } equals new { pcs.SucursalId, pcs.ProductoId }
        //                      join pb in _db.ProductosBodegas on new { p.ProductoId, BodegaId = bodegaId } equals new { pb.ProductoId, pb.BodegaId }
        //                      where p.ProveedorId == proveedor
        //                        && pp.SucursalId == sucursalId
        //                        && pcs.Estado
        //                        && pcs.PermiteVender
        //                        && (!esEnsa || (!p.EsConjunto || !p.EsAncheta))
        //                      select new ProductoMovil
        //                      {
        //                          IdProducto = p.ProductoId,
        //                          IdFamilia1 = p.Familia1Id,
        //                          DescripcionLarga = p.DescripcionLarga,
        //                          DescripcionCorta = p.DescripcionCorta,
        //                          Existencias = pb.Existencia,
        //                          PrecioCosto = pp.PrecioCostoNeto,
        //                          PrecioCostoPromedio = pp.PrecioCostoPromedio,
        //                          PrecioPublico1 = pp.PrecioPublico1,
        //                          PrecioPublico2 = pp.PrecioPublico2,
        //                          PrecioPublico3 = pp.PrecioPublico3,
        //                          PrecioPublico4 = pp.PrecioPublico4,
        //                          Cantidad1 = pp.Cantidad1,
        //                          Cantidad2 = pp.Cantidad2,
        //                          Cantidad3 = pp.Cantidad3,
        //                          Cantidad4 = pp.Cantidad4,
        //                          Utilidad1 = pp.Utilidad1,
        //                          Utilidad2 = pp.Utilidad2,
        //                          Utilidad3 = pp.Utilidad3,
        //                          Utilidad4 = pp.Utilidad4,
        //                          EsCombo = p.EsConjunto,
        //                          Embalaje = p.Embalaje,
        //                          Dc1 = pp.Dc1,
        //                          Dc2 = pp.Dc2,
        //                          Dc3 = pp.Dc3,
        //                          Dc4 = pp.Dc4,
        //                          Dc5 = pp.Dc5,
        //                          Df1 = pp.Df1,
        //                          Df2 = pp.Df2,
        //                          Df3 = pp.Df3,
        //                          Df4 = pp.Df4,
        //                          Df5 = pp.Df5,
        //                          IvaVentaId = p.IvaVentaId,
        //                          IvaCompraId = p.IvaCompraId,
        //                          EsAncheta = p.EsAncheta,
        //                          EsBolsa = p.EsBolsa,
        //                          EsConcesion = p.EsConcesion,
        //                          EsObsequio = p.EsObsequio,
        //                          EsProduccion = p.EsProduccion,
        //                          EsServicio = p.EsServicio,
        //                          Interno = p.Interno,
        //                          NoManejaInventario = p.NoManejaInventario,
        //                          PerteneceAsociacion = p.PerteneceAsociacion,
        //                          ProductoWeb = p.ProductoWeb,
        //                          TieneLote = p.TieneLote,
        //                          ImpoConsumo = p.ImpoConsumo,
        //                          TieneSerial = p.TieneSerial,
        //                          VenderXFraccion = p.VenderXFraccion,
        //                          VenderXPeso = p.VenderXPeso,
        //                          NombreProveedor = pe.NombreCompleto
        //                      }).OrderByDescending(x => x.IdProducto).ToList();

        //    return pProveedor;
        //}

        public List<SuggestedProducts> GetSugeridos(
            short sucursalId, int clienteId, short bodegaId
            )
        {
            var lastCustomerInvoices = (
                from f in _db.SalidasDeMercancias
                join fd in _db.SalidasDeMercanciaDetalles on f.NoDocumento equals fd.NoDocumento
                where
                       f.ClienteId == clienteId
                && f.TipoDocumento == "PE"
                orderby f.Consecutivo descending
                select new
                {
                    fd.ProductoId,
                    fd.CantidadSalida
                }).Distinct().Take(3).ToList();

            if (!lastCustomerInvoices.Any())
                return new List<SuggestedProducts>();

            var listProdId = lastCustomerInvoices.Select(x => x.ProductoId).ToHashSet();
            var productos = _db.Productos.Include(x => x.Proveedore.Persona).Where(x => listProdId.Contains(x.ProductoId))
                .Select(p => new
                {
                    ProductId = p.ProductoId,
                    ProductDescription = p.DescripcionLarga,
                    ProductProvider = p.Proveedore.Persona.NombreCompleto,
                }).ToList();
            var productosPrecios = _db.ProductosPrecios.Where(x => x.SucursalId == sucursalId && listProdId.Contains(x.ProductoId)).ToList();
            var bodegaRepo = _db.ProductosBodegas.Where(y => y.BodegaId == bodegaId && listProdId.Contains(y.ProductoId)).ToList();

            var suggested = (
                from x in lastCustomerInvoices
                join p in productos on x.ProductoId equals p.ProductId
                join pp in productosPrecios on p.ProductId equals pp.ProductoId
                join b in bodegaRepo on p.ProductId equals b.ProductoId
                select new SuggestedProducts
                {
                    ProductId = p.ProductId,
                    ProductDescription = p.ProductDescription,
                    ProductExistence = b.Existencia,
                    ProductQuantity = x.CantidadSalida,
                    ProductProvider = p.ProductProvider,
                    ProductPrice = pp.PrecioPublico1
                }).ToList();

            return suggested;
        }

        /// <summary>
        /// Revisa Existencia productos --- Creo que este método está repetido en algún lugar
        /// </summary>
        /// <param name="pNoStock"></param>
        /// <param name="bodegaId"></param>
        /// <returns></returns>
        public List<ProductosSinExistencia> GetProductStock(
            List<ProductosSinExistencia> pNoStock, short bodegaId
            )
        {
            if (!pNoStock.Any())
                return new List<ProductosSinExistencia>();

            var sellNegative = (
                from x in _db.Bodegas
                where x.BodegaId == bodegaId
                select x.VenderNegativo
                ).FirstOrDefault();

            if (sellNegative)
                return new List<ProductosSinExistencia>();

            //Productos sin procesar
            var temp = GetProductosNoProcesados();
            var pedidoComboDesglosado = DesglosarCombos(temp);

            //Productos de la app
            var stockCombosDesglosados = DesglosarCombos2(pNoStock, bodegaId);
            var resta = RestarExistenciaPedido(stockCombosDesglosados, pedidoComboDesglosado);

            var aRevisar = GetProductosARevisar(resta);

            return aRevisar;
        }

        public List<ProductosSinExistencia> GetProductStockFacturacion(
            List<ProductosSinExistencia> pNoStock, short bodegaId
            )
        {
            if (!pNoStock.Any())
                return new List<ProductosSinExistencia>();

            var sellNegative = (
                from x in _db.Bodegas
                where x.BodegaId == bodegaId
                select x.VenderNegativo
                ).FirstOrDefault();

            if (sellNegative)
                return new List<ProductosSinExistencia>();

            //Productos de la app
            var stockCombosDesglosados = DesglosarCombos2(pNoStock, bodegaId);

            var aRevisar = GetProductosARevisar(stockCombosDesglosados);
            return aRevisar;
        }

        public List<ProductosSinExistencia> GetProductStockDesglosado(
            List<ProductosSinExistencia> combosDesglosados, short bodegaId
            )
        {
            if (!combosDesglosados.Any()) return new List<ProductosSinExistencia>();

            var sellNegative = (
                from x in _db.Bodegas
                where x.BodegaId == bodegaId
                select x.VenderNegativo
                ).FirstOrDefault();

            if (sellNegative) return new List<ProductosSinExistencia>();

            var sw = new Stopwatch();
            sw.Start();

            //Productos sin procesar
            var temp = GetProductosNoProcesados();
            var pedidoComboDesglosado = DesglosarCombos(temp);

            //Productos de la app
            combosDesglosados = GetExistenciasProductos(combosDesglosados, bodegaId);
            var resta = RestarExistenciaPedido(combosDesglosados, pedidoComboDesglosado);

            var aRevisar = GetProductosARevisar(resta);

            Debug.WriteLine($"{sw.Elapsed} -- fin");
            sw.Stop();
            return aRevisar;
        }

        private List<ProductosSinExistencia> GetProductosARevisar(List<ProductosSinExistencia> aRevisar)
        {
            if (!aRevisar.Any())
                return new List<ProductosSinExistencia>();

            foreach (var i in aRevisar)
            {
                if (i.Existencia < i.Cantidad)
                    continue;

                var e = i.Existencia - i.Cantidad;
                var actualizar = aRevisar.Where(x => x.ProductoComboId == i.ProductoComboId).ToList();
                actualizar.ForEach(y => y.Existencia = e);
                i.Revisado = true;
            }

            return aRevisar.Where(x => !x.Revisado).ToList();
        }

        private List<ProductosSinExistencia> GetExistenciasProductos(List<ProductosSinExistencia> p, short bodegaId)
        {
            var listProdId = p.Select(x => x.ProductoId).ToHashSet();
            var productosBodegas = _db.ProductosBodegas
                .Where(x => x.BodegaId == bodegaId && listProdId.Contains(x.ProductoId))
                .Select(x => new { x.ProductoId, x.Existencia })
                .ToList();

            return (
                from x in p
                join xa in productosBodegas on x.ProductoComboId equals xa.ProductoId
                select new ProductosSinExistencia
                {
                    ProductoId = x.ProductoId,
                    ProductoComboId = x.ProductoComboId,
                    Descripcion = x.Descripcion,
                    DescripcionCombo = x.DescripcionCombo,
                    Existencia = (xa.Existencia - x.Cantidad),
                    Cantidad = x.Cantidad,
                    EsCombo = x.EsCombo
                }).ToList();
        }

        //private List<ProductosSinExistencia> DesglosarCombos(List<ProductosSinExistencia> combos, short bodegaId, bool sellNegative)
        //{
        //    if (combos.Count == 0)
        //        return new List<ProductosSinExistencia>();

        //    var sw = new Stopwatch();
        //    sw.Start();

        //    //Mi Metodo
        //    var pCombo = (from x in combos
        //                  join pcd in _db.ProductosConjuntosDetalles on x.ProductoComboId equals pcd.ProductoId
        //                  join p in _db.Productos on x.ProductoComboId equals p.ProductoId
        //                  where
        //                        (p.EsConjunto || p.EsAncheta)
        //                  select new ProductosSinExistencia
        //                  {
        //                      ProductoId = pcd.ProductoConjuntoId,
        //                      ProductoComboId = x.ProductoComboId,
        //                      Descripcion = pcd.Producto.DescripcionLarga,
        //                      DescripcionCombo = x.DescripcionCombo,
        //                      Cantidad = x.Cantidad * pcd.Cantidad,
        //                      EsCombo = x.EsCombo
        //                  }).ToList();

        //    var productos = (from x in pCombo
        //                     join p in _db.Productos on x.ProductoId equals p.ProductoId
        //                     join pb in _db.ProductosBodegas on new { x.ProductoId, BodegaId = bodegaId } equals new { pb.ProductoId, pb.BodegaId }
        //                     where
        //                         (!sellNegative || !pb.VenderNegativo)
        //                         && !p.NoManejaInventario
        //                         && !p.EsProduccion
        //                     select new ProductosSinExistencia
        //                     {
        //                         ProductoId = x.ProductoId,
        //                         ProductoComboId = x.ProductoComboId,
        //                         Descripcion = x.Descripcion,
        //                         DescripcionCombo = x.DescripcionCombo,
        //                         Cantidad = x.Cantidad,
        //                         Existencia = pb.Existencia,
        //                         EsCombo = x.EsCombo
        //                     }).ToList();

        //    sw.Stop();
        //    Debug.WriteLine($"{sw.Elapsed} desglose");

        //    return productos;
        //}

        /// <summary>
        /// Desglosa Combos, pero como yop lo veo, esta es otro método que hace algo que uno por allá arriba  ya hace
        /// </summary>
        /// <param name="lista"></param>
        /// <param name="bodegaId"></param>
        /// <returns></returns>
        private List<ProductosSinExistencia> DesglosarCombos2(
            List<ProductosSinExistencia> lista, short bodegaId
            )
        {
            var sw = new Stopwatch();
            sw.Start();

            var listCombo = lista.Where(y => y.EsCombo).ToHashSet();
            var listComboId = listCombo.Select(x => x.ProductoId).ToHashSet();
            var productosConjuntosDetalles = _db.ProductosConjuntosDetalles.Where(x => listComboId.Contains(x.ProductoId)).ToList();
            var productosCombo = _db.Productos.Where(x => listComboId.Contains(x.ProductoId) && (x.EsConjunto || x.EsAncheta)).ToList();

            //Diferente
            var pCombo = (
                from x in listCombo
                join pcd in productosConjuntosDetalles on x.ProductoId equals pcd.ProductoId
                join p in productosCombo on x.ProductoId equals p.ProductoId
                select new ProductosSinExistencia
                {
                    ProductoId = x.ProductoId,
                    ProductoComboId = pcd.ProductoConjuntoId,
                    Descripcion = x.Descripcion,
                    DescripcionCombo = x.DescripcionCombo,
                    // x.Cantidad = Número Combos
                    // pcd.Cantidad = Cantidad del producto que están dentro del combo
                    Cantidad = x.Cantidad * pcd.Cantidad,
                    EsCombo = x.EsCombo
                }).ToList();

            var desglosados = lista.Where(x => !x.EsCombo).Concat(pCombo).ToList();

            var listProductoComboId = desglosados.Where(x => x.ProductoComboId != 0).Select(x => x.ProductoComboId).ToHashSet();
            var productos = _db.Productos
                .Where(x =>
                       listProductoComboId.Contains(x.ProductoId)
                    && !x.NoManejaInventario
                    && !x.EsProduccion
                    ).ToList();
            var productosBodega = _db.ProductosBodegas
                .Where(x =>
                       x.BodegaId == bodegaId
                    && listProductoComboId.Contains(x.ProductoId)
                    && !x.VenderNegativo
                    ).ToList();

            var productosAgrupados = (
                from x in desglosados
                join p in productos on x.ProductoComboId equals p.ProductoId
                join pb in productosBodega on x.ProductoComboId equals pb.ProductoId
                group x by new
                {
                    x.ProductoId,
                    x.ProductoComboId,
                    x.Descripcion,
                    p.DescripcionLarga,
                    pb.Existencia,
                    x.EsCombo
                } into g
                select new ProductosSinExistencia
                {
                    ProductoId = g.Key.ProductoId,
                    ProductoComboId = g.Key.ProductoComboId,
                    Descripcion = g.Key.Descripcion,
                    DescripcionCombo = g.Key.DescripcionLarga,
                    Cantidad = g.Sum(y => y.Cantidad),
                    Existencia = g.Key.Existencia,
                    EsCombo = g.Key.EsCombo
                }).ToList();

            sw.Stop();
            Debug.WriteLine($"{sw.Elapsed} desglose");

            return productosAgrupados;
        }

        private List<ProductosSinExistencia> GetProductosNoProcesados()
        {
            return (
                    from x in _db.SalidasDeMercancias
                    join xa in _db.SalidasDeMercanciaDetalles on x.NoDocumento equals xa.NoDocumento
                    where
                        !x.Procesada
                        && x.TipoDocumento == "PE"
                    select new ProductosSinExistencia
                    {
                        ProductoId = xa.EsConjunto ? xa.ProductoId : 0,
                        ProductoComboId = xa.EsConjunto ? 0 : xa.ProductoId,
                        Descripcion = xa.EsConjunto ? xa.DescripcionLarga : string.Empty,
                        DescripcionCombo = xa.EsConjunto ? string.Empty : xa.DescripcionLarga,
                        Cantidad = xa.CantidadSalida,
                        EsCombo = xa.EsConjunto
                    }).ToList();
        }

        //private List<ProductosSinExistencia> GetProductosNoProcesadosFactura()
        //{
        //    return (
        //            from x in _db.SalidasDeMercancias
        //            join xa in _db.SalidasDeMercanciaDetalles on x.NoDocumento equals xa.NoDocumento
        //            where
        //                !x.Procesada
        //                && x.TipoDocumento == "FV"
        //            select new ProductosSinExistencia
        //            {
        //                ProductoId = xa.EsConjunto ? xa.ProductoId : 0,
        //                ProductoComboId = xa.EsConjunto ? 0 : xa.ProductoId,
        //                Descripcion = xa.EsConjunto ? xa.DescripcionLarga : string.Empty,
        //                DescripcionCombo = xa.EsConjunto ? string.Empty : xa.DescripcionLarga,
        //                Cantidad = xa.CantidadSalida,
        //                EsCombo = xa.EsConjunto
        //            }).ToList();
        //}

        //private List<ProductosSinExistencia> DesglosarCombosPedido(List<ProductosSinExistencia> combos)
        //{
        //    if (combos.Count == 0) return new List<ProductosSinExistencia>();

        //    var pCombo = (from x in combos
        //                  join p in _db.Productos on x.ProductoComboId equals p.ProductoId
        //                  join pcd in _db.ProductosConjuntosDetalles on x.ProductoComboId equals pcd.ProductoId
        //                  where
        //                    (p.EsConjunto || p.EsAncheta)
        //                  group new { x, pcd }
        //                  by new
        //                  {
        //                      pcd.ProductoConjuntoId,
        //                      x.ProductoComboId,
        //                      x.Descripcion,
        //                      x.DescripcionCombo,
        //                      x.EsCombo
        //                  } into g
        //                  select new ProductosSinExistencia
        //                  {
        //                      ProductoId = g.Key.ProductoConjuntoId,
        //                      ProductoComboId = g.Key.ProductoComboId,
        //                      Descripcion = g.Key.Descripcion,
        //                      DescripcionCombo = g.Key.DescripcionCombo,
        //                      Cantidad = g.Sum(y => y.x.Cantidad * y.pcd.Cantidad),
        //                      EsCombo = g.Key.EsCombo
        //                  }).ToList();

        //    return pCombo;
        //}

        /// <summary>
        /// Desglosa combos y pone existencias sólo a los productos que no pertenecen a combos
        /// </summary>
        /// <param name="listaProductos"></param>
        /// <returns></returns>
        private List<ProductosSinExistencia> DesglosarCombos(
            List<ProductosSinExistencia> listaProductos
            )
        {
            if (!listaProductos.Any())
                return new List<ProductosSinExistencia>();

            var listProdSinExist = listaProductos.Where(y => y.EsCombo).Select(x => x.ProductoId).ToHashSet();
            var productos = _db.Productos.Where(y => listProdSinExist.Contains(y.ProductoId) && (y.EsConjunto || y.EsAncheta)).ToList();
            var productosConjuntosDetalles = _db.ProductosConjuntosDetalles.Where(y => listProdSinExist.Contains(y.ProductoId)).ToList();

            var pCombo = (
                from x in listaProductos.Where(y => y.EsCombo).ToList()
                join p in productos on x.ProductoId equals p.ProductoId
                join pcd in productosConjuntosDetalles on x.ProductoId equals pcd.ProductoId
                group new { x, pcd }
                by new
                {
                    x.ProductoId,
                    pcd.ProductoConjuntoId,
                    x.Descripcion,
                    x.DescripcionCombo,
                    x.EsCombo
                } into g
                select new ProductosSinExistencia
                {
                    ProductoId = g.Key.ProductoId,
                    ProductoComboId = g.Key.ProductoConjuntoId,
                    Descripcion = g.Key.Descripcion,
                    DescripcionCombo = g.Key.DescripcionCombo,
                    EsCombo = g.Key.EsCombo,
                    Cantidad = g.Sum(y => y.x.Cantidad * y.pcd.Cantidad)
                }).ToList();

            var desglosados = listaProductos.Where(x => !x.EsCombo).Concat(pCombo).ToList();

            var model = (
                from x in desglosados
                group x by new
                {
                    x.ProductoComboId,
                    x.Descripcion,
                    x.DescripcionCombo,
                    x.Existencia,
                    x.EsCombo
                } into g
                select new ProductosSinExistencia
                {
                    ProductoId = 0,
                    ProductoComboId = g.Key.ProductoComboId,
                    Descripcion = g.Key.Descripcion,
                    DescripcionCombo = g.Key.DescripcionCombo,
                    Cantidad = g.Sum(y => y.Cantidad),
                    Existencia = g.Key.Existencia,
                    EsCombo = g.Key.EsCombo
                }).ToList();

            return model;
        }

        //private List<ProductosSinExistencia> ProductsStock(List<ProductosSinExistencia> productos, short bodegaId, bool sellNegative)
        //{
        //    if (productos.Count == 0) return new List<ProductosSinExistencia>();

        //    var stock = (from x in productos
        //                 join p in _db.Productos on x.ProductoId equals p.ProductoId
        //                 join pb in _db.ProductosBodegas on new { x.ProductoId, BodegaId = bodegaId } equals new { pb.ProductoId, pb.BodegaId }
        //                 where (!sellNegative || !pb.VenderNegativo)
        //                 && !p.NoManejaInventario
        //                 && !p.EsConjunto
        //                 && !p.EsAncheta
        //                 select new ProductosSinExistencia
        //                 {
        //                     ProductoId = x.ProductoId,
        //                     ProductoComboId = x.ProductoComboId,
        //                     Descripcion = x.Descripcion,
        //                     DescripcionCombo = x.DescripcionCombo,
        //                     Cantidad = x.Cantidad,
        //                     Existencia = pb.Existencia,
        //                     EsCombo = x.EsCombo
        //                 })
        //                 .ToList();

        //    return stock;
        //}

        //private List<ProductosSinExistencia> StockTotal(List<ProductosSinExistencia> pCombos)
        //{
        //    if (pCombos.Count == 0) return new List<ProductosSinExistencia>();

        //    var model = (
        //        from x in pCombos
        //        group x by x.ProductoId into g
        //        select new ProductosSinExistencia
        //        {
        //            ProductoId = g.Key,
        //            ProductoComboId = 0,
        //            Descripcion = g.Select(x => x.Descripcion).FirstOrDefault(),
        //            DescripcionCombo = g.Select(x => x.DescripcionCombo).FirstOrDefault(),
        //            Cantidad = g.Sum(y => y.Cantidad),
        //            Existencia = g.Select(x => x.Existencia).FirstOrDefault(),
        //            EsCombo = g.Select(x => x.EsCombo).FirstOrDefault()
        //        })
        //        .ToList();

        //    return model;
        //}

        //private List<ProductosSinExistencia> StockPedidoTotal(List<ProductosSinExistencia> pCombos, List<ProductosSinExistencia> pSinCombo)
        //{
        //    if (pCombos.Count == 0 && pSinCombo.Count == 0) return new List<ProductosSinExistencia>();

        //    var model = new List<ProductosSinExistencia>();

        //    if (pSinCombo.Count != 0)
        //    {
        //        model = (
        //        from x in pCombos
        //        join xa in pSinCombo on new { x.ProductoId, x.ProductoComboId } equals new { xa.ProductoId, xa.ProductoComboId }
        //        select new ProductosSinExistencia
        //        {
        //            ProductoId = x.ProductoId,
        //            ProductoComboId = x.ProductoComboId,
        //            Descripcion = x.Descripcion,
        //            DescripcionCombo = x.DescripcionCombo,
        //            Cantidad = x.Cantidad,
        //            Existencia = x.Existencia,
        //            EsCombo = x.EsCombo
        //        })
        //        .ToList();

        //        return model;
        //    }

        //    model = (
        //        from x in pCombos
        //        group x by x.ProductoId into g
        //        select new ProductosSinExistencia
        //        {
        //            ProductoId = g.Key,
        //            ProductoComboId = g.Select(x => x.ProductoComboId).FirstOrDefault(),
        //            Descripcion = g.Select(x => x.Descripcion).FirstOrDefault(),
        //            DescripcionCombo = g.Select(x => x.DescripcionCombo).FirstOrDefault(),
        //            Cantidad = g.Sum(y => y.Cantidad),
        //            Existencia = g.Select(x => x.Existencia).FirstOrDefault(),
        //            EsCombo = g.Select(x => x.EsCombo).FirstOrDefault()
        //        })
        //        .ToList();

        //    return model;
        //}

        private List<ProductosSinExistencia> RestarExistenciaPedido(
            List<ProductosSinExistencia> stockTotalApp, List<ProductosSinExistencia> restar
            )
        {
            if (!stockTotalApp.Any() && !restar.Any())
                return new List<ProductosSinExistencia>();

            if (!restar.Any())
                return stockTotalApp;

            var ids = stockTotalApp.Select(x => x.ProductoId).ToHashSet();

            var model = (
                from x in stockTotalApp
                join xa in restar on x.ProductoComboId equals xa.ProductoComboId into lj
                from xa in lj.DefaultIfEmpty()
                select new ProductosSinExistencia
                {
                    ProductoId = x.ProductoId,
                    ProductoComboId = x.ProductoComboId,
                    Descripcion = x.Descripcion,
                    DescripcionCombo = x.DescripcionCombo,
                    Cantidad = x.Cantidad,
                    Existencia = xa != null ? (x.Existencia - xa.Cantidad) : x.Existencia,
                    EsCombo = x.EsCombo
                }).ToList();

            return model;
        }

        //private List<ProductoMovil> SetExitenciaFinal(List<ProductoMovil> coincidencias)
        //{
        //    if (coincidencias.Count == 0) return coincidencias;

        //    var productosNoCombo = coincidencias.Select(x => x).ToList();
        //    var dct = GetExistenciaNoProcesada(productosNoCombo);

        //    if (!dct.Any()) return coincidencias;

        //    coincidencias.ForEach(i =>
        //    {
        //        double value;
        //        if (dct.TryGetValue(i.IdProducto, out value))
        //        {
        //            i.Existencias = i.Existencias - value;
        //        }
        //    });

        //    return coincidencias;
        //}

        private List<ProductoMovil> SetExistencia(List<ProductoMovil> coincidencias)
        {
            if (!coincidencias.Any())
                return coincidencias;

            //var productosNoCombo = coincidencias.Where(y => !y.EsCombo && !y.EsAncheta).ToList();
            // **** Se trae las existencias -- Cabe destacar que les estoy pasando todos los productos para evitar esa filtradera que desgasta el sistema
            var existenciasReales = GetExistenciasNoProcesada(coincidencias);
            //var existenciasRealesNoCombo = GetExistenciasNoProcesada(coincidencias); -- Mal
            // Une lo que se trajo en existenciasRealesNoCombo con la lista de coincidencias que si son combo
            //var todo = coincidencias.Where(x => x.EsCombo || x.EsAncheta).Concat(existenciasRealesNoCombo).ToList();

            return existenciasReales;
        }

        //private Dictionary<int, double> GetExistenciaNoProcesada(List<ProductoMovil> coincidencias)
        //{
        //    coincidencias = coincidencias.Where(x => !x.EsCombo
        //                                            && !x.EsAncheta
        //                                            && !x.NoManejaInventario).ToList();

        //    var match = coincidencias.Select(y => y.IdProducto).ToList();

        //    var existenciaNoProcesada = (
        //        from xa in _db.SalidasDeMercanciaDetalles
        //        join xb in _db.SalidasDeMercancias on xa.NoDocumento equals xb.NoDocumento
        //        where
        //              xb.TipoDocumento == "PE"
        //           && match.Contains(xa.ProductoId)
        //           && !xb.Procesada
        //        group xa by xa.ProductoId into g
        //        select new
        //        {
        //            g.Key,
        //            Value = g.Sum(y => y.CantidadSalida)
        //        }
        //        ).ToDictionary(x => x.Key, x => x.Value);

        //    return existenciaNoProcesada;
        //}

        private List<ProductoMovil> GetExistenciasNoProcesada(
            List<ProductoMovil> coincidencias
            )
        {
            //Productos sin procesar
            var temp = GetProductosNoProcesados(); // Supongamos que está bien
            var pedidoComboDesglosado = DesglosarCombos(temp);

            return CruceDeExistencias(coincidencias, pedidoComboDesglosado);
        }

        private static List<ProductoMovil> CruceDeExistencias(
            List<ProductoMovil> productos, List<ProductosSinExistencia> noProcesados
            )
        {
            foreach (var x in productos.Where(y => !y.EsCombo && !y.EsAncheta))
            {
                var existencias = noProcesados.Where(xa => x.IdProducto == xa.ProductoComboId).Select(y => y.Cantidad).FirstOrDefault();
                x.Existencias = x.Existencias - existencias;
            }

            return productos;
        }

        public ClienteMovil GetInfoCustomer(int? clienteId)
        {
            var info = (from x in _db.Clientes
                        join xa in _db.ClienteCaracteristicaSucursals on x.PersonaId equals xa.PersonaId
                        where
                            x.PersonaId == clienteId
                        select new ClienteMovil
                        {
                            ClienteId = x.PersonaId,
                            ListaId = xa.ListaId,
                            CanalId = x.CanalId
                        }).FirstOrDefault();

            return info;
        }

        public bool IsActiveVendedor(int vendedorId)
        {
            return _db.Vendedores.Any(x => x.PersonaId == vendedorId && x.Estado == 1);
        }

        public List<ProductosSinExistencia> DesglosarPedidoMovil(
            List<PedidoDetalleMovil> pedido
            )
        {
            return pedido.Select(x => new ProductosSinExistencia
            {
                ProductoId = x.EsCombo ? x.IdProducto : 0,
                ProductoComboId = x.EsCombo ? 0 : x.IdProducto,
                Descripcion = x.EsCombo ? x.Descripcion : string.Empty,
                DescripcionCombo = x.EsCombo ? string.Empty : x.Descripcion,
                Cantidad = x.Cantidad,
                EsCombo = x.EsCombo
            }).ToList();
        }

        public List<ProductosSinExistencia> DesglosarPedidoMovil(
            ICollection<CambioDeMercanciaDetalleMovil> cambios
            )
        {
            return cambios.Select(x => new ProductosSinExistencia
            {
                ProductoId = 0,
                ProductoComboId = x.ProductoId,
                Descripcion = string.Empty,
                DescripcionCombo = x.DescripcionLarga,
                Cantidad = x.Unidades,
                EsCombo = false
            }).ToList();
        }

        #endregion
    }
}