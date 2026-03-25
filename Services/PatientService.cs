using GlobalMedicare.Models;
using Microsoft.EntityFrameworkCore;

namespace GlobalMedicare.Services
{
    public interface IPatientService
    {
        Task<List<Patient>> GetAllPatientsAsync();
        Task<Patient?> GetPatientByIdAsync(int id);
        Task<Patient?> GetPatientByPatientIdAsync(string patientId);
        Task<List<Patient>> SearchPatientsAsync(string searchTerm);
        Task CreatePatientAsync(Patient patient);
        Task UpdatePatientAsync(Patient patient);
        Task DeletePatientAsync(int id);
        Task<bool> PatientExistsAsync(int id);
    }

    public class PatientService : IPatientService
    {
        private readonly Data.ApplicationDbContext _context;

        public PatientService(Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Patient>> GetAllPatientsAsync()
        {
            return await _context.Patients
                .Where(p => p.IsActive)
                .OrderBy(p => p.FirstName)
                .ToListAsync();
        }

        public async Task<Patient?> GetPatientByIdAsync(int id)
        {
            return await _context.Patients
                .Include(p => p.Appointments)
                .Include(p => p.MedicalRecords)
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
        }

        public async Task<Patient?> GetPatientByPatientIdAsync(string patientId)
        {
            return await _context.Patients
                .FirstOrDefaultAsync(p => p.PatientId == patientId && p.IsActive);
        }

        public async Task<List<Patient>> SearchPatientsAsync(string searchTerm)
        {
            return await _context.Patients
                .Where(p => p.IsActive && (
                    p.FirstName.Contains(searchTerm) ||
                    p.LastName.Contains(searchTerm) ||
                    p.Email.Contains(searchTerm) ||
                    p.PhoneNumber.Contains(searchTerm) ||
                    p.PatientId.Contains(searchTerm)))
                .OrderBy(p => p.FirstName)
                .ToListAsync();
        }

        public async Task CreatePatientAsync(Patient patient)
        {
            if (string.IsNullOrEmpty(patient.PatientId))
            {
                patient.PatientId = GeneratePatientId();
            }

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePatientAsync(Patient patient)
        {
            patient.UpdatedAt = DateTime.UtcNow;
            _context.Patients.Update(patient);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePatientAsync(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient != null)
            {
                patient.IsActive = false;
                patient.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> PatientExistsAsync(int id)
        {
            return await _context.Patients.AnyAsync(p => p.Id == id && p.IsActive);
        }

        private string GeneratePatientId()
        {
            return "PAT" + DateTime.UtcNow.Ticks.ToString().Substring(0, 8);
        }
    }
}
