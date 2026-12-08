namespace SmartNova.Tests.Architecture;

/// <summary>The naming convention of the use cases: I…UseCase / …UseCase, …Request in, …Response out.</summary>
public class UseCaseConventionTests
{
    private static IEnumerable<Type> Types(string suffix) =>
        SolutionLayout
            .Application.GetTypes()
            .Where(t => t.IsPublic && !t.IsInterface && t.Name.EndsWith(suffix, StringComparison.Ordinal));

    [Fact]
    public void Every_use_case_implements_the_interface_that_carries_its_name()
    {
        var useCases = Types("UseCase").ToList();

        Assert.NotEmpty(useCases);
        Assert.All(useCases, t => Assert.Contains(t.GetInterfaces(), i => i.Name == "I" + t.Name));
    }

    [Fact]
    public void Every_use_case_interface_has_exactly_one_implementation()
    {
        var interfaces = SolutionLayout
            .Application.GetTypes()
            .Where(t => t.IsInterface && t.Name.EndsWith("UseCase", StringComparison.Ordinal));

        Assert.All(interfaces, i => Assert.Single(Types("UseCase"), t => i.IsAssignableFrom(t)));
    }

    [Fact]
    public void A_use_case_has_one_entry_point_taking_a_request_and_returning_a_response()
    {
        foreach (
            var contract in SolutionLayout
                .Application.GetTypes()
                .Where(t => t.IsInterface && t.Name.EndsWith("UseCase", StringComparison.Ordinal))
        )
        {
            var method = Assert.Single(contract.GetMethods());
            Assert.Equal("ExecuteAsync", method.Name);
            Assert.EndsWith("Request", method.GetParameters()[0].ParameterType.Name);
            Assert.Contains("Response", method.ReturnType.GetGenericArguments().Single().ToString());
        }
    }

    [Fact]
    public void Requests_and_responses_expose_no_entity_of_the_domain()
    {
        var contracts = SolutionLayout
            .Application.GetTypes()
            .Where(t => t.Namespace is "SmartNova.Application.Requests" or "SmartNova.Application.Responses");
        var aggregates = SolutionLayout
            .Domain.GetTypes()
            .Where(t => t.Namespace == "SmartNova.Domain.Entities" || t.Namespace == "SmartNova.Domain.ValueObjects")
            .ToHashSet();

        foreach (var contract in contracts)
        {
            var exposed = contract
                .GetProperties()
                .SelectMany(p => Flatten(p.PropertyType))
                .Where(aggregates.Contains)
                .Select(t => $"{contract.Name} exposes {t.Name}");
            Assert.Empty(exposed);
        }
    }

    [Fact]
    public void Request_and_response_types_are_named_after_their_role()
    {
        Assert.All(
            SolutionLayout.Application.GetTypes().Where(t => t.Namespace == "SmartNova.Application.Requests"),
            t => Assert.EndsWith("Request", t.Name)
        );
        Assert.All(
            SolutionLayout.Application.GetTypes().Where(t => t.Namespace == "SmartNova.Application.Responses"),
            t => Assert.EndsWith("Response", t.Name)
        );
    }

    private static IEnumerable<Type> Flatten(Type type) =>
        type.IsGenericType ? type.GetGenericArguments().SelectMany(Flatten).Append(type) : [type];
}
