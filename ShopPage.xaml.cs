using System;
using System.Linq;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;
using SuciuDenisaLab7.Models;

namespace SuciuDenisaLab7
{
    public partial class ShopPage : ContentPage
    {
        public ShopPage()
        {
            InitializeComponent();
        }

        async void OnSaveButtonClicked(object sender, EventArgs e)
        {
            var shop = (Shop)BindingContext;
            await App.Database.SaveShopAsync(shop);
            await Navigation.PopAsync();
        }

        async void OnShowMapButtonClicked(object sender, EventArgs e)
        {
            var shop = (Shop)BindingContext;
            var address = shop.Adress;

            var locations = await Geocoding.GetLocationsAsync(address);
            var shoplocation = locations?.FirstOrDefault();
            if (shoplocation == null) return;

            var myLocation = await Geolocation.GetLocationAsync();
            

            if (myLocation != null)
            {
                var distance = myLocation.CalculateDistance(shoplocation, DistanceUnits.Kilometers);
                
            }

            var options = new MapLaunchOptions { Name = "Magazinul meu preferat" };
            await Map.OpenAsync(shoplocation, options);
        }
    }
}
