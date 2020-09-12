using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Pedidos.CustomRenderers.Android
{
    public class CustomImageCell : ImageCell
    {
        public CustomImageCell()
        {
            TextColor = Color.FromHex("000000");
            Height = 50;
        }
    }
}
