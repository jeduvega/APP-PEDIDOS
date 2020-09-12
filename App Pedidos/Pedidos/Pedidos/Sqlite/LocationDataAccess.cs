using Microsoft.Practices.ObjectBuilder2;
using Pedidos.Interface.Android;
using Pedidos.Interface.Portable;
using SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using Xamarin.Forms;

namespace Pedidos.Sqlite
{
    public class LocationDataAccess<T> : IDisposable, ISQLite<T> where T : class, new()
    {
        private readonly SQLiteConnection _connection;

        public LocationDataAccess()
        {
            var config = DependencyService.Get<IConfig>();
            var rutaDb = Path.Combine(config.DirectorioDb, "App_Plus_Location.sqlite");
            _connection = new SQLiteConnection(rutaDb, false);

            _connection.CreateTable<T>();
        }

        /// <summary>
        /// Inserta los datos del registro pasado como parametro, en la tabla especificada en T.
        /// </summary>
        /// <param name="registro"></param>
        public void Insert(T registro)
        {
            _connection.Insert(registro);
        }

        public void InsertAll(List<T> registro)
        {
            _connection.InsertAll(registro);
        }

        /// <summary>
        /// Actualiza los datos del registro pasado como parametro en la tabla especificada en el repositorio usado para hacer la actualización.
        /// </summary>
        /// <param name="registro"></param>
        public void Update(T registro)
        {
            _connection.Update(registro);
        }

        public void Delete(T registro)
        {
            _connection.Delete(registro);
        }

        public void Delete(object id)
        {
            _connection.Delete<T>(id);
        }

        public void Delete(Func<T, bool> filter)
        {
            var registros = Get(filter);
            //foreach (var i in registros)
            //{
            //    _connection.Delete(i);
            //}

            registros.ForEach(i => _connection.Delete<T>(i));
        }

        public void DeleteAll()
        {
            _connection.DeleteAll<T>();
        }

        public T GetFirst(Func<T, bool> filter)
        {
            return _connection.Table<T>().FirstOrDefault(filter);
        }

        public List<T> Get(Func<T, bool> filter = null, int top = 0, Expression<Func<T, int>> orden = null)
        {

            IEnumerable<T> query = orden != null ? _connection.Table<T>().OrderByDescending(orden) : _connection.Table<T>();

            if (filter != null)
            {
                query = query.Where(filter);
            }


            if (top != 0) query = query.Take(10);

            return query.ToList();
        }

        public TableQuery<T> GetQuerable()
        {
            return _connection.Table<T>();
        }

        public int Consecutivo(Func<T, int> filter)
        {
            try
            {
                var max = _connection.Table<T>().Max(filter);
                return max + 1;
            }
            catch (Exception)
            {
                return 1;
            }
        }

        public List<T> RawQuery(string query, int id = 0)
        {
            var result = id != 0 ? _connection.Query<T>(query, id).ToList() : _connection.Query<T>(query).ToList();
            return result;
        }

        public void Dispose()
        {
            _connection.Dispose();
        }
    }
}
