using PatientInformationSystem.Entities;
using Microsoft.EntityFrameworkCore;
namespace PatientInformationSystem.Repository
{
    public class UserRepository(AppDbContext context) : IUserRepository
    {
        public async Task<Users?> GetByUsernameAsync(string username)
        {
            return await context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }
    }
}
