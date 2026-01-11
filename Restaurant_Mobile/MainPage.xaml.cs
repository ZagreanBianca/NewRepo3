using Restaurant_Mobile.Data;
using Restaurant_Mobile.Models;

namespace Restaurant_Mobile
{
    public partial class MainPage : ContentPage
    {
        IRestService _restService;

        public MainPage()
        {
            InitializeComponent(); // <--- DACA ASTA LIPSESTE, ECRANUL E ALB!
            _restService = new RestService();
        }

        async void OnLoadClicked(object sender, EventArgs e)
        {
            // Aici modificam sa vedem daca avem erori la incarcare
            try
            {
                var categories = await _restService.RefreshDataAsync();
                CategoryListView.ItemsSource = categories;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Eroare", "Nu s-au putut incarca datele: " + ex.Message, "OK");
            }
        }

        async void OnCategoryTapped(object sender, ItemTappedEventArgs e)
        {
            if (e.Item != null)
            {
                var selectedCategory = e.Item as Category;
                await Navigation.PushAsync(new MenuPage(selectedCategory));
                ((ListView)sender).SelectedItem = null;
            }
        }
    }
}