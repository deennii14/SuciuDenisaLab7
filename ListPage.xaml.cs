using System;
using System.Collections;
using System.Linq;
using Microsoft.Maui.Controls;
using SuciuDenisaLab7.Models;

namespace SuciuDenisaLab7
{
    public partial class ListPage : ContentPage
    {
        public ListPage()
        {
            InitializeComponent();
        }

        async void OnSaveButtonClicked(object sender, EventArgs e)
        {
            var slist = (ShopList)BindingContext;
            slist.Date = DateTime.UtcNow;

            Shop selectedShop = (Shop)ShopPicker.SelectedItem;
            slist.ShopID = selectedShop.ID;

            await App.Database.SaveShopListAsync(slist);
            await Navigation.PopAsync();
        }

        async void OnDeleteButtonClicked(object sender, EventArgs e)
        {
            var slist = (ShopList)BindingContext;
            await App.Database.DeleteShopListAsync(slist);
            await Navigation.PopAsync();
        }

        async void OnChooseButtonClicked(object sender, EventArgs e)
        {
            var slist = (ShopList)BindingContext;
            await Navigation.PushAsync(new ProductPage(slist));
        }

        async void OnDeleteItemClicked(object sender, EventArgs e)
        {
            var selected = listView.SelectedItem as ListProduct;

            if (selected != null)
            {
                await App.Database.DeleteListProductAsync(selected);
                listView.SelectedItem = null;

                var sl = (ShopList)BindingContext;
                listView.ItemsSource = await App.Database.GetListProductsAsync(sl.ID);
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            _ = LoadDataAsync();
        }

        private async System.Threading.Tasks.Task LoadDataAsync()
        {
            var items = await App.Database.GetShopsAsync();
            ShopPicker.ItemsSource = (IList)items;
            ShopPicker.ItemDisplayBinding = new Binding("ShopDetails");

            var shopl = (ShopList)BindingContext;
            listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
        }
    }
}
