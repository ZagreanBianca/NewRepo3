using Restaurant_Mobile.Models;

namespace Restaurant_Mobile;

public partial class MenuPage : ContentPage
{
    public MenuPage(Category category)
    {
        InitializeComponent();

        // Setam titlul paginii si datele
        BindingContext = category;

        // Umplem lista cu produsele din categoria primita
        MenuListView.ItemsSource = category.MenuItems;
    }
}
