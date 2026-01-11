using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Restaurant_Mobile.Models;

namespace Restaurant_Mobile.Data
{
    public interface IRestService
    {
        // Categorii
        Task<List<Category>> RefreshDataAsync();

        // Rezervari (CRUD)
        Task<List<Reservation>> GetReservationsAsync();
        Task SaveReservationAsync(Reservation item, bool isNewItem);
        Task DeleteReservationAsync(int id);
    }
}
