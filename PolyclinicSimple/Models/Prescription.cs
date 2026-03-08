using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolyclinicSimple.Models
{
    [Table("prescriptions")]
    public class Prescription
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("patient_id")]
        public int PatientId { get; set; }

        [Column("doctor_id")]
        public int DoctorId { get; set; }

        [Column("diagnosis")]
        public string? Diagnosis { get; set; }

        [Column("medication")]
        public string Medication { get; set; } = string.Empty;

        [Column("dosage")]
        public string? Dosage { get; set; }

        [Column("instructions")]  // Убедитесь, что имя совпадает с колонкой в БД
        public string? Instructions { get; set; }
    }
}