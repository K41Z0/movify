namespace RestApi.Contracts;

public record MovieDetailsResponse(
    string Title,
    string Year,
    string ImdbId,
    string Type,
    string Poster,
    string Rated,
    string Released,
    string Runtime,
    string Genre,
    string Director,
    string Writer,
    string Actors,
    string Plot,
    string Language,
    string Country,
    string Awards,
    IReadOnlyList<RatingResponse> Ratings,
    string Metascore,
    string ImdbRating,
    string ImdbVotes,
    string Dvd,
    string BoxOffice,
    string Production,
    string Website)
    : MovieResponse(Title, Year, ImdbId, Type, Poster);
