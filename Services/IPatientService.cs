using PatientInformationSystem.Models;

namespace PatientInformationSystem.Services
{
    public interface IPatientService
    {
        Task<List<PatientList>> GetAllPatients();
        Task<PatientDetail?> GetPatientById(int id);
        Task<PatientDetail> AddPatient(AddPatient patient);
        Task<PatientDetail?> UpdatePatient(int id, UpdatePatient patient);
        Task<bool> DeletePatient(int id);
    }
}
