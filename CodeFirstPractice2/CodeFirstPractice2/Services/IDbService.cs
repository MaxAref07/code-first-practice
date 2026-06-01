using CodeFirstPractice2.DTOs;
using CodeFirstPractice2.Models;

namespace CodeFirstPractice2.Services;

public interface IDbService
{
    public Task<DoctorDto> GetDoctor(int doctorId);
    public Task CreateAppointment(CreateAppointmentDto createAppointmentDto);
    public Task UpdateAppointment(int appointmentId, UpdateAppointmentDto updateAppointmentDto);
    public Task DeletePatient(int id);
}