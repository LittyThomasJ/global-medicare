using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GlobalMedicare.Models;
using GlobalMedicare.Services;

namespace GlobalMedicare.Controllers
{
    [Authorize]
    public class AppointmentsController : Controller
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;

        public AppointmentsController(
            IAppointmentService appointmentService,
            IPatientService patientService,
            IDoctorService doctorService)
        {
            _appointmentService = appointmentService;
            _patientService = patientService;
            _doctorService = doctorService;
        }

        // GET: Appointments
        public async Task<IActionResult> Index()
        {
            var appointments = await _appointmentService.GetAllAppointmentsAsync();
            return View(appointments);
        }

        // GET: Appointments/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }
            return View(appointment);
        }

        // GET: Appointments/Create
        [Authorize(Roles = "Admin,Receptionist,Doctor")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Patients = await _patientService.GetAllPatientsAsync();
            ViewBag.Doctors = await _doctorService.GetAllDoctorsAsync();
            return View();
        }

        // POST: Appointments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Receptionist,Doctor")]
        public async Task<IActionResult> Create([Bind("PatientId,DoctorId,AppointmentDate,AppointmentTime,Reason,Notes")] Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    bool isAvailable = await _appointmentService.IsTimeSlotAvailableAsync(
                        appointment.DoctorId, 
                        appointment.AppointmentTime ?? DateTime.UtcNow);

                    if (!isAvailable)
                    {
                        ModelState.AddModelError("AppointmentTime", "This time slot is not available. Please select another time.");
                    }
                    else
                    {
                        await _appointmentService.CreateAppointmentAsync(appointment);
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error creating appointment: {ex.Message}");
                }
            }

            ViewBag.Patients = await _patientService.GetAllPatientsAsync();
            ViewBag.Doctors = await _doctorService.GetAllDoctorsAsync();
            return View(appointment);
        }

        // GET: Appointments/Edit/5
        [Authorize(Roles = "Admin,Receptionist,Doctor")]
        public async Task<IActionResult> Edit(int id)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }

            ViewBag.Patients = await _patientService.GetAllPatientsAsync();
            ViewBag.Doctors = await _doctorService.GetAllDoctorsAsync();
            return View(appointment);
        }

        // POST: Appointments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Receptionist,Doctor")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,PatientId,DoctorId,AppointmentDate,AppointmentTime,Status,Reason,Notes")] Appointment appointment)
        {
            if (id != appointment.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _appointmentService.UpdateAppointmentAsync(appointment);
                    return RedirectToAction(nameof(Details), new { id = id });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error updating appointment: {ex.Message}");
                }
            }

            ViewBag.Patients = await _patientService.GetAllPatientsAsync();
            ViewBag.Doctors = await _doctorService.GetAllDoctorsAsync();
            return View(appointment);
        }

        // GET: Appointments/Cancel/5
        [Authorize(Roles = "Admin,Receptionist,Doctor")]
        public async Task<IActionResult> Cancel(int id)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }
            return View(appointment);
        }

        // POST: Appointments/Cancel/5
        [HttpPost, ActionName("Cancel")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Receptionist,Doctor")]
        public async Task<IActionResult> CancelConfirmed(int id)
        {
            try
            {
                await _appointmentService.CancelAppointmentAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error cancelling appointment: {ex.Message}";
                return RedirectToAction(nameof(Details), new { id = id });
            }
        }

        // GET: Appointments/Reschedule/5
        [Authorize(Roles = "Admin,Receptionist,Doctor")]
        public async Task<IActionResult> Reschedule(int id)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }
            return View(appointment);
        }

        // POST: Appointments/Reschedule/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Receptionist,Doctor")]
        public async Task<IActionResult> RescheduleConfirmed(int id, DateTime newDate, string reason)
        {
            try
            {
                await _appointmentService.RescheduleAppointmentAsync(id, newDate, reason);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error rescheduling appointment: {ex.Message}";
                return RedirectToAction(nameof(Reschedule), new { id = id });
            }
        }

        // GET: Appointments/PatientAppointments/5
        public async Task<IActionResult> PatientAppointments(int patientId)
        {
            var appointments = await _appointmentService.GetAppointmentsByPatientAsync(patientId);
            ViewBag.PatientId = patientId;
            return View(appointments);
        }

        // GET: Appointments/DoctorAppointments/5
        public async Task<IActionResult> DoctorAppointments(int doctorId)
        {
            var appointments = await _appointmentService.GetAppointmentsByDoctorAsync(doctorId);
            ViewBag.DoctorId = doctorId;
            return View(appointments);
        }
    }
}
