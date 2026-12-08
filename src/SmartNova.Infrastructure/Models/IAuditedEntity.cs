namespace SmartNova.Infrastructure.Models;

/// <summary>A persisted row whose audit columns are stamped by the DbContext (the domain has no clock).</summary>
public interface IAuditedEntity
{
    DateTime CreatedAt { get; set; }
    DateTime UpdatedAt { get; set; }
    string? CreatedBy { get; set; }
    string? UpdatedBy { get; set; }
}
