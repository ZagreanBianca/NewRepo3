using Restaurant_Mobile.Data;
using Restaurant_Mobile.Models;

namespace Restaurant_Mobile
{
    public partial class ReservationPage : ContentPage
    {
        IRestService _service;

        public ReservationPage()
        {
            InitializeComponent();
            _service = new RestService();
        }

        // Aceasta este metoda pe care XAML-ul nu o gasea
        async void OnSaveClicked(object sender, EventArgs e)
        {
            var reservation = (Reservation)BindingContext;

            // Verificam daca e noua (ID == 0) sau existenta
            bool isNew = (reservation.ID == 0);

            await _service.SaveReservationAsync(reservation, isNew);
            await Navigation.PopAsync(); // Ne intoarcem la lista
        }

        async void OnDeleteClicked(object sender, EventArgs e)
        {
            var reservation = (Reservation)BindingContext;
            if (reservation.ID != 0)
            {
                await _service.DeleteReservationAsync(reservation.ID);
            }
            await Navigation.PopAsync();
        }
    }
}