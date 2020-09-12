using Pedidos.Model.DBMovil;
using Pedidos.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.LocalServices
{
    public class LastLocationLocalService
    {
        public void GuardaDatos(UltimaPosicionDb data)
        {
            using (var repo = new LocationDataAccess<UltimaPosicionDb>())
            {
                var record = repo.Get();

                if (record.Count == 0)
                    repo.Insert(data);

                if (record.Count > 0)
                    repo.Update(data);
            }
        }

        public UltimaPosicionDb GetData(Func<UltimaPosicionDb, bool> expression)
        {
            using (var repo = new LocationDataAccess<UltimaPosicionDb>())
            {
                var record = repo.GetFirst(expression);
                return record;
            }
        }
    }
}
