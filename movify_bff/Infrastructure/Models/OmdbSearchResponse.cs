using System.Text.Json.Serialization;

namespace Infrastructure.Models;

internal sealed class OmdbSearchResponse
{
    [JsonPropertyName("Search")]
    public IReadOnlyList<OmdbSearchItem>? Search { get; init; }

    [JsonPropertyName("totalResults")]
    public string? TotalResults { get; init; }

    [JsonPropertyName("Response")]
    public string? Response { get; init; }

    [JsonPropertyName("Error")]
    public string? Error { get; init; }

    [JsonIgnore]
    public bool IsSuccess => string.Equals(Response, "True", StringComparison.OrdinalIgnoreCase);
}
