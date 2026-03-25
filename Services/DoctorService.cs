using GlobalMedicare.Models;
using Microsoft.EntityFrameworkCore;

namespace GlobalMedicare.Services
{
    public interface IDoctorService
    {
        Task<List<Doctor>> GetAllDoctorsAsync();
        Task<Doctor?> GetDoctorByIdAsync(int id);
        Task<List<Doctor>> GetDoctorsBySpecializationAsync(string specialization);
        Task<List<Doctor>> SearchDoctorsAsync(string searchTerm);
        Task CreateDoctorAsync(Doctor doctor);
        Task UpdateDoctorAsync(Doctor doctor);
        Task DeleteDoctorAsync(int id);
        Task<bool> DoctorExistsAsync(int id);
        Task<List<string>> GetSpecializationsAsync();
    }

    public class DoctorService : IDoctorService
    {
        private readonly Data.ApplicationDbContext _context;

        public DoctorService(Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Doctor>> GetAllDoctorsAsync()
        {
            return await _context.Doctors
                .Where(d => d.IsActive)
                .OrderBy(d => d.FirstName)
                .ToListAsync();
        }

        public async Task<Doctor?> GetDoctorByIdAsync(int id)
        {
            return await _context.Doctors
                .Include(d => d.Appointments)
                .Include(d => d.MedicalRecords)
                .FirstOrDefaultAsync(d => d.Id == id && d.IsActive);
        }

        public async Task<List<Doctor>> GetDoctorsBySpecializationAsync(string specialization)
        {
            return await _context.Doctors
                .Where(d => d.IsActive && d.Specialization == specialization)
                .OrderBy(d => d.FirstName)
                .ToListAsync();
        }

        public async Task<List<Doctor>> SearchDoctorsAsync(string searchTerm)
        {
            return await _context.Doctors
                .Where(d => d.IsActive && (
                    d.FirstName.Contains(searchTerm) ||
                    d.LastName.Contains(searchTerm) ||
                    d.Email.Contains(searchTerm) ||
                    d.Specialization.Contains(searchTerm)))
                .OrderBy(d => d.FirstName)
                .ToListAsync();
        }

        public async Task CreateDoctorAsync(Doctor doctor)
        {
            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateDoctorAsync(Doctor doctor)
        {
            doctor.UpdatedAt = DateTime.UtcNow;
            _context.Doctors.Update(doctor);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteDoctorAsync(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor != null)
            {
                doctor.IsActive = false;
                doctor.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> DoctorExistsAsync(int id)
        {
            return await _context.Doctors.AnyAsync(d => d.Id == id && d.IsActive);
        }

        public async Task<List<string>> GetSpecializationsAsync()
        {
            return await _context.Doctors
                .Where(d => d.IsActive)
                .Select(d => d.Specialization)
                .Distinct()
                .OrderBy(s => s)
                .ToListAsync();
        }
    }
}
