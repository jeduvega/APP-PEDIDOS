using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels
{
    public class SuggestedProducts
    {
        public int ProductId { get; set; }
        public string ProductDescription { get; set; }
        public double ProductQuantity { get; set; }
        public double ProductExistence { get; set; }
        public string ProductProvider { get; set; }
        public double ProductPrice { get; set; }

        //Properties to show in the view
        public string ShowQty => $"{ProductQuantity:##0}";
        public string ShowExistence => $"{ProductExistence:##0}";
        public string ShowPrice => $"${ProductPrice:###,##0}";
        public string ShowProductName => ProductDescription.ToUpper();
    }
}
