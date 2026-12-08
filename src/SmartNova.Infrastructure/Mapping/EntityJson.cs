using System.Text.Json;

namespace SmartNova.Infrastructure.Mapping;

/// <summary>The JSON columns (value collections, typed inputs, calculation snapshot) all go through these two methods.</summary>
internal static class EntityJson
{
    private static readonly JsonSerializerOptions Options = new();

    public static string? To<T>(T? value)
        where T : class => value is null ? null : JsonSerializer.Serialize(value, Options);

    public static T? From<T>(string? json)
        where T : class => string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<T>(json, Options);
}
