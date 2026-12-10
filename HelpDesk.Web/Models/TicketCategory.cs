using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDesk.Web.Models;

[Table("ticket_categories")]
public class TicketCategory
{
    [Key]
    [Column("category_id")]
    public int CategoryId { get; set; }

    [Required, StringLength(80)]
    [Column("category_name")]
    [Display(Name = "Category")]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(255)]
    [Column("description")]
    public string? Description { get; set; }

    [Column("sla_hours")]
    public int SlaHours { get; set; } = 24;
} 