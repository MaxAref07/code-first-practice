namespace CodeFirstPractice2.Exceptions;

public class AppointmentCollisionException : Exception
{
    public AppointmentCollisionException(string subject) : base($"{subject} already has an appointment for a given time")
    {
    }
}