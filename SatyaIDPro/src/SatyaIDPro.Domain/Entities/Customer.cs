using SatyaIDPro.Domain.Enums;

namespace SatyaIDPro.Domain.Entities;

/// <summary>Represents a customer record stored in the database.</summary>
public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Address { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string? Remarks { get; set; }

    // Navigation
    public ICollection<PrintJob> PrintJobs { get; set; } = new List<PrintJob>();
}
