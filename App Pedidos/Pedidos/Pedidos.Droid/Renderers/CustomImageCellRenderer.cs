using Android.Content;
using Android.Views;
using Android.Widget;
using Pedidos.CustomRenderers.Android;
using Pedidos.Droid.Renderers;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;

[assembly: ExportRenderer(typeof(CustomImageCell), typeof(CustomImageCellRenderer))]

namespace Pedidos.Droid.Renderers
{
    public class CustomImageCellRenderer : ImageCellRenderer
    {
        protected override Android.Views.View GetCellCore(Cell item, Android.Views.View convertView, ViewGroup parent, Context context)
        {
            LinearLayout cell = (LinearLayout) base.GetCellCore(item, convertView, parent, context);
            ImageView image = (ImageView) cell.GetChildAt(0);
            image.SetScaleType(ImageView.ScaleType.Center);
            return cell;
        }
    }
}