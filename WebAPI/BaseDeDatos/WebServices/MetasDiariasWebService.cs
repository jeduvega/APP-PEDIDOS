using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels.Enums;
using WebAPI.BaseDeDatos.Context.ServidorModels.Metas;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class MetasDiariasWebService
    {
        #region Constructor

        public MetasDiariasWebService(BDPlusEntities db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos

        public MetasDiariasMovil GetMetasVendedor(int vendedorId, int criterio)
        {
            var fecha = DateTime.Now.Date;
            var infoMetaList = new List<InfoMeta>();
            var infoMetaPedidoList = new List<InfoMeta>();

            var consulta = (
                from m in _db.Metas
                join mv in _db.VendedoresMetas on m.MetaId equals mv.MetaId
                join mi in _db.MetasItems on m.MetaId equals mi.MetaId
                where 
                    mv.VendedorId == vendedorId
                    && DbFunctions.TruncateTime(m.FechaInicio) <= fecha
                    && DbFunctions.TruncateTime(m.FechaFin) >= fecha
                    && m.Estado == 1
                    && mv.Estado == 1
                    && !mv.Pagado
                group new { mv, mi } by new
                {
                    mv.VendedorId,
                    m.MetaId,
                    mi.ItemId,
                    m.Descripcion,
                    m.FechaInicio,
                    m.FechaFin,
                    m.TipoCategoria,
                    m.TipoMeta,
                    m.Bono,
                    mi.Cantidad,
                    PorcentajeMeta = mv.Porcentaje

                }).AsQueryable();

            var metas = consulta.Select(x => new MetaMovil
            {
                MetaId = x.Key.MetaId,
                Descripcion = x.Key.Descripcion,
                TipoCtegoria = x.Key.TipoCategoria,
                TipoMeta = x.Key.TipoMeta,
                FechaInicio = x.Key.FechaInicio,
                FechaFin = x.Key.FechaFin,
                Bono = x.Key.Bono,
                Items = x.Select(y => y.mi.MetaId).Count()
            }).Where(x => (criterio == 0 || x.MetaId < criterio))
              .Distinct()
              .ToList();

            if (!metas.Any()) return new MetasDiariasMovil();

            metas.ForEach(
                i => {
                    var o = GetInfoMeta(vendedorId, i.MetaId);
                    if(o.Any())
                        o.ForEach(j => infoMetaList.Add(j));

                    var ob = GetInfoMetaPedido(vendedorId, i.MetaId);
                    if (ob.Any())
                        ob.ForEach(j => infoMetaPedidoList.Add(j));
                });

            metas.ForEach(
                m =>
                {
                    m.ItemsMeta = (from ml in infoMetaList
                                   join mlp in infoMetaPedidoList on ml.MetaId equals mlp.MetaId
                                   where ml.MetaId == m.MetaId
                                   group new { ml, mlp } by new { ml.MetaId, ml.ItemId, ml.Descripcion, ml.CantidadMeta } into g
                                   let porcItem = g.Where(x => x.ml.ItemId == g.Key.ItemId).Select(x => x.ml.PORCENTAJE).FirstOrDefault()
                                   let porcItemPedido = g.Where(x => x.mlp.ItemId == g.Key.ItemId).Select(x => x.mlp.PORCENTAJE).FirstOrDefault()
                                   select new ItemsMetaMovil
                                   {
                                       MetaId = g.Key.MetaId,
                                       ItemId = g.Key.ItemId,
                                       Descripcion = g.Key.Descripcion,
                                       Cantidad = g.Key.CantidadMeta,
                                       CantidadVendedor = g.Select(x => x.ml.CantidadVendedor).FirstOrDefault(),
                                       CantidadVendedorPedido = g.Where(x => x.mlp.ItemId == g.Key.ItemId).Select(x => x.mlp.CantidadVendedor).FirstOrDefault(),
                                       Porcentaje = porcItem > 100 ? 1 : (porcItem/100),
                                       PorcentajePedido = porcItemPedido > 100 ? 100 : porcItemPedido,
                                   }).ToList();

                    if (m.TipoMeta == (short)GoalType.PorItem)
                    {
                        var sumaPorc = m.ItemsMeta.Where(y => y.MetaId == m.MetaId).Select(x => x.Porcentaje).Sum();
                        var sumaPorcPedido = m.ItemsMeta.Where(y => y.MetaId == m.MetaId).Select(x => x.PorcentajePedido).Sum();
                        var totalItemsMeta = m.ItemsMeta.Where(y => y.MetaId == m.MetaId).Select(x => x.ItemId).Count();

                        m.Completado = (sumaPorc / totalItemsMeta) > 1 ? 1 : (sumaPorc / totalItemsMeta);
                        m.CompletadoPedido = (sumaPorcPedido / totalItemsMeta) > 100 ? 100 : (sumaPorcPedido / totalItemsMeta);
                    }

                    if (m.TipoMeta == (short)GoalType.General)
                    {
                        var porcMeta = m.ItemsMeta.Where(y => y.MetaId == m.MetaId).Sum(x => x.Porcentaje);
                        var porcMetaPedido = m.ItemsMeta.Where(y => y.MetaId == m.MetaId).Sum(x => x.PorcentajePedido);
                        m.Completado = porcMeta > 1 ? 1 : porcMeta;
                        m.CompletadoPedido = porcMetaPedido > 100 ? 100 : porcMetaPedido;
                    }
                });

            return new MetasDiariasMovil
            {
                MetaDiaria = metas
            };
        }

        public List<InfoMeta> GetInfoMeta(int vendedorId, int metaId)
        {
            var query = $"EXEC dbo.APL_MetasVendedores {metaId}, {vendedorId}";
            return _db.Database.SqlQuery<InfoMeta>(query).ToList();
        }

        public List<InfoMeta> GetInfoMetaPedido(int vendedorId, int metaId)
        {
            var query = $"EXEC dbo.APL_MetasVendedoresPedidos {metaId}, {vendedorId}";
            return _db.Database.SqlQuery<InfoMeta>(query).ToList();
        }

        #endregion
    }
}