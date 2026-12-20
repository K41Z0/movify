using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Options;

public sealed class OmdbOptions : IValidatableObject
{
    public const string SectionName = "OmDb";

    [Required(AllowEmptyStrings = false)]
    [Url]
    public string Url { get; init; } = string.Empty;

    [Required(AllowEmptyStrings = false)]
    public string ApiKey { get; init; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!Uri.TryCreate(Url, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
        {
            yield return new ValidationResult(
                "OmDb:Url must be a valid HTTPS absolute URL.",
                [nameof(Url)]);
        }

        if (string.IsNullOrWhiteSpace(ApiKey))
        {
            yield return new ValidationResult(
                "OmDb:ApiKey must be provided.",
                [nameof(ApiKey)]);
        }
    }
}
