using Domain.Repositories.MovieRepository.Props;
using Infrastructure.Interfaces;
using Infrastructure.Models;
using Infrastructure.Options;
using Infrastructure.Repositories;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace RestApi.Text.Infrastructure;

public class MovieRepositoryTests
{
    private const string TestApiKey = "test-api-key";

    private static IOptions<OmdbOptions> CreateOptions() =>
        Options.Create(new OmdbOptions
        {
            Url = "https://www.omdbapi.com/",
            ApiKey = TestApiKey
        });

    [Fact]
    public async Task GetByIdAsync_OmdbReturnsTrue_ReturnsMappedMovieDetails()
    {
        var dataSource = new Mock<IHttpDataSource>();
        Uri? capturedUri = null;
        dataSource
            .Setup(ds => ds.GetAsync<OmdbMovieDetailsResponse>(It.IsAny<Uri>(), It.IsAny<CancellationToken>()))
            .Callback<Uri, CancellationToken>((uri, _) => capturedUri = uri)
            .ReturnsAsync(new OmdbMovieDetailsResponse
            {
                Title = "Inception",
                Year = "2010",
                ImdbId = "tt1375666",
                Type = "movie",
                Poster = "https://example.com/inception.jpg",
                Response = "True"
            });

        var repository = new MovieRepository(dataSource.Object, CreateOptions());

        var result = await repository.GetByIdAsync("tt1375666", CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("Inception", result.Title);
        Assert.Equal("tt1375666", result.ImdbId);
        Assert.NotNull(capturedUri);
        Assert.Contains($"apikey={TestApiKey}", capturedUri.ToString());
    }

    [Fact]
    public async Task GetByIdAsync_OmdbReturnsFalse_ReturnsNull()
    {
        var dataSource = new Mock<IHttpDataSource>();
        dataSource
            .Setup(ds => ds.GetAsync<OmdbMovieDetailsResponse>(It.IsAny<Uri>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new OmdbMovieDetailsResponse
            {
                Response = "False",
                Error = "Incorrect IMDb ID."
            });

        var repository = new MovieRepository(dataSource.Object, CreateOptions());

        var result = await repository.GetByIdAsync("tt9999999", CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task SearchMoviesAsync_OmdbReturnsTrue_ReturnsMappedListResult()
    {
        var dataSource = new Mock<IHttpDataSource>();
        Uri? capturedUri = null;
        dataSource
            .Setup(ds => ds.GetAsync<OmdbSearchResponse>(It.IsAny<Uri>(), It.IsAny<CancellationToken>()))
            .Callback<Uri, CancellationToken>((uri, _) => capturedUri = uri)
            .ReturnsAsync(new OmdbSearchResponse
            {
                Response = "True",
                TotalResults = "25",
                Search =
                [
                    new OmdbSearchItem
                    {
                        Title = "Interstellar",
                        Year = "2014",
                        ImdbId = "tt0816692",
                        Type = "movie",
                        Poster = "https://example.com/interstellar.jpg"
                    }
                ]
            });

        var repository = new MovieRepository(dataSource.Object, CreateOptions());
        var filter = new MovieFilter { Title = "Interstellar", Page = 1 };

        var result = await repository.SearchMoviesAsync(filter, CancellationToken.None);

        Assert.False(result.HasError);
        Assert.Equal(25, result.TotalResults);
        var movie = Assert.Single(result.Search);
        Assert.Equal("tt0816692", movie.ImdbId);
        Assert.NotNull(capturedUri);
        Assert.Contains($"apikey={TestApiKey}", capturedUri.ToString());
    }

    [Fact]
    public async Task SearchMoviesAsync_OmdbReturnsFalse_ReturnsErrorListResult()
    {
        var dataSource = new Mock<IHttpDataSource>();
        dataSource
            .Setup(ds => ds.GetAsync<OmdbSearchResponse>(It.IsAny<Uri>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new OmdbSearchResponse
            {
                Response = "False",
                Error = "Too many results."
            });

        var repository = new MovieRepository(dataSource.Object, CreateOptions());
        var filter = new MovieFilter { Title = "the", Page = 1 };

        var result = await repository.SearchMoviesAsync(filter, CancellationToken.None);

        Assert.True(result.HasError);
        Assert.Equal("Too many results.", result.ErrorMessage);
        Assert.Empty(result.Search);
        Assert.Equal(0, result.TotalResults);
    }
}
