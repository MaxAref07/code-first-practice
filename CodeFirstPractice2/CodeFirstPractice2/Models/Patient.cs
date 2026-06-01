using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirstPractice2.Models;

public class Patient
{
    [Key]
    public int Id { get; set; }
    [MaxLength(50)]
    [Required]
    public string FirstName { get; set; } = string.Empty;
    [MaxLength(100)]
    [Required]
    public string LastName { get; set; } = string.Empty;
    [Column(TypeName = "date")]
    [Required]
    public DateTime DateOfBirth { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = [];
}