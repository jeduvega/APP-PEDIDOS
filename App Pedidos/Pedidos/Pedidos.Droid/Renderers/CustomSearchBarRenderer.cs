using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Pedidos.CustomRenderers.Android;
using Pedidos.Droid.Renderers;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;

[assembly: ExportRenderer(typeof(CustomSearchBar), typeof(CustomSearchBarRenderer))]

namespace Pedidos.Droid.Renderers
{
    public class CustomSearchBarRenderer : SearchBarRenderer
    {
        protected override void OnElementChanged(ElementChangedEventArgs<SearchBar> e)
        {
            base.OnElementChanged(e);

            if (e.NewElement != null)
            {
                var searchView = base.Control as SearchView;

                //Get the Id for your search icon
                int searchIconId = Context.Resources.GetIdentifier("android:id/search_mag_icon", null, null);
                var searchViewIcon = searchView.FindViewById<ImageView>(searchIconId);
                ViewGroup linearLayoutSearchView = (ViewGroup)searchViewIcon.Parent;

                //var newIcon = Context.Resources.GetDrawable(Context.Resources.GetIdentifier("zoom_blue", null, null));

                searchViewIcon.SetAdjustViewBounds(true);

                //Remove the search icon from the view group and add it once again to place it at the end of the view group elements
                //linearLayoutSearchView.RemoveView(searchViewIcon);
                searchViewIcon.SetImageResource(Resource.Drawable.zoom_blue);
                //linearLayoutSearchView.AddView();
            }
        }

        //protected override void OnElementChanged(ElementChangedEventArgs<SearchBar> e)
        //{
        //    base.OnElementChanged(e);

        //    if (e.OldElement == null) return;

        //    if (e.NewElement != null)
        //    {
        //        var customSBar = (CustomSearchBar)e.NewElement;

        //        customSBar.ControlColor = Android.Graphics.Color.Blue;
        //    }

        //    if(Control != null)
        //    {
        //        Control.
        //    }
        //}

        //protected override void OnElementChanged(ElementChangedEventArgs<SearchBar> e)
        //{
        //    base.OnElementChanged(e);

        //    if (e.OldElement == null)
        //    {
        //        LinearLayout linearLayout = this.Control.GetChildAt(0) as LinearLayout;
        //        linearLayout = linearLayout.GetChildAt(2) as LinearLayout;
        //        linearLayout = linearLayout.GetChildAt(1) as LinearLayout;

        //        GradientDrawable gd = new GradientDrawable();
        //        gd.SetStroke(0, Android.Graphics.Color.LightGray);

        //        linearLayout.Background = gd;

        //        AutoCompleteTextView textView = linearLayout.GetChildAt(0) as AutoCompleteTextView;
        //    }
        //}
    }
}