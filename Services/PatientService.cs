using AutoMapper;
using PatientInformationSystem.Entities;
using PatientInformationSystem.Models;
using PatientInformationSystem.Repository;

namespace PatientInformationSystem.Services
{
    public class PatientService(IPatientRepository patientRepository, IMapper mapper) : IPatientService
    {
        public async Task<List<PatientList>> GetAllPatients()
        {
            var patients = await patientRepository.GetAllPatientsAsync();
            return mapper.Map<List<PatientList>>(patients);
        }
        public async Task<PatientDetail?> GetPatientById(int id)
        {
            var patient = await patientRepository.GetPatientByIdAsync(id);
            if (patient == null) return null;
            return mapper.Map<PatientDetail?>(patient);
        }
        public async Task<PatientDetail> AddPatient(AddPatient patient)
        {
            var entity = mapper.Map<Patient>(patient);
            var addedPatient = await patientRepository.AddPatientAsync(entity);
            return mapper.Map<PatientDetail>(addedPatient);
        }
        public async Task<PatientDetail?> UpdatePatient(int id, UpdatePatient patient)
        {
            var existingPatient = await patientRepository.GetPatientByIdAsync(id);
            if (existingPatient == null) return null;
            existingPatient.FirstName = patient.FirstName;
            existingPatient.LastName = patient.LastName;
            existingPatient.Email = patient.Email;
            existingPatient.PhoneNumber = patient.PhoneNumber;
            existingPatient.City = patient.City;
            existingPatient.DateOfBirth = patient.DateOfBirth;

            await patientRepository.UpdatePatientAsync(existingPatient);
            return mapper.Map<PatientDetail?>(existingPatient);
        }
        public async Task<bool> DeletePatient(int id)
        {
            var existingPatient = await patientRepository.GetPatientByIdAsync(id);
            if (existingPatient == null) return false;
            await patientRepository.DeletePatientAsync(existingPatient);
            return true;
        }
    }
}
