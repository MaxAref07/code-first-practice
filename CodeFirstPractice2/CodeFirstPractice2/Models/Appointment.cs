using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirstPractice2.Models;

public class Appointment
{
    [Key]
    public int Id { get; set; }
    public DateTime AppointmentDate { get; set; }
    [Required]
    [MaxLength(200)]
    public string Reason { get; set; } = string.Empty;
    [ForeignKey(nameof(Doctor))]
    public int DoctorId { get; set; }
    [ForeignKey(nameof(Patient))]
    public int PatientId { get; set; }
    
    public Doctor Doctor { get; set; } = null!;
    public Patient Patient { get; set; } = null!;
}