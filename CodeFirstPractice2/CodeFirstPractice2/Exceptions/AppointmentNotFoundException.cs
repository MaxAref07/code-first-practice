namespace CodeFirstPractice2.Exceptions;

public class AppointmentNotFoundException : Exception
{
    public AppointmentNotFoundException() : base("Appointment not found") {}
    public AppointmentNotFoundException(int appointmentId) : base($"Appointment with id {appointmentId} not found")
    {}
}