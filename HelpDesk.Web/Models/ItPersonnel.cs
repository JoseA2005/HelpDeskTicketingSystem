using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDesk.Web.Models;

[Table("it_personnel")]
public class ItPersonnel
{
    [Key]
    [Column("technician_id")]
    public int TechnicianId { get; set; }

    [Required, StringLength(120)]
    [Column("full_name")]
    [Display(Name = "Technician Name")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100)]
    [Column("specialization")]
    public string Specialization { get; set; } = string.Empty;

    [Required, StringLength(30)]
    [Column("availability_status")]
    public string AvailabilityStatus { get; set; } = "Available";

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}