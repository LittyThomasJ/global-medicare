using GlobalMedicare.Models;
using Microsoft.EntityFrameworkCore;

namespace GlobalMedicare.Services
{
    public interface IMedicalRecordService
    {
        Task<List<MedicalRecord>> GetAllRecordsAsync();
        Task<MedicalRecord?> GetRecordByIdAsync(int id);
        Task<List<MedicalRecord>> GetRecordsByPatientAsync(int patientId);
        Task<List<MedicalRecord>> GetRecordsByDoctorAsync(int doctorId);
        Task<List<MedicalRecord>> GetRecordsByTypeAsync(string recordType);
        Task CreateRecordAsync(MedicalRecord record);
        Task UpdateRecordAsync(MedicalRecord record);
        Task DeleteRecordAsync(int id);
        Task<bool> RecordExistsAsync(int id);
    }

    public class MedicalRecordService : IMedicalRecordService
    {
        private readonly Data.ApplicationDbContext _context;

        public MedicalRecordService(Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<MedicalRecord>> GetAllRecordsAsync()
        {
            return await _context.MedicalRecords
                .Include(m => m.Patient)
                .Include(m => m.Doctor)
                .OrderByDescending(m => m.RecordDate)
                .ToListAsync();
        }

        public async Task<MedicalRecord?> GetRecordByIdAsync(int id)
        {
            return await _context.MedicalRecords
                .Include(m => m.Patient)
                .Include(m => m.Doctor)
                .Include(m => m.Appointment)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<List<MedicalRecord>> GetRecordsByPatientAsync(int patientId)
        {
            return await _context.MedicalRecords
                .Include(m => m.Doctor)
                .Where(m => m.PatientId == patientId)
                .OrderByDescending(m => m.RecordDate)
                .ToListAsync();
        }

        public async Task<List<MedicalRecord>> GetRecordsByDoctorAsync(int doctorId)
        {
            return await _context.MedicalRecords
                .Include(m => m.Patient)
                .Where(m => m.DoctorId == doctorId)
                .OrderByDescending(m => m.RecordDate)
                .ToListAsync();
        }

        public async Task<List<MedicalRecord>> GetRecordsByTypeAsync(string recordType)
        {
            return await _context.MedicalRecords
                .Include(m => m.Patient)
                .Include(m => m.Doctor)
                .Where(m => m.RecordType == recordType)
                .OrderByDescending(m => m.RecordDate)
                .ToListAsync();
        }

        public async Task CreateRecordAsync(MedicalRecord record)
        {
            _context.MedicalRecords.Add(record);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateRecordAsync(MedicalRecord record)
        {
            record.UpdatedAt = DateTime.UtcNow;
            _context.MedicalRecords.Update(record);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteRecordAsync(int id)
        {
            var record = await _context.MedicalRecords.FindAsync(id);
            if (record != null)
            {
                _context.MedicalRecords.Remove(record);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> RecordExistsAsync(int id)
        {
            return await _context.MedicalRecords.AnyAsync(m => m.Id == id);
        }
    }
}
