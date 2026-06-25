using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VolunteerPortal.Shared;
using VolunteerPortal.Server.UsersContextModel;

namespace VolunteerPortal.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly IDbContextFactory<UserContext> _contextFactory;

        public EventController(IDbContextFactory<UserContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Event>>> GetEvents()
        {
            var context = await _contextFactory.CreateDbContextAsync();
            var huh = await context.Events.ToListAsync();
            return await context.Events.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Event>> PostEvent(Event e)
        {
            var context = await _contextFactory.CreateDbContextAsync();
            context.Events.Add(e);
            await context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEvents), new { id = e.Id }, e);
        }

        [HttpPost("{EventID}/{VolunteerID}")]
        public async Task<IActionResult> AddVolunteer(int EventID, int VolunteerID)
        {
            var context = await _contextFactory.CreateDbContextAsync();
            var e = await context.Events.FindAsync(EventID);
            
            if (e == null)
            {
                return NotFound();
            }

            if (e.Volunteers == null)
            {
                e.Volunteers = new();
            }

            if (!e.Volunteers.Any(other => other.Equals(VolunteerID)))
            {
                e.Volunteers.Add(VolunteerID);
                await context.SaveChangesAsync();
            }

            return Ok();
        }
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var context = await _contextFactory.CreateDbContextAsync();
            var e = await context.Events.FindAsync(id);
            if (e == null)
            {
                return NotFound();
            }

            context.Events.Remove(e);
            await context.SaveChangesAsync();

            return NoContent();
        }
    }
}
