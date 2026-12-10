using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDesk.Web.Models;

[Table("ticket_updates")]
public class TicketUpdate
{
    [Key]
    [Column("update_id")]
    public int UpdateId { get; set; }

    [Column("ticket_id")]
    public int TicketId { get; set; }

    [Required, StringLength(120)]
    [Column("author_name")]
    public string AuthorName { get; set; } = string.Empty;

    [Required, StringLength(30)]
    [Column("update_type")]
    public string UpdateType { get; set; } = "Comment";

    [Required]
    [Column("notes")]
    public string Notes { get; set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public SupportTicket? Ticket { get; set; }
} 