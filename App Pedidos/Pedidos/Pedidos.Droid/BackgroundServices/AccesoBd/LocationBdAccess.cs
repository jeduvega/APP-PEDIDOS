using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using SQLite;

namespace Pedidos.Droid.BackgroundServices.AccesoBd
{
    public class LocationBdAccess<T> : IDisposable where T : class, new()
    {
        private string _directorioDb;
        private string DirectorioDb
        {
            get
            {
                if (string.IsNullOrEmpty(_directorioDb))
                {
                    _directorioDb = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Personal);
                }

                return _directorioDb;
            }
        }

        public readonly SQLiteConnection Conn;

        public LocationBdAccess()
        {
            var rutaDb = Path.Combine(DirectorioDb, "App_Plus_Location.sqlite");
            Conn = new SQLiteConnection(rutaDb, false);

            Conn.CreateTable<T>();
        }

        public void Insert(T registro)
        {
            Conn.Insert(registro);
        }

        public void Update(T registro)
        {
            Conn.Update(registro);
        }

        public void Delete(T registro)
        {
            Conn.Delete(registro);
        }

        public void Delete(object id)
        {
            Conn.Delete<T>(id);
        }

        public void Delete(Func<T, bool> filter)
        {
            var registros = Get(filter);
            foreach (var item in registros)
            {
                Conn.Delete(item);
            }
        }
        public void DeleteAll()
        {
            Conn.DeleteAll<T>();
        }

        public T GetFirst(Func<T, bool> filter)
        {
            return Conn.Table<T>().FirstOrDefault(filter);
        }

        public T GetLast(Func<T, bool> filter)
        {
            return Conn.Table<T>().First(filter);
        }

        public List<T> Get(Func<T, bool> filter = null, int top = 0, Expression<Func<T, int>> orden = null)
        {

            IEnumerable<T> query = orden != null ? Conn.Table<T>().OrderByDescending(orden) : Conn.Table<T>();

            if (filter != null)
            {
                query = query.Where(filter);
            }


            if (top != 0) query = query.Take(10);

            return query.ToList();
        }

        public TableQuery<T> GetQuerable()
        {
            return Conn.Table<T>();
        }

        public List<T> RawQuery(string query, int id = 0)
        {
            var result = id != 0 ? Conn.Query<T>(query, id).ToList() : Conn.Query<T>(query).ToList();
            return result;
        }

        public void Dispose()
        {
            Conn.Dispose();
        }
    }
}