namespace SmartNova.Infrastructure.Security;

/// <summary>The company ("dossier") every repository works on. The API registers it per request; a desktop client keeps one for the process.</summary>
public sealed class DefaultCompanyScopeProvider : ICompanyScopeProvider, ICompanyScopeSelector
{
    private readonly object _gate = new();
    private Guid _companyId;

    public Guid CurrentCompanyId
    {
        get
        {
            lock (_gate)
                return _companyId;
        }
    }

    public string CurrentUserId => "system";

    public DefaultCompanyScopeProvider(IConfiguration configuration)
    {
        _companyId =
            Guid.TryParse(configuration["CurrentCompanyId"], out var id) && id != Guid.Empty
                ? id
                : Guid.Parse("00000000-0000-0000-0000-000000000001");
    }

    public void Select(Guid companyId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("A company id is required.", nameof(companyId));
        lock (_gate)
            _companyId = companyId;
    }
}
