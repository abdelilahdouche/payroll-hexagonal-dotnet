namespace SmartNova.Tests.Architecture;

/// <summary>The dependency rule of the hexagonal architecture: the arrows only point towards the domain.</summary>
public class LayerDependencyTests
{
    [Fact]
    public void The_domain_references_no_other_project()
    {
        Assert.Empty(SolutionLayout.ReferencedAssemblies(SolutionLayout.Domain));
    }

    [Fact]
    public void The_application_only_knows_the_domain()
    {
        Assert.Equal(["SmartNova.Domain"], SolutionLayout.ReferencedAssemblies(SolutionLayout.Application));
    }

    [Fact]
    public void The_infrastructure_knows_the_application_and_the_domain_but_not_the_api()
    {
        var references = SolutionLayout.ReferencedAssemblies(SolutionLayout.Infrastructure).ToList();

        Assert.DoesNotContain("SmartNova.Api", references);
        Assert.All(references, r => Assert.Contains(r, new[] { "SmartNova.Domain", "SmartNova.Application" }));
    }

    [Fact]
    public void The_domain_does_not_read_the_clock()
    {
        var offenders = SolutionLayout
            .SourceFiles("SmartNova.Domain")
            .Where(f =>
                File.ReadAllText(f).Contains("DateTime.UtcNow")
                || File.ReadAllText(f).Contains("DateTime.Now")
                || File.ReadAllText(f).Contains("DateTimeOffset.UtcNow")
            )
            .Select(Path.GetFileName);

        Assert.Empty(offenders);
    }
}
