
namespace VolunteerPortal.Shared
{
    public class User
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required Roles Role { get; set; }
        public required bool DBS { get; set; }

        public ICollection<LoginContext> LoginContexts { get; set; } = new List<LoginContext>();
    }
}
