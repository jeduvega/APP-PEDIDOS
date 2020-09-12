using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;

namespace WebAPI.BaseDeDatos.Tools
{
    public class DataTools<TEntity> where TEntity : class
    {
        private readonly BDPlusEntities _db;

        public DataTools()
        {
            _db = new BDPlusEntities();
        }

    }
}