using Pedidos.Model.DBMovil.Prueba;
using Pedidos.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.LocalServices
{
    public class TestService
    {
        

        public TestService()
        {
            
        }

        public void SaveRecord()
        {
            var re = new List<TestModel>();
            var utcTIme = DateTime.Now.AddHours(5);
            var fe = DateTime.SpecifyKind(DateTime.Now.Date, DateTimeKind.Local);
            var r = new TestModel
            {
                Texto = "Desde Linq",
                Fecha = fe,
                Booleano = true
            };

            var id = UnitOfWorkGlobal.PruebaRepo.Insert2(r);
            re = UnitOfWorkGlobal.PruebaRepo.Get();

            var query2 = $"UPDATE TestModel SET Fecha = datetime(CURRENT_TIMESTAMP, 'localtime') WHERE Id = {id}";
            UnitOfWorkGlobal.PruebaRepo.RawQuery(query2);
            re = UnitOfWorkGlobal.PruebaRepo.Get();



            var result = UnitOfWorkGlobal.PruebaRepo.Get();

            var o = (from x in UnitOfWorkGlobal.PruebaRepo.GetQuerable()
                     where x.Fecha == DateTime.Now.Date
                     select x).ToList();

            var oq = (from x in UnitOfWorkGlobal.PruebaRepo.Get()
                     select x).ToList();

            var q = $"SELECT * FROM TestModel WHERE date(Fecha) = date('{DateTime.Now.ToString("yyyy-MM-dd")}')";
            var q2 = $"SELECT date(Fecha) FROM TestModel";

            var r1 = UnitOfWorkGlobal.PruebaRepo.RawQuery(q, true);
            var r2 = UnitOfWorkGlobal.PruebaRepo.RawQuery(q2, true);
        }

        public List<TestModel> GetPruebas()
        {
            var result = UnitOfWorkGlobal.PruebaRepo.Get();
            return result;
        }
    }
}
