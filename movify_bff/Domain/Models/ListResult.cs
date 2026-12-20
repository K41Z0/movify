namespace Domain.Models;

public class ListResult<T>
{
    public IReadOnlyCollection<T> Search { get; init; } = [];

    public int TotalResults { get; init; }

    public string? ErrorMessage { get; init; }

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);
}
