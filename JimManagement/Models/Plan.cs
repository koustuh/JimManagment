using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JimManagement.Models;

public class Plan
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    public decimal Price { get; set; }

    public int DurationDays { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public class JimPlan
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int JimId { get; set; }

    [ForeignKey("JimId")]
    public Jim? Jim { get; set; }

    [Required]
    public int PlanId { get; set; }

    [ForeignKey("PlanId")]
    public Plan? Plan { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}