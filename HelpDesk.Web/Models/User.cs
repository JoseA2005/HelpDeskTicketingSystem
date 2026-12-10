using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDesk.Web.Models;

[Table("users")]
public class User
{
    [Key]
    [Column("user_id")]
    public int UserId { get; set; }

    [Required, StringLength(120)]
    [Column("full_name")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(255)]
    [Column("password_hash")]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, StringLength(100)]
    [Column("department")]
    public string Department { get; set; } = string.Empty;

    [Required, StringLength(30)]
    [Column("role")]
    public string Role { get; set; } = "Employee";

    [Column("is_active")]
    public bool IsActive { get; set; } = true;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
} 