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

                var sl = (ShopList)BindingContext;
                listView.ItemsSource = await App.Database.GetListProductsAsync(sl.ID);
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            var sl = (ShopList)BindingContext;
            listView.ItemsSource = await App.Database.GetListProductsAsync(sl.ID);
        }
    }
}
