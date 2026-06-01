using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirstPractice2.Models;

public class Doctor
{
    [Key]
    public int Id { get; set; }
    [MaxLength(50)]
    [Required]
    public string FirstName { get; set; } = string.Empty;
    [MaxLength(100)]
    [Required]
    public string LastName { get; set; } = string.Empty;
    [MaxLength(100)]
    [Required]
    public string Specialty { get; set; } = string.Empty;
    [Column(TypeName = "numeric(10,2)")]
    public decimal Price { get; set; }
    
    public ICollection<Appointment> Appointments { get; set; } = [];
}