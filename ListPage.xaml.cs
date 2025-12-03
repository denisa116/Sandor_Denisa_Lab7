using Sandor_Denisa_Lab7.Models;

namespace Sandor_Denisa_Lab7;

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
        await Navigation.PushAsync(new ProductPage((ShopList)
       this.BindingContext)
        {
            BindingContext = new Product()
        });

    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var shopl = (ShopList)BindingContext;

        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }

    async void OnDeleteItemClicked(object sender, EventArgs e)
    {
        var shopl = (ShopList)BindingContext;

        var selectedProduct = listView.SelectedItem as Product;

        if (selectedProduct != null)
        {
            var existing = await App.Database.GetListProductRecordAsync(shopl.ID, selectedProduct.ID);

            if (existing != null)
            {
                await App.Database.DeleteListProductAsync(existing);
            }

            listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
        }
    }


}
