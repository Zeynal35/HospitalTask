using HospitalTask.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace HospitalTask.Data.Contexts;

public class AppDbContext:DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
        "Server=DESKTOP-7BDCQE5\\SQLEXPRESS;Database=HospitalTask;Integrated Security=True;TrustServerCertificate=True;");
    }

        public DbSet<Patient> Patients { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Appoinment> Appointments { get; set; }
    public DbSet<AppointmentLog> AppointmentLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Appoinment>()
            .HasOne(a => a.Patient)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PatientId);

        modelBuilder.Entity<Appoinment>()
            .HasOne(a => a.Doctor)
            .WithMany(d => d.Appointments)
            .HasForeignKey(a => a.DoctorId);
    }
}
    

