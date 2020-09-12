using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using WebAPI.BaseDeDatos.Context;

namespace WebAPI.BaseDeDatos.Tools
{
    public class Herramientas<T> where T : class 
    {
        protected readonly BDPlusEntities Context;
        protected readonly DbSet<T> DbSet;

        public Herramientas(BDPlusEntities context)
        {
            Context = context;
            DbSet = context.Set<T>();
        }

        /// <summary>
        /// Metodo generico para obtener el valor maximo + 1 de un campo
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="filtro"></param>
        /// <returns></returns>
        public long Consecutivo(Expression<Func<T, long?>> predicate, Expression<Func<T, bool>> filtro = null)
        {
            try
            {
                long? valor;

                if (filtro != null)
                    valor = DbSet.Where(filtro).AsNoTracking()
                                 .Max(predicate);
                else
                    valor = DbSet.AsNoTracking().Max(predicate);

                if (valor == null) return 1;

                return (long)(valor + 1);
            }
            catch (EntityException err)
            {
                var messageError = err.InnerException?.InnerException?.InnerException?.Message ?? err.InnerException?.InnerException?.Message ?? err.InnerException?.Message ?? err.Message;
                throw new Exception(messageError, err);
            }
        }

        /// <summary>
        /// Metodo generico para obtener el valor maximo + 1 de un campo
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="filtro"></param>
        /// <returns></returns>
        public int Consecutivo(Expression<Func<T, int?>> predicate, Expression<Func<T, bool>> filtro = null)
        {
            try
            {
                int? valor;

                if (filtro != null)
                    valor = DbSet.Where(filtro).AsNoTracking()
                                 .Max(predicate);
                else
                    valor = DbSet.AsNoTracking().Max(predicate);

                if (valor == null) return 1;

                return (int)(valor + 1);
            }
            catch (EntityException err)
            {
                var messageError = err.InnerException?.InnerException?.InnerException?.Message ?? err.InnerException?.InnerException?.Message ?? err.InnerException?.Message ?? err.Message;
                throw new Exception(messageError, err);
            }
        }



        public short Consecutivo(Expression<Func<T, short?>> predicate, Expression<Func<T, bool>> filtro = null)
        {
            try
            {
                short? valor;

                if (filtro != null)
                    valor = DbSet.Where(filtro).AsNoTracking()
                                 .Max(predicate);
                else
                    valor = DbSet.AsNoTracking().Max(predicate);

                if (valor == null) return 1;

                return (short)(valor + 1);
            }
            catch (EntityException err)
            {
                var messageError = err.InnerException?.InnerException?.InnerException?.Message ?? err.InnerException?.InnerException?.Message ?? err.InnerException?.Message ?? err.Message;
                throw new Exception(messageError, err);
            }
        }

        public byte Consecutivo(Expression<Func<T, byte?>> predicate, Expression<Func<T, bool>> filtro = null)
        {
            try
            {
                byte? valor;

                if (filtro != null)
                    valor = DbSet.Where(filtro).AsNoTracking()
                                 .Max(predicate);
                else
                    valor = DbSet.AsNoTracking().Max(predicate);

                if (valor == null) return 1;

                return (byte)(valor + 1);
            }
            catch (EntityException err)
            {
                var messageError = err.InnerException?.InnerException?.InnerException?.Message ?? err.InnerException?.InnerException?.Message ?? err.InnerException?.Message ?? err.Message;
                throw new Exception(messageError, err);
            }
        }
    }
}