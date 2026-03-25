namespace GlobalMedicare.Models
{
    public class MedicalRecord
    {
        public int Id { get; set; }
        public string RecordType { get; set; } = string.Empty; // Diagnosis, Prescription, Lab Result, etc.
        public string Diagnosis { get; set; } = string.Empty;
        public string? Prescription { get; set; }
        public string? LabTests { get; set; }
        public string? Symptoms { get; set; }
        public string? Treatment { get; set; }
        public string? Notes { get; set; }
        public string? DocumentFileUrl { get; set; }
        public string? DocumentFileName { get; set; }
        public DateTime RecordDate { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsConfidential { get; set; } = false;

        // Foreign Keys
        public int PatientId { get; set; }
        public Patient? Patient { get; set; }

        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public int? AppointmentId { get; set; }
        public Appointment? Appointment { get; set; }
    }
}
