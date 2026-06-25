using System.Net.Http.Json;
using VolunteerPortal.Shared;

namespace VolunteerPortal.Client.Services
{
    public interface iUserService
    {
        public Task<List<User>> GetUsersAsync();

        public Task AddUserAsync(User user);

        public Task DeleteUser(int? id);

        public Task<User> GetVolunteerNameAsync(int UserID);
    }
}
