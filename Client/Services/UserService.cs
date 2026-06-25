using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using VolunteerPortal.Shared;

namespace VolunteerPortal.Client.Services.UserService
{
    public class UserService : iUserService
    {
        private readonly HttpClient _httpClient;

        public UserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<User>> GetUsersAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<User>>("api/User");
        }

        public async Task AddUserAsync(User user)
        {
            await _httpClient.PostAsJsonAsync("api/User", user);
        }

        public async Task DeleteUser(int? id)
        {
            await _httpClient.DeleteAsync($"api/User/{id}");
        }

        public async Task<User> GetVolunteerNameAsync(int UserID)
        {
            return await _httpClient.GetFromJsonAsync<User>($"api/User/{UserID}");
        }
    }
}