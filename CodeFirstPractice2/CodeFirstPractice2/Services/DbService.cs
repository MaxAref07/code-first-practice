using System.Runtime.InteropServices.JavaScript;
using CodeFirstPractice2.Data;
using CodeFirstPractice2.DTOs;
using CodeFirstPractice2.Exceptions;
using CodeFirstPractice2.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstPractice2.Services;

public class DbService(AppDbContext dbContext) : IDbService
{
    public async Task<DoctorDto> GetDoctor(int doctorId)
    {
        var doctor = await dbContext.Doctors.Select(d => new DoctorDto()
        {
            Id = d.Id,
            FullName = d.FirstName +  " " + d.LastName,
            Specialty = d.Specialty,
            UpcomingAppointments = d.Appointments.Where(x => x.AppointmentDate > DateTime.Now).Select(a => new AppointmentDto()
            {
                AppointmentId = a.Id,
                Date = a.AppointmentDate,
                PatientName = a.Patient.FirstName + " " + a.Patient.LastName,
                Reason = a.Reason
            }).ToList()
        }).FirstOrDefaultAsync(x => x.Id == doctorId);

        if (doctor is null)
            throw new DoctorNotFoundException(doctorId);
        
        return doctor;
    }

    public async Task CreateAppointment(CreateAppointmentDto createAppointmentDto)
    {
        if (!await dbContext.Patients.AnyAsync(p => p.Id == createAppointmentDto.PatientId))
            throw new PatientNotFoundException(createAppointmentDto.PatientId);
        if (!await dbContext.Doctors.AnyAsync(p => p.Id == createAppointmentDto.DoctorId))
            throw new DoctorNotFoundException(createAppointmentDto.DoctorId);
        if (createAppointmentDto.AppointmentDate <= DateTime.Now)
            throw new InvalidDateException();
        if (await dbContext.Appointments.AnyAsync(x => x.DoctorId == createAppointmentDto.DoctorId && x.AppointmentDate == createAppointmentDto.AppointmentDate))
            throw new AppointmentCollisionException("Doctor");
        
        await dbContext.Appointments.AddAsync(new Appointment()
        {
            AppointmentDate = createAppointmentDto.AppointmentDate,
            DoctorId = createAppointmentDto.DoctorId,
            PatientId = createAppointmentDto.PatientId,
            Reason = createAppointmentDto.Reason
        });
        
        await dbContext.SaveChangesAsync();
    }

    public async Task UpdateAppointment(int appointmentId, UpdateAppointmentDto updateAppointmentDto)
    {
        var appointment = await dbContext.Appointments.Where(x => x.Id == appointmentId).FirstOrDefaultAsync();
        
        if (appointment is null)
            throw new AppointmentNotFoundException(appointmentId);
        
        if (!(updateAppointmentDto.NewDate > DateTime.Now))
            throw new InvalidDateException();
        
        if (await dbContext.Appointments.AnyAsync(x => x.DoctorId == appointment.DoctorId && x.AppointmentDate == updateAppointmentDto.NewDate && x.Id != appointmentId))
            throw new AppointmentCollisionException("Doctor");
        
        appointment.AppointmentDate = updateAppointmentDto.NewDate;
        
        await dbContext.SaveChangesAsync();
    }

    public async Task DeletePatient(int patientId)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync();
        var patient = await dbContext.Patients.Where(x => x.Id == patientId).FirstOrDefaultAsync();
        if (patient is null)
            throw new PatientNotFoundException(patientId);
        if (await dbContext.Appointments.AnyAsync(x => x.PatientId == patientId && x.AppointmentDate > DateTime.Now))
            throw new AppointmentCollisionException("Patient");
        
        var relatedPatients = dbContext.Appointments.Where(x => x.PatientId == patientId).ToList();
        dbContext.Appointments.RemoveRange(relatedPatients);
        dbContext.Patients.Remove(patient);
        await dbContext.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}