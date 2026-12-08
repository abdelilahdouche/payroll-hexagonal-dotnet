using Microsoft.EntityFrameworkCore;
using SmartNova.Api.ErrorHandling;

namespace SmartNova.Tests.Api;

/// <summary>One translator knows one kind of failure: each answers for its own and for nothing else.</summary>
public class ExceptionTranslationTests
{
    [Fact]
    public void A_business_rule_is_a_400_with_its_message()
    {
        var problem = new DomainExceptionTranslator().Translate(new DomainException("The period is closed."));

        Assert.Equal(new ProblemInfo(400, "The period is closed."), problem);
    }

    [Fact]
    public void A_stale_version_is_a_409()
    {
        var problem = new ConcurrencyExceptionTranslator().Translate(new DbUpdateConcurrencyException());

        Assert.Equal(409, problem!.StatusCode);
        Assert.Contains("modified in the meantime", problem.Detail);
    }

    [Fact]
    public void A_unique_index_refusal_is_a_409_but_a_stale_version_is_left_to_its_own_translator()
    {
        var translator = new UniqueConstraintExceptionTranslator();

        Assert.Equal(409, translator.Translate(new DbUpdateException())!.StatusCode);
        Assert.Null(translator.Translate(new DbUpdateConcurrencyException()));
    }

    [Fact]
    public void A_provider_failure_is_a_502()
    {
        var problem = new EmailDeliveryExceptionTranslator().Translate(
            new EmailDeliveryException("Mailjet could not be reached.")
        );

        Assert.Equal(new ProblemInfo(502, "Mailjet could not be reached."), problem);
    }

    [Fact]
    public void Nobody_answers_for_a_failure_they_do_not_know()
    {
        var unknown = new InvalidOperationException("boom");

        Assert.Null(new DomainExceptionTranslator().Translate(unknown));
        Assert.Null(new ConcurrencyExceptionTranslator().Translate(unknown));
        Assert.Null(new UniqueConstraintExceptionTranslator().Translate(unknown));
        Assert.Null(new EmailDeliveryExceptionTranslator().Translate(unknown));
    }
}
