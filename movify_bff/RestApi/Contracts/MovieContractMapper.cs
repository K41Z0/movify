using Domain.Dto.Movie;
using Domain.Models;

namespace RestApi.Contracts;

internal static class MovieContractMapper
{
    public static MovieResponse ToResponse(Movie movie) =>
        new(movie.Title, movie.Year, movie.ImdbId, movie.Type, movie.Poster);

    public static MovieDetailsResponse ToResponse(MovieDetails movie) =>
        new(
            movie.Title,
            movie.Year,
            movie.ImdbId,
            movie.Type,
            movie.Poster,
            movie.Rated,
            movie.Released,
            movie.Runtime,
            movie.Genre,
            movie.Director,
            movie.Writer,
            movie.Actors,
            movie.Plot,
            movie.Language,
            movie.Country,
            movie.Awards,
            movie.Ratings.Select(r => new RatingResponse(r.Source, r.Value)).ToArray(),
            movie.Metascore,
            movie.ImdbRating,
            movie.ImdbVotes,
            movie.Dvd,
            movie.BoxOffice,
            movie.Production,
            movie.Website);

    public static MovieSearchResponse ToResponse(ListResult<Movie> result) =>
        new()
        {
            Search = result.Search.Select(ToResponse).ToArray(),
            TotalResults = result.TotalResults,
            ErrorMessage = result.ErrorMessage
        };
}
