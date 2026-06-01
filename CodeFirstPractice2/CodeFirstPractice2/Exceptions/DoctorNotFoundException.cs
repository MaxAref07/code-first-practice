namespace CodeFirstPractice2.Exceptions;

public class DoctorNotFoundException : Exception
{
    public DoctorNotFoundException() : base("Doctor not found") {}
    public DoctorNotFoundException(int doctorId) : base($"Doctor with id {doctorId} not found")
    {}
}