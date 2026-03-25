using GlobalMedicare.Models;
using Microsoft.EntityFrameworkCore;

namespace GlobalMedicare.Services
{
    public interface IAppointmentService
    {
        Task<List<Appointment>> GetAllAppointmentsAsync();
        Task<Appointment?> GetAppointmentByIdAsync(int id);
        Task<List<Appointment>> GetAppointmentsByPatientAsync(int patientId);
        Task<List<Appointment>> GetAppointmentsByDoctorAsync(int doctorId);
        Task<List<Appointment>> GetAppointmentsByDateAsync(DateTime date);
        Task<List<Appointment>> SearchAppointmentsAsync(string searchTerm);
        Task CreateAppointmentAsync(Appointment appointment);
        Task UpdateAppointmentAsync(Appointment appointment);
        Task CancelAppointmentAsync(int id);
        Task RescheduleAppointmentAsync(int id, DateTime newDate, string reason);
        Task<bool> IsTimeSlotAvailableAsync(int doctorId, DateTime appointmentTime);
    }

    public class AppointmentService : IAppointmentService
    {
        private readonly Data.ApplicationDbContext _context;

        public AppointmentService(Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Appointment>> GetAllAppointmentsAsync()
        {
            return await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();
        }

        public async Task<Appointment?> GetAppointmentByIdAsync(int id)
        {
            return await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<List<Appointment>> GetAppointmentsByPatientAsync(int patientId)
        {
            return await _context.Appointments
                .Include(a => a.Doctor)
                .Where(a => a.PatientId == patientId && a.Status != "Cancelled")
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();
        }

        public async Task<List<Appointment>> GetAppointmentsByDoctorAsync(int doctorId)
        {
            return await _context.Appointments
                .Include(a => a.Patient)
                .Where(a => a.DoctorId == doctorId && a.Status != "Cancelled")
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();
        }

        public async Task<List<Appointment>> GetAppointmentsByDateAsync(DateTime date)
        {
            var startDate = date.Date;
            var endDate = startDate.AddDays(1);

            return await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Where(a => a.AppointmentDate >= startDate && a.AppointmentDate < endDate)
                .OrderBy(a => a.AppointmentTime)
                .ToListAsync();
        }

        public async Task<List<Appointment>> SearchAppointmentsAsync(string searchTerm)
        {
            return await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Where(a => a.Patient!.FirstName.Contains(searchTerm) ||
                           a.Patient!.LastName.Contains(searchTerm) ||
                           a.Doctor!.FirstName.Contains(searchTerm) ||
                           a.Doctor!.LastName.Contains(searchTerm))
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();
        }

        public async Task CreateAppointmentAsync(Appointment appointment)
        {
            appointment.Status = "Scheduled";
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAppointmentAsync(Appointment appointment)
        {
            appointment.UpdatedAt = DateTime.UtcNow;
            _context.Appointments.Update(appointment);
            await _context.SaveChangesAsync();
        }

        public async Task CancelAppointmentAsync(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment != null)
            {
                appointment.Status = "Cancelled";
                appointment.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task RescheduleAppointmentAsync(int id, DateTime newDate, string reason)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment != null)
            {
                appointment.RescheduleDate = newDate;
                appointment.RescheduleReason = reason;
                appointment.IsRescheduled = true;
                appointment.AppointmentDate = newDate;
                appointment.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> IsTimeSlotAvailableAsync(int doctorId, DateTime appointmentTime)
        {
            return !await _context.Appointments.AnyAsync(a =>
                a.DoctorId == doctorId &&
                a.AppointmentTime == appointmentTime &&
                a.Status != "Cancelled");
        }
    }
}
