using CodeFirstPractice2.Models;

namespace CodeFirstPractice2.DTOs;

public class AppointmentDto
{
    public int AppointmentId  { get; set; }
    public DateTime Date { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}