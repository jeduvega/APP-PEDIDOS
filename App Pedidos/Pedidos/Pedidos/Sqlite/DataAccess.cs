using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.Practices.ObjectBuilder2;
using Pedidos.Interface.Android;
using Xamarin.Forms;
using Pedidos.Model.DBMovil.Prueba;
using Pedidos.Model.DBMovil;
using SQLite;

namespace Pedidos.Sqlite
{
    public class DataAccess<TEntity> : IDisposable where TEntity :  new()
    {
        public static SQLiteConnection _conn = null;
        private const string _dbName = "App_Plus.sqlite";
        private IConfig _config { get => DependencyService.Get<IConfig>(); }
        public string dbRoute { get => Path.Combine(_config.DirectorioDb, _dbName); }

        public DataAccess()
        {
            CheckConnection();
            _conn.CreateTable<TEntity>();
        }

        public DataAccess(SQLiteConnection conn)
        {
            _conn = conn;
            _conn.CreateTable<TEntity>();
        }

        private void CheckConnection()
        {
            if (_conn == null)
                _conn = new SQLiteConnection(dbRoute, false);
        }

        private void InitTransaction()
        {
            _conn.BeginTransaction();
        }

        private void EndTransaction()
        {
            _conn.Commit();
        }

        private void RollBackTransaction()
        {
            _conn.Rollback();
        }

        /// <summary>
        /// Inserta los datos del registro pasado como parametro, en la tabla especificada en TEntity.
        /// </summary>
        /// <param name="registro"></param>
        public void Insert(TEntity registro)
        {
            _conn.Insert(registro);
        }

        public int Insert2(TEntity registro)
        {
            var id = _conn.Insert(registro);
            var lastId = _conn.ExecuteScalar<int>(@"SELECT last_insert_rowid()");
            return lastId;
        }

        public int LastInsertedId()
        {
            var lastId = _conn.ExecuteScalar<int>(@"SELECT last_insert_rowid()");
            return lastId;
        }

        public void InsertAll(List<TEntity> registro)
        {
            _conn.InsertAll(registro);
        }

        /// <summary>
        /// Actualiza los datos del registro pasado como parametro en la tabla especificada en el repositorio usado para hacer la actualización.
        /// </summary>
        /// <param name="registro"></param>
        public void Update(TEntity registro)
        {
            _conn.Update(registro);
        }

        public void Delete(TEntity registro)
        {
            _conn.Delete(registro);
        }

        public void Delete(object id)
        {
            _conn.Delete<TEntity>(id);
        }

        public void Delete(Func<TEntity, bool> filter)
        {
            var registros = Get(filter);
            foreach (var item in registros)
            {
                _conn.Delete(item);
            }
        }

        public void DeleteAll()
        {
            _conn.DeleteAll<TEntity>();
        }

        public TEntity GetFirst(Func<TEntity, bool> filter)
        {
            _conn.Table<TEntity>();
            var result = _conn.Table<TEntity>().FirstOrDefault(filter);
            return result;
        }

        public List<TEntity> Get(Func<TEntity, bool> filter = null, int top = 0, Expression<Func<TEntity, int>> orden = null)
        {
            IEnumerable<TEntity> query = orden != null ? _conn.Table<TEntity>().OrderByDescending(orden) : _conn.Table<TEntity>();

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (top != 0) query = query.Take(10);

            return query.ToList();
        }

        public List<TEntity> GetUsing(Func<TEntity, bool> filter = null, int top = 0, Expression<Func<TEntity, int>> orden = null)
        {
            using (var conn = new SQLiteConnection(dbRoute, false))
            {
                IEnumerable<TEntity> query = orden != null ? conn.Table<TEntity>().OrderByDescending(orden) : _conn.Table<TEntity>();

                if (filter != null)
                {
                    query = query.Where(filter);
                }


                if (top != 0) query = query.Take(10);

                return query.ToList();
            }
        }


        public TableQuery<TEntity> GetQuerable()
        {
            return _conn.Table<TEntity>();
        }

        public int Consecutivo(Func<TEntity, int> filter)
        {
            try
            {
                var max = _conn.Table<TEntity>().Max(filter);
                return max + 1;
            }
            catch (Exception)
            {
                return 1;
            }
        }

        public short Consecutivo(Func<TEntity, bool> filter, Func<TEntity, int> maxFilter)
        {
            try
            {
                var result = _conn.Table<TEntity>().Where(filter);
                var max = result.Max(maxFilter);
                return (short)(max + 1);
            }
            catch (Exception)
            {
                return 1;
            }
        }

        public List<TEntity> RawQuery(string query, bool c, int id = 0)
        {
            var result = id != 0 ? _conn.Query<TEntity>(query, id).ToList() : _conn.Query<TEntity>(query).ToList();
            return result;
        }

        public void RawQuery(string query)
        {
            CheckConnection();
            _conn.CreateTable<TestModel>();
            _conn.Execute(query);
        }

        public List<ClientesVisitadosDb> GetJoin(Func<ClientesVisitadosDb, bool> filter = null, Expression<Func<ClientesVisitadosDb, int>> orden = null)
        {
            using (var conn = new SQLiteConnection(dbRoute, false))
            {
                var query2 = _conn.Table<ClientesRutasDb>().Join(_conn.Table<ClientesVisitadosDb>(),
                                                                        pk => pk.ClienteId,
                                                                        fk => fk.IdCliente,
                                                                        (x, y) => new ClientesVisitadosDb
                                                                        {
                                                                            IdCliente = x.ClienteId
                                                                        })
                                                                        .Where(filter)
                                                                        .ToList();

                return query2.ToList();
            }
        }

        public void Dispose()
        {
            _conn.Dispose();
        }
    }
}
