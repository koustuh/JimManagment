using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JimManagement.Models;

public class Fee
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int JimId { get; set; }

    [ForeignKey("JimId")]
    public Jim? Jim { get; set; }

    [Required]
    public decimal Amount { get; set; }

    public DateTime DueDate { get; set; }

    public DateTime? PaidDate { get; set; }

    public bool IsPaid { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}