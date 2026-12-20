using System.Text.Json.Serialization;

namespace Infrastructure.Models;

internal sealed class OmdbRating
{
    [JsonPropertyName("Source")]
    public string? Source { get; init; }

    [JsonPropertyName("Value")]
    public string? Value { get; init; }
}
