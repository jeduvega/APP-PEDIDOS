using Pedidos.Interface.Android;
using Pedidos.Model.DBMovil.Prueba;
using SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Pedidos.Sqlite
{
    public static class DataAccessMod<TEntity> where TEntity : new()
    {
        //private readonly SQLiteConnection _connection;
        private static SQLiteConnection _conn = null;
        private const string _dbName = "App_Plus.sqlite";
        private static IConfig _config { get => DependencyService.Get<IConfig>(); }
        private static string dbRoute { get => Path.Combine(_config.DirectorioDb, _dbName); }

        public static SQLiteConnection Conn => _conn ?? (_conn = new SQLiteConnection(dbRoute, false));

        //public static DataAccessMod()
        //{
        //    //var config = DependencyService.Get<IConfig>();
        //    //var rutaDb = Path.Combine(config.DirectorioDb, _dbName);
        //    //_connection = new SQLiteConnection(config.Plataforma, rutaDb, false);
        //    CheckConnection();

        //    _conn.CreateTable<TEntity>();
        //}

        public static void CreateTable()
        {
            _conn.CreateTable<TEntity>();
        }

        private static void CheckConnection()
        {
            if (_conn == null)
                _conn = new SQLiteConnection( dbRoute, false);
        }

        /// <summary>
        /// Inserta los datos del registro pasado como parametro, en la tabla especificada en TEntity.
        /// </summary>
        /// <param name="registro"></param>
        public static void Insert(TEntity registro)
        {
            CheckConnection();
            _conn.BeginTransaction();
            try
            {
                _conn.Insert(registro);
                _conn.Commit();
            }
            catch (Exception ex)
            {
                _conn.Rollback();
                throw;
            }
        }

        public static int Insert2(TEntity registro)
        {
            CheckConnection();
            CheckConnection();
            var id = _conn.Insert(registro);
            var lastId = _conn.ExecuteScalar<int>(@"SELECT last_insert_rowid()");
            return lastId;
        }

        public static void InsertAll(List<TEntity> registro)
        {
            CheckConnection();
            _conn.BeginTransaction();
            try
            {
                _conn.InsertAll(registro);
                _conn.Commit();
            }
            catch (Exception ex)
            {
                _conn.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Actualiza los datos del registro pasado como parametro en la tabla especificada en el repositorio usado para hacer la actualización.
        /// </summary>
        /// <param name="registro"></param>
        public static void Update(TEntity registro)
        {
            CheckConnection();
            _conn.BeginTransaction();
            try
            {
                _conn.Update(registro);
                _conn.Commit();
            }
            catch (Exception ex)
            {
                _conn.Rollback();
                throw;
            }
        }

        public static void Delete(TEntity registro)
        {
            CheckConnection();
            _conn.BeginTransaction();
            try
            {
                _conn.Delete(registro);
                _conn.Commit();
            }
            catch (Exception ex)
            {
                _conn.Rollback();
                throw;
            }
        }

        public static void Delete(object id)
        {
            CheckConnection();
            _conn.BeginTransaction();
            try
            {
                _conn.Delete<TEntity>(id);
                _conn.Commit();
            }
            catch (Exception ex)
            {
                _conn.Rollback();
                throw;
            }
        }

        public static void Delete(Func<TEntity, bool> filter)
        {
            CheckConnection();
            _conn.BeginTransaction();
            try
            {
                var registros = Get(filter);
                foreach (var item in registros)
                {
                    _conn.Delete(item);
                }
                _conn.Commit();
            }
            catch (Exception ex)
            {
                _conn.Rollback();
                throw;
            }
        }

        public static void DeleteAll()
        {
            CheckConnection();
            _conn.BeginTransaction();
            try
            {
                _conn.DeleteAll<TEntity>();
                _conn.Commit();
            }
            catch (Exception ex)
            {
                _conn.Rollback();
                throw;
            }
        }

        public static TEntity GetFirst(Func<TEntity, bool> filter)
        {
            var result = _conn.Table<TEntity>().FirstOrDefault(filter);
            return result;
        }

        public static List<TEntity> Get(Func<TEntity, bool> filter = null, int top = 0, Expression<Func<TEntity, int>> orden = null)
        {
            CheckConnection();
            IEnumerable<TEntity> query = orden != null ? _conn.Table<TEntity>().OrderByDescending(orden) : _conn.Table<TEntity>();

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (top != 0) query = query.Take(10);

            return query.ToList();
        }

        public static List<TEntity> GetUsing(Func<TEntity, bool> filter = null, int top = 0, Expression<Func<TEntity, int>> orden = null)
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


        public static TableQuery<TEntity> GetQuerable()
        {
            CheckConnection();
            return _conn.Table<TEntity>();
        }

        public static int Consecutivo(Func<TEntity, int> filter)
        {
            try
            {
                CheckConnection();
                var max = _conn.Table<TEntity>().Max(filter);
                return max + 1;
            }
            catch (Exception)
            {
                return 1;
            }
        }

        public static List<TEntity> RawQuery(string query, bool c, int id = 0)
        {
            CheckConnection();
            var result = id != 0 ? _conn.Query<TEntity>(query, id).ToList() : _conn.Query<TEntity>(query).ToList();
            return result;
        }

        public static void RawQuery(string query)
        {
            CheckConnection();
            _conn.CreateTable<TestModel>();
            _conn.Execute(query);
        }
    }
}
