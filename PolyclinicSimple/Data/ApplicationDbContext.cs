using Microsoft.EntityFrameworkCore;
using PolyclinicSimple.Models;

namespace PolyclinicSimple.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Doctor> Doctors { get; set; } = null!;
        public DbSet<Patient> Patients { get; set; } = null!;
        public DbSet<Appointment> Appointments { get; set; } = null!;
        public DbSet<Prescription> Prescriptions { get; set; } = null!;
        public DbSet<Diagnosis> Diagnoses { get; set; } = null!;  // ЭТА СТРОКА ДОЛЖНА БЫТЬ
        public DbSet<User> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Appointment>().ToTable("appointments");
            modelBuilder.Entity<Doctor>().ToTable("doctors");
            modelBuilder.Entity<Patient>().ToTable("patients");
            modelBuilder.Entity<Prescription>().ToTable("prescriptions");
            modelBuilder.Entity<Diagnosis>().ToTable("diagnoses");  // ЭТА СТРОКА ДОЛЖНА БЫТЬ
            modelBuilder.Entity<User>().ToTable("users");
        }
    }
}