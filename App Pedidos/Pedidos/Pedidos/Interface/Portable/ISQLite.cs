
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Interface.Portable
{
    public interface ISQLite<T> where T : class
    {
        void Insert(T registro);

        void InsertAll(List<T> registro);

        void Update(T registro);

        void Delete(T registro);

        void Delete(object id);

        void Delete(Func<T, bool> filter);

        void DeleteAll();

        T GetFirst(Func<T, bool> filter);

        List<T> Get(Func<T, bool> filter = null, int top = 0, Expression<Func<T, int>> orden = null);

        TableQuery<T> GetQuerable();

        int Consecutivo(Func<T, int> filter);

        List<T> RawQuery(string query, int id = 0);
    }
}
