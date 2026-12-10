using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDesk.Web.Models;

[Table("support_tickets")]
public class SupportTicket
{
    [Key]
    [Column("ticket_id")]
    public int TicketId { get; set; }

    [Required, StringLength(25)]
    [Column("ticket_code")]
    [Display(Name = "Ticket ID")]
    public string TicketCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Subject is required.")]
    [StringLength(180)]
    [Column("subject")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please describe the technical issue.")]
    [Column("description")]
    public string Description { get; set; } = string.Empty;

    [Required, StringLength(20)]
    [Column("priority")]
    public string Priority { get; set; } = "Medium";

    [Required, StringLength(25)]
    [Column("status")]
    public string Status { get; set; } = "Open";

    [Column("user_id")]
    [Display(Name = "Submitted By")]
    public int UserId { get; set; }

    [Column("category_id")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Column("technician_id")]
    [Display(Name = "Assigned Technician")]
    public int? TechnicianId { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [Column("resolved_at")]
    public DateTime? ResolvedAt { get; set; }

    public User? User { get; set; }
    public TicketCategory? Category { get; set; }
    public ItPersonnel? Technician { get; set; }
    public List<TicketUpdate> Updates { get; set; } = new();
} 