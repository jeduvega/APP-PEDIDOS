using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.WebServices
{
    public partial class DbService : DbContext
    {
        public DbService() : base()
        {

        }
    }
}