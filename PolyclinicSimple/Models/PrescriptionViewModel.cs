namespace PolyclinicSimple.Models
{
    public class PrescriptionViewModel
    {
        public int Id { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string? Diagnosis { get; set; }
        public string Medication { get; set; } = string.Empty;
        public string? Dosage { get; set; }
        public string? Instructions { get; set; }
    }
}