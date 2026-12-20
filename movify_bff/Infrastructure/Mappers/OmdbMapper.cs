using System.Globalization;
using Domain.Dto.Movie;
using Domain.Models;
using Infrastructure.Models;

namespace Infrastructure.Mappers;

internal static class OmdbMapper
{
    public static ListResult<Movie> ToDomain(OmdbSearchResponse response)
    {
        if (!response.IsSuccess)
        {
            return new ListResult<Movie>
            {
                Search = [],
                TotalResults = 0,
                ErrorMessage = string.IsNullOrWhiteSpace(response.Error)
                    ? "OMDb returned an unsuccessful response."
                    : response.Error
            };
        }

        var items = response.Search?
            .Select(ToDomain)
            .ToArray() ?? [];

        var totalResults = int.TryParse(
            response.TotalResults,
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out var parsedTotal)
            ? parsedTotal
            : 0;

        return new ListResult<Movie>
        {
            Search = items,
            TotalResults = totalResults
        };
    }

    public static Movie ToDomain(OmdbSearchItem item) =>
        new(
            Title: item.Title ?? string.Empty,
            Year: item.Year ?? string.Empty,
            ImdbId: item.ImdbId ?? string.Empty,
            Type: item.Type ?? string.Empty,
            Poster: item.Poster ?? string.Empty);

    public static MovieDetails? ToDomain(OmdbMovieDetailsResponse response)
    {
        if (!response.IsSuccess)
            return null;

        var ratings = response.Ratings?
            .Select(r => new Rating(r.Source ?? string.Empty, r.Value ?? string.Empty))
            .ToArray() ?? [];

        return new MovieDetails(
            Title: response.Title ?? string.Empty,
            Year: response.Year ?? string.Empty,
            ImdbId: response.ImdbId ?? string.Empty,
            Type: response.Type ?? string.Empty,
            Poster: response.Poster ?? string.Empty,
            Rated: response.Rated ?? string.Empty,
            Released: response.Released ?? string.Empty,
            Runtime: response.Runtime ?? string.Empty,
            Genre: response.Genre ?? string.Empty,
            Director: response.Director ?? string.Empty,
            Writer: response.Writer ?? string.Empty,
            Actors: response.Actors ?? string.Empty,
            Plot: response.Plot ?? string.Empty,
            Language: response.Language ?? string.Empty,
            Country: response.Country ?? string.Empty,
            Awards: response.Awards ?? string.Empty,
            Ratings: ratings,
            Metascore: response.Metascore ?? string.Empty,
            ImdbRating: response.ImdbRating ?? string.Empty,
            ImdbVotes: response.ImdbVotes ?? string.Empty,
            Dvd: response.Dvd ?? string.Empty,
            BoxOffice: response.BoxOffice ?? string.Empty,
            Production: response.Production ?? string.Empty,
            Website: response.Website ?? string.Empty);
    }
}
