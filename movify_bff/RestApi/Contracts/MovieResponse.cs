namespace RestApi.Contracts;

public record MovieResponse(
    string Title,
    string Year,
    string ImdbId,
    string Type,
    string Poster);
