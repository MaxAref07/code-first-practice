using CodeFirstPractice2.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstPractice2.Data;

public class AppDbContext : DbContext
{
    protected AppDbContext() { }
    public AppDbContext(DbContextOptions options)
        : base(options) { }
    
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Appointment> Appointments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Patient>().HasData(new List<Patient>()
        {
            new Patient() { Id = 1, FirstName = "Oleg", LastName = "Suchilin", DateOfBirth = new DateTime(2004, 12, 23) },
            new Patient() { Id = 2, FirstName = "Max", LastName = "Arefiev", DateOfBirth = new DateTime(2007, 2, 2) },
            new Patient() { Id = 3, FirstName = "Masha", LastName = "Bolbot", DateOfBirth = new DateTime(1999, 5, 19) },
        });

        modelBuilder.Entity<Doctor>().HasData(new List<Doctor>()
        {
            new Doctor() { Id = 1, FirstName = "Lil", LastName = "Pump", Specialty = "Therapist", Price = 150.00m },
            new Doctor() { Id = 2, FirstName = "Ken", LastName = "Carson", Specialty = "Surgeon", Price = 300.00m },
            new Doctor() { Id = 3, FirstName = "Kid", LastName = "Cudi", Specialty = "Psychiatrist", Price = 250.00m },
        });

        modelBuilder.Entity<Appointment>().HasData(new List<Appointment>()
        {
            new Appointment() { Id = 1, DoctorId = 1, PatientId = 2, AppointmentDate = new DateTime(2026, 12, 15, 10, 0, 0), Reason = "Regular checkup" },
            new Appointment() { Id = 2, DoctorId = 2, PatientId = 3, AppointmentDate = new DateTime(2027, 2, 3, 14, 30, 0), Reason = "Consultation" },
            new Appointment() { Id = 3, DoctorId = 3, PatientId = 1, AppointmentDate = new DateTime(2026, 9, 10, 11, 15, 0), Reason = "Therapy session" },
        });
    }
}