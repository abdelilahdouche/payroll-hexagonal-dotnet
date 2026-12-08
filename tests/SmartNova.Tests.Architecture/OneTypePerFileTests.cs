using System.Text.RegularExpressions;

namespace SmartNova.Tests.Architecture;

/// <summary>One type per file, nested types included: a file is named after the only type it declares.</summary>
public partial class OneTypePerFileTests
{
    [GeneratedRegex(
        @"^\s*(?:(?:public|internal|private|protected|sealed|abstract|static|partial|readonly|file)\s+)*(?:class|record(?:\s+struct)?|struct|interface|enum)\s+(\w+)",
        RegexOptions.Multiline
    )]
    private static partial Regex Declaration();

    public static TheoryData<string> Projects =>
        new() { "SmartNova.Domain", "SmartNova.Application", "SmartNova.Infrastructure", "SmartNova.Api" };

    [Theory]
    [MemberData(nameof(Projects))]
    public void Every_source_file_declares_one_type_named_like_the_file(string project)
    {
        var offenders = new List<string>();
        foreach (var file in SolutionLayout.SourceFiles(project))
        {
            var types = Declaration().Matches(File.ReadAllText(file)).Select(m => m.Groups[1].Value).ToList();
            var name = Path.GetFileNameWithoutExtension(file);
            if (types.Count > 1 || (types.Count == 1 && types[0] != name))
                offenders.Add($"{Path.GetRelativePath(SolutionLayout.SourceFolder, file)}: {string.Join(", ", types)}");
        }

        Assert.Empty(offenders);
    }
}
