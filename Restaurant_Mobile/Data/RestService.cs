using Newtonsoft.Json;
using System.Diagnostics;
using Restaurant_Mobile.Models;

namespace Restaurant_Mobile.Data
{
    public class RestService : IRestService
    {
        HttpClient _client;
        JsonSerializerSettings _serializerSettings;

        // AICI MODIFICI PORTUL! (ex: 7123)
        // 10.0.2.2 este adresa speciala pentru Android Emulator
        /// <summary>
        /// string BaseUrl = "https://10.0.2.2:7742/api/";
        /// </summary>

        // DACA TESTEZI PE WINDOWS MACHINE (NU EMULATOR), DECOMENTEAZA LINIA DE MAI JOS
        string BaseUrl = "https://localhost:7247/api/";

        public List<Category> Items { get; private set; }

        public RestService()
        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
            _client = new HttpClient(handler);

            // MODIFICARE AICI: Configurare pentru a citi corect JSON-ul
            _serializerSettings = new JsonSerializerSettings
            {
                ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver()
            };
        }

        // --- ZONA CATEGORII ---
        public async Task<List<Category>> RefreshDataAsync()
        {
            Items = new List<Category>();
            // Asigura-te ca URL-ul e corect (cu localhost si portul tau)
            var uri = new Uri(string.Format(BaseUrl + "Categories", string.Empty));

            try
            {
                var response = await _client.GetAsync(uri);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    Items = JsonConvert.DeserializeObject<List<Category>>(content);
                }
                else
                {
                    // Daca serverul raspunde cu eroare (ex: 404, 500)
                    await Shell.Current.DisplayAlert("Eroare Server", $"Cod: {response.StatusCode}", "OK");
                }
            }
            catch (Exception ex)
            {
                // Daca nu se poate conecta deloc (ex: Port gresit, Server oprit)
                await Shell.Current.DisplayAlert("Eroare Conexiune", ex.Message, "OK");
            }
            return Items;
        }


        // --- ZONA REZERVARI ---

        public async Task<List<Reservation>> GetReservationsAsync()
        {
            var reservations = new List<Reservation>();
            // URL: api/Reservations
            var uri = new Uri(string.Format(BaseUrl + "Reservations", string.Empty));
            try
            {
                var response = await _client.GetAsync(uri);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    reservations = JsonConvert.DeserializeObject<List<Reservation>>(content);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(@"\tERROR {0}", ex.Message);
            }
            return reservations;
        }

        public async Task SaveReservationAsync(Reservation item, bool isNewItem)
        {
            var uri = new Uri(string.Format(BaseUrl + "Reservations", string.Empty));
            try
            {
                string json = JsonConvert.SerializeObject(item);
                StringContent content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                HttpResponseMessage response = null;
                if (isNewItem)
                {
                    response = await _client.PostAsync(uri, content);
                }
                else
                {
                    var editUri = new Uri(string.Format(BaseUrl + "Reservations/{0}", item.ID));
                    response = await _client.PutAsync(editUri, content);
                }

                if (response.IsSuccessStatusCode)
                {
                    Debug.WriteLine(@"\tRezervare salvata cu succes.");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(@"\tERROR {0}", ex.Message);
            }
        }

        public async Task DeleteReservationAsync(int id)
        {
            var uri = new Uri(string.Format(BaseUrl + "Reservations/{0}", id));
            try
            {
                var response = await _client.DeleteAsync(uri);
                if (response.IsSuccessStatusCode)
                {
                    Debug.WriteLine(@"\tRezervare stearsa.");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(@"\tERROR {0}", ex.Message);
            }
        }
    }
}