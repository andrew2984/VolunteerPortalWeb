using System.Net.Http.Json;
using VolunteerPortal.Shared;

namespace VolunteerPortal.Client.Services
{
    public interface iDataService
    {
        public Task<List<Event>> GetEventsAsync();

        public Task AddEventAsync(Event e);

        public Task AddVolunteerAsync(int? EventID, int VolunteerID);

        public Task DeleteEvent(int? id);
    }
}
