using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JimManagement.Models;

public class Attendance
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int JimId { get; set; }

    [ForeignKey("JimId")]
    public Jim? Jim { get; set; }

    [Required]
    public DateTime CheckInTime { get; set; }

    public DateTime? CheckOutTime { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}