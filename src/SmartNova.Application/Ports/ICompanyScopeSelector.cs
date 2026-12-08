namespace SmartNova.Application.Ports;

/// <summary>Switches the company ("dossier") every scoped repository and use case works on.</summary>
public interface ICompanyScopeSelector
{
    void Select(Guid companyId);
}
