namespace CodeFirstPractice2.Exceptions;

public class InvalidDateException : Exception
{
    public  InvalidDateException() : base("Appointment date must be in future")
    {
    }
}