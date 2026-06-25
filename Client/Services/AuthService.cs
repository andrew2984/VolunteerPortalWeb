using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using VolunteerPortal.Shared;

namespace VolunteerPortal.Client.Services.UserService
{
    public class AuthService : iAuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task Login()
        {
            await _httpClient.GetAsync("api/Account");
        }

        public async Task Logout()
        {
            await _httpClient.PostAsync("api/Account", null);
        }
    }
}