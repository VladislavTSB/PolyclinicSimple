using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolyclinicSimple.Models
{
    [Table("appointments")]
    public class Appointment
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("patient_id")]
        public int PatientId { get; set; }

        [Column("doctor_id")]
        public int DoctorId { get; set; }

        [Column("appointment_date")]
        public DateTime AppointmentDate { get; set; }

        [Column("appointment_time")]
        public TimeSpan AppointmentTime { get; set; }

        [Column("status")]
        public string Status { get; set; } = "Запланирован";

        [Column("reason")]
        public string? Reason { get; set; }

        // ПОЛНОСТЬЮ УДАЛЯЕМ навигационные свойства
        // Никаких Patient и Doctor здесь нет
    }
}