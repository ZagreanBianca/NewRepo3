using Restaurant_Mobile.Data;
using Restaurant_Mobile.Models;

namespace Restaurant_Mobile
{
   public partial class ReservationListPage : ContentPage
    {
        IRestService _service;

        public ReservationListPage()
        {
            InitializeComponent();
            _service = new RestService();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            listView.ItemsSource = await _service.GetReservationsAsync();
        }

        async void OnAddReservationClicked(object sender, EventArgs e)
        {
            // Navigam la pagina de editare cu o rezervare goala
            await Navigation.PushAsync(new ReservationPage
            {
                BindingContext = new Reservation { ReservationDate = DateTime.Now }
            });
        }

        async void OnReservationSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem != null)
            {
                // Navigam la pagina de editare cu rezervarea selectata
                await Navigation.PushAsync(new ReservationPage
                {
                    BindingContext = e.SelectedItem as Reservation
                });
            }
        }
    }
}