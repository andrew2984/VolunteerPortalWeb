using System.Net.Http.Json;
using VolunteerPortal.Shared;

namespace VolunteerPortal.Client.Services
{
    public interface iAuthService
    {
        public Task Login();

        public Task Logout();
    }
}
