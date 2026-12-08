namespace SmartNova.Application.Ports;

public interface ICompanyScopeProvider
{
    Guid CurrentCompanyId { get; }
    string CurrentUserId { get; }
}
