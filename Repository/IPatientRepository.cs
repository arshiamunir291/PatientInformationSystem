using PatientInformationSystem.Entities;

namespace PatientInformationSystem.Repository
{
    public interface IPatientRepository
    {
        Task<List<Patient>> GetAllPatientsAsync();
        Task<Patient?> GetPatientByIdAsync(int id);
        Task<Patient> AddPatientAsync(Patient patient);
        Task UpdatePatientAsync( Patient patient);
        Task DeletePatientAsync(Patient patient);
    }
}
