using PatientInformationSystem.Entities;
namespace PatientInformationSystem.Repository
{
    public interface IUserRepository
    {
        Task<Users?>GetByUsernameAsync(string username);
    }
}
