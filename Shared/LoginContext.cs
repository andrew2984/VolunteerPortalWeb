using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VolunteerPortal.Shared
{
    public class LoginContext
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Device { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public DateTime LoginDateTime { get; set; }
        public string Email { get; set; }
        public User User { get; set; }

        // Foreign key
        public int UserId { get; set; } = 0;
    }
}
