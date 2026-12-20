using System.Text;
using Domain.Dto.Movie;
using Domain.Models;
using Domain.Repositories.MovieRepository;
using Domain.Repositories.MovieRepository.Props;
using Infrastructure.Interfaces;
using Infrastructure.Mappers;
using Infrastructure.Models;
using Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace Infrastructure.Repositories;

public class MovieRepository(IHttpDataSource httpDataSource, IOptions<OmdbOptions> options) : IMovieRepository
{
    private readonly OmdbOptions _options = options.Value;

    public async Task<ListResult<Movie>> SearchMoviesAsync(MovieFilter filter, CancellationToken cancellationToken)
    {
        var uri = BuildSearchUri(filter);
        var response = await httpDataSource.GetAsync<OmdbSearchResponse>(uri, cancellationToken);

        return OmdbMapper.ToDomain(response);
    }

    public async Task<MovieDetails?> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        var query = BaseQueryBuilder().Append($"&i={id}");
        var uri = new Uri(query.ToString(), UriKind.Relative);
        var response = await httpDataSource.GetAsync<OmdbMovieDetailsResponse>(uri, cancellationToken);

        return OmdbMapper.ToDomain(response);
    }

    private StringBuilder BaseQueryBuilder()
    {
        return new StringBuilder($"?apikey={_options.ApiKey}");
    }

    private Uri BuildSearchUri(MovieFilter filter)
    {
        var queryStringBuilder = BaseQueryBuilder()
            .Append($"&s={filter.Title}")
            .Append($"&page={filter.Page}");

        if (filter.Year.HasValue) queryStringBuilder.Append($"&y={filter.Year}");

        if (!string.IsNullOrWhiteSpace(filter.Type)) queryStringBuilder.Append($"&t={filter.Type}");

        return new Uri(queryStringBuilder.ToString(), UriKind.Relative);
    }
}
