namespace SmartNova.Infrastructure.Models;

public sealed class FamilySituationEntity
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public int MaritalStatus { get; set; }
    public int Children { get; set; }
    public int Dependants { get; set; }
}
