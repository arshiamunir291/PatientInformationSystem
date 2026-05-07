using PatientInformationSystem.Models;
namespace PatientInformationSystem.Services
{
    public interface IAuthService
    {
        Task<AuthResponse?> LoginAsync(UserLogin userLogin);
    }
}
