using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GlobalMedicare.Models;
using GlobalMedicare.Services;

namespace GlobalMedicare.Controllers
{
    [Authorize]
    public class MedicalRecordsController : Controller
    {
        private readonly IMedicalRecordService _recordService;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;
        private readonly IAppointmentService _appointmentService;

        public MedicalRecordsController(
            IMedicalRecordService recordService,
            IPatientService patientService,
            IDoctorService doctorService,
            IAppointmentService appointmentService)
        {
            _recordService = recordService;
            _patientService = patientService;
            _doctorService = doctorService;
            _appointmentService = appointmentService;
        }

        // GET: MedicalRecords
        public async Task<IActionResult> Index()
        {
            var records = await _recordService.GetAllRecordsAsync();
            return View(records);
        }

        // GET: MedicalRecords/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var record = await _recordService.GetRecordByIdAsync(id);
            if (record == null)
            {
                return NotFound();
            }
            return View(record);
        }

        // GET: MedicalRecords/Create
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Patients = await _patientService.GetAllPatientsAsync();
            ViewBag.Doctors = await _doctorService.GetAllDoctorsAsync();
            ViewBag.Appointments = await _appointmentService.GetAllAppointmentsAsync();
            return View();
        }

        // POST: MedicalRecords/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Create([Bind("PatientId,DoctorId,AppointmentId,RecordType,Diagnosis,Prescription,LabTests,Symptoms,Treatment,Notes,IsConfidential")] MedicalRecord record)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _recordService.CreateRecordAsync(record);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error creating medical record: {ex.Message}");
                }
            }

            ViewBag.Patients = await _patientService.GetAllPatientsAsync();
            ViewBag.Doctors = await _doctorService.GetAllDoctorsAsync();
            ViewBag.Appointments = await _appointmentService.GetAllAppointmentsAsync();
            return View(record);
        }

        // GET: MedicalRecords/Edit/5
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Edit(int id)
        {
            var record = await _recordService.GetRecordByIdAsync(id);
            if (record == null)
            {
                return NotFound();
            }

            ViewBag.Patients = await _patientService.GetAllPatientsAsync();
            ViewBag.Doctors = await _doctorService.GetAllDoctorsAsync();
            ViewBag.Appointments = await _appointmentService.GetAllAppointmentsAsync();
            return View(record);
        }

        // POST: MedicalRecords/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,PatientId,DoctorId,AppointmentId,RecordType,Diagnosis,Prescription,LabTests,Symptoms,Treatment,Notes,IsConfidential")] MedicalRecord record)
        {
            if (id != record.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _recordService.UpdateRecordAsync(record);
                    return RedirectToAction(nameof(Details), new { id = id });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error updating medical record: {ex.Message}");
                }
            }

            ViewBag.Patients = await _patientService.GetAllPatientsAsync();
            ViewBag.Doctors = await _doctorService.GetAllDoctorsAsync();
            ViewBag.Appointments = await _appointmentService.GetAllAppointmentsAsync();
            return View(record);
        }

        // GET: MedicalRecords/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var record = await _recordService.GetRecordByIdAsync(id);
            if (record == null)
            {
                return NotFound();
            }
            return View(record);
        }

        // POST: MedicalRecords/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _recordService.DeleteRecordAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // GET: MedicalRecords/PatientRecords/5
        public async Task<IActionResult> PatientRecords(int patientId)
        {
            var records = await _recordService.GetRecordsByPatientAsync(patientId);
            ViewBag.PatientId = patientId;
            return View(records);
        }

        // GET: MedicalRecords/DoctorRecords/5
        public async Task<IActionResult> DoctorRecords(int doctorId)
        {
            var records = await _recordService.GetRecordsByDoctorAsync(doctorId);
            ViewBag.DoctorId = doctorId;
            return View(records);
        }

        // GET: MedicalRecords/ByType
        public async Task<IActionResult> ByType(string recordType)
        {
            var records = await _recordService.GetRecordsByTypeAsync(recordType);
            ViewBag.RecordType = recordType;
            return View(nameof(Index), records);
        }
    }
}
