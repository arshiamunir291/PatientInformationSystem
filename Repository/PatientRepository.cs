using Microsoft.EntityFrameworkCore;
using PatientInformationSystem.Entities;

namespace PatientInformationSystem.Repository
{
    public class PatientRepository(AppDbContext context) : IPatientRepository
    {
        public async Task<List<Patient>> GetAllPatientsAsync()
        {
            return await context.Patients.AsNoTracking().ToListAsync();
        }
        public async Task<Patient?> GetPatientByIdAsync(int id)
        {
            return await context.Patients.AsNoTracking().FirstOrDefaultAsync(p => p.PatientId == id);
        }
        public async Task<Patient> AddPatientAsync(Patient patient)
        {
            context.Patients.Add(patient);
            await context.SaveChangesAsync();
            return patient;
        }
        public async Task UpdatePatientAsync(Patient patient)
        {
            context.Patients.Update(patient);
            await context.SaveChangesAsync();
        }
        public async Task DeletePatientAsync(Patient patient)
        {
            context.Patients.Remove(patient);
            await context.SaveChangesAsync();
        }
    }
}
