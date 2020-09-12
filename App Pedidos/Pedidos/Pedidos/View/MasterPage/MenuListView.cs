using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.CustomRenderers.Android;
using Xamarin.Forms;

namespace Pedidos.View.MasterPage
{
    public class MenuListView : ListView
    {
        public MenuListView()
        {
            List<MenuItem> data = new MenuListData();

            ItemsSource = data;
            VerticalOptions = LayoutOptions.FillAndExpand;
            BackgroundColor = Color.FromHex("ffffff");
            SeparatorVisibility = SeparatorVisibility.None;
            SeparatorColor = Color.Accent;

            var cell = new DataTemplate(typeof(CustomImageCell));
            cell.SetBinding(TextCell.TextProperty, "Title");
            cell.SetBinding(ImageCell.ImageSourceProperty, "IconSource");

            ItemTemplate = cell;
        }
    }
}
