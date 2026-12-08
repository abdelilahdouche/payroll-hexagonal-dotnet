namespace SmartNova.Tests.Architecture;

/// <summary>Finds the sources and the assemblies the architecture rules read.</summary>
internal static class SolutionLayout
{
    public static readonly System.Reflection.Assembly Domain = typeof(Employee).Assembly;
    public static readonly System.Reflection.Assembly Application = typeof(ISaveEmployeeUseCase).Assembly;
    public static readonly System.Reflection.Assembly Infrastructure = typeof(SmartNovaDbContext).Assembly;
    public static readonly System.Reflection.Assembly Api = typeof(Program).Assembly;

    public static string SourceFolder { get; } = Path.Combine(Root(), "src");

    public static IEnumerable<string> ReferencedAssemblies(System.Reflection.Assembly assembly) =>
        assembly
            .GetReferencedAssemblies()
            .Select(a => a.Name!)
            .Where(n => n.StartsWith("SmartNova", StringComparison.Ordinal));

    public static IEnumerable<string> SourceFiles(string project) =>
        Directory
            .EnumerateFiles(Path.Combine(SourceFolder, project), "*.cs", SearchOption.AllDirectories)
            .Where(f =>
                !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")
                && !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}")
            );

    private static string Root()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "SmartNova.TechTest.slnx")))
            directory = directory.Parent;
        return directory?.FullName
            ?? throw new InvalidOperationException("SmartNova.TechTest.slnx was not found above the test output.");
    }
}
