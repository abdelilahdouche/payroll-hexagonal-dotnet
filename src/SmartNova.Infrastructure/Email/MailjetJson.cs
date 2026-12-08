using System.Text.Json;
using System.Text.Json.Serialization;

namespace SmartNova.Infrastructure.Email;

/// <summary>The one set of JSON options of the Mailjet exchange: Mailjet's names as they are, nothing written when it is null.</summary>
internal static class MailjetJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNamingPolicy = null,
    };
}
