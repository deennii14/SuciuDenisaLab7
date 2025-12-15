using SuciuDenisaLab7.Models;

namespace SuciuDenisaLab7
{
    public partial class ShopEntryPage : ContentPage
    {
        public ShopEntryPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            _ = LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            listView.ItemsSource = await App.Database.GetShopsAsync();
        }

        private async void OnShopAddedClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ShopPage
            {
                BindingContext = new Shop()
            });
        }

        private async void OnListViewItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem is Shop selectedShop)
            {
                await Navigation.PushAsync(new ShopPage
                {
                    BindingContext = selectedShop
                });

                
                listView.SelectedItem = null;
            }
        }
    }
}
