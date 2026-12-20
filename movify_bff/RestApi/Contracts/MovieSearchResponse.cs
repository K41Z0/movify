using System.Text.Json.Serialization;

namespace RestApi.Contracts;

public sealed class MovieSearchResponse
{
    [JsonPropertyOrder(-4)]
    [JsonPropertyName("search")]
    public required IReadOnlyCollection<MovieResponse> Search { get; init; }

    [JsonPropertyOrder(-3)]
    [JsonPropertyName("totalResults")]
    public int TotalResults { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyOrder(-2)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    [JsonPropertyOrder(-1)]
    [JsonPropertyName("hasError")]
    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);
}
