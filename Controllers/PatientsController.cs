using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GlobalMedicare.Models;
using GlobalMedicare.Services;

namespace GlobalMedicare.Controllers
{
    [Authorize]
    public class PatientsController : Controller
    {
        private readonly IPatientService _patientService;
        private readonly IAppointmentService _appointmentService;
        private readonly IMedicalRecordService _recordService;

        public PatientsController(
            IPatientService patientService,
            IAppointmentService appointmentService,
            IMedicalRecordService recordService)
        {
            _patientService = patientService;
            _appointmentService = appointmentService;
            _recordService = recordService;
        }

        // GET: Patients
        public async Task<IActionResult> Index()
        {
            var patients = await _patientService.GetAllPatientsAsync();
            return View(patients);
        }

        // GET: Patients/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var patient = await _patientService.GetPatientByIdAsync(id);
            if (patient == null)
            {
                return NotFound();
            }

            ViewBag.Appointments = await _appointmentService.GetAppointmentsByPatientAsync(id);
            ViewBag.MedicalRecords = await _recordService.GetRecordsByPatientAsync(id);

            return View(patient);
        }

        // GET: Patients/Create
        [Authorize(Roles = "Admin,Receptionist")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Patients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Receptionist")]
        public async Task<IActionResult> Create([Bind("FirstName,LastName,Age,Gender,Email,PhoneNumber,Address,City,PostalCode,BloodType,Allergies,EmergencyContactName,EmergencyContactPhone,DateOfBirth")] Patient patient)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _patientService.CreatePatientAsync(patient);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error creating patient: {ex.Message}");
                }
            }
            return View(patient);
        }

        // GET: Patients/Edit/5
        [Authorize(Roles = "Admin,Receptionist")]
        public async Task<IActionResult> Edit(int id)
        {
            var patient = await _patientService.GetPatientByIdAsync(id);
            if (patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }

        // POST: Patients/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Receptionist")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FirstName,LastName,Age,Gender,Email,PhoneNumber,Address,City,PostalCode,PatientId,BloodType,Allergies,EmergencyContactName,EmergencyContactPhone,DateOfBirth")] Patient patient)
        {
            if (id != patient.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _patientService.UpdatePatientAsync(patient);
                    return RedirectToAction(nameof(Details), new { id = id });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error updating patient: {ex.Message}");
                }
            }
            return View(patient);
        }

        // GET: Patients/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var patient = await _patientService.GetPatientByIdAsync(id);
            if (patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }

        // POST: Patients/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _patientService.DeletePatientAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // GET: Patients/Search
        public async Task<IActionResult> Search(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                return RedirectToAction(nameof(Index));
            }

            var patients = await _patientService.SearchPatientsAsync(searchTerm);
            ViewBag.SearchTerm = searchTerm;
            return View(nameof(Index), patients);
        }
    }
}
