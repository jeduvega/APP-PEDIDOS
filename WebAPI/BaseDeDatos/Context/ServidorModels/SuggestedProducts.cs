using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class SuggestedProducts
    {
        public int ProductId { get; set; }
        public string ProductDescription { get; set; }
        public double ProductQuantity { get; set; }
        public double ProductExistence { get; set; }
        public string ProductProvider { get; set; }
        public double ProductPrice { get; set; }
    }
}