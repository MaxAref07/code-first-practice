namespace CodeFirstPractice2.Exceptions;

public class PatientNotFoundException : Exception
{
    public PatientNotFoundException() : base("Patient not found") {}
    public PatientNotFoundException(int patientId) : base($"Patient with id {patientId} not found")
    {}
}