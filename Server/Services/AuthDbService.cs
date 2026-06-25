using Microsoft.EntityFrameworkCore;
using VolunteerPortal.Server.UsersContextModel;
using VolunteerPortal.Shared;

namespace VolunteerPortal.Server.Services
{
    public class AuthDbService(IDbContextFactory<UserContext> _contextFactory)
    {
        public async Task<User?> GetUserByEmail(string email)
        {
            var context = await _contextFactory.CreateDbContextAsync();

            return await context.Users
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetUserById(int id)
        {
            var context = await _contextFactory.CreateDbContextAsync();

            return await context.Users
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<LoginContext?> GetLatestLoginContext(string email)
        {
            var context = await _contextFactory.CreateDbContextAsync();

            return await context.LoginContexts
                .Where(l => l.User.Email == email)
                .OrderByDescending(l => l.LoginDateTime)
                .FirstOrDefaultAsync();
        }

        public async Task UpsertUserLogin(LoginContext loginContext)
        {
            var context = await _contextFactory.CreateDbContextAsync();

            User user;
            if (loginContext.UserId != 0)
            {
                user = await GetUserById(loginContext.UserId);
            }
            else
            {
                user = await GetUserByEmail(loginContext.Email);
            }

            if (user is null)
            {
                user = new User()
                { 
                    Name = loginContext.Name,
                    Email = loginContext.Email,
                    Role = Roles.USER,
                    DBS = false,
                };
                context.Users.Add(user);
                await context.SaveChangesAsync();

                loginContext.UserId = user.Id;

                context.LoginContexts.Add(loginContext);
                await context.SaveChangesAsync();
            }
            else
            {
                loginContext.UserId = user.Id;
                context.LoginContexts.Add(loginContext);
                await context.SaveChangesAsync();
            }
        }
    }
}
