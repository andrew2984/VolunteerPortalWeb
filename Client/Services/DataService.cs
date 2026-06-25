using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using VolunteerPortal.Shared;

namespace VolunteerPortal.Client.Services.DataService
{
    public class DataService : iDataService
    {
        private readonly HttpClient _httpClient;

        public DataService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Event>> GetEventsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Event>>("api/Event");
        }

        public async Task AddEventAsync(Event e)
        {
            await _httpClient.PostAsJsonAsync("api/Event", e);
        }

        public async Task AddVolunteerAsync(int? EventID, int VolunteerID)
        {
            await _httpClient.PostAsync($"api/Event/{EventID}/{VolunteerID}", new StringContent(""));
        }

        public async Task DeleteEvent(int? id)
        {
            await _httpClient.DeleteAsync($"api/Event/{id}");
        }
    }
}