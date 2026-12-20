using System.Text.Json;
using Domain.Dto.Movie;
using Domain.Models;
using Domain.Repositories.MovieRepository;
using Domain.Repositories.MovieRepository.Props;
using JetBrains.Annotations;
using Microsoft.AspNetCore.Mvc;
using Moq;
using RestApi.Contracts;
using RestApi.Controllers;
using RestApi.Exceptions;
using Xunit;

namespace RestApi.Text.Controllers;

[TestSubject(typeof(MoviesController))]
public class MoviesControllerTest
{
    [Fact]
    public async Task GetMovieById_ValidId_MovieNotFound_ReturnsNotFound()
    {
        var mockRepository = new Mock<IMovieRepository>();
        mockRepository.Setup(repo => repo.GetByIdAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((MovieDetails?)null);
        var controller = new MoviesController(mockRepository.Object);
        const string validId = "tt1234567";

        var result = await controller.GetMovieById(validId);

        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal($"Movie with ID '{validId}' was not found.", notFoundResult.Value);
    }

    [Fact]
    public async Task GetMovieById_InvalidId_ReturnsBadRequest()
    {
        var mockRepository = new Mock<IMovieRepository>();
        var controller = new MoviesController(mockRepository.Object);

        var result = await controller.GetMovieById("invalid");

        Assert.IsType<BadRequestObjectResult>(result.Result);
        mockRepository.Verify(repo => repo.GetByIdAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetMovieById_ValidId_MovieFound_ReturnsOkWithContract()
    {
        var details = new MovieDetails(
            Title: "The Matrix",
            Year: "1999",
            ImdbId: "tt0133093",
            Type: "movie",
            Poster: "https://example.com/matrix.jpg",
            Rated: "R",
            Released: "31 Mar 1999",
            Runtime: "136 min",
            Genre: "Action, Sci-Fi",
            Director: "Wachowskis",
            Writer: "Wachowskis",
            Actors: "Keanu Reeves",
            Plot: "Plot",
            Language: "English",
            Country: "USA",
            Awards: "4 Oscars",
            Ratings: [new Rating("IMDb", "8.7/10")],
            Metascore: "73",
            ImdbRating: "8.7",
            ImdbVotes: "2,000,000",
            Dvd: "N/A",
            BoxOffice: "$172M",
            Production: "N/A",
            Website: "N/A");

        var mockRepository = new Mock<IMovieRepository>();
        mockRepository.Setup(repo => repo.GetByIdAsync("tt0133093", It.IsAny<CancellationToken>()))
            .ReturnsAsync(details);
        var controller = new MoviesController(mockRepository.Object);

        var result = await controller.GetMovieById("tt0133093");

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<MovieDetailsResponse>(okResult.Value);
        Assert.Equal("The Matrix", response.Title);
        Assert.Equal("tt0133093", response.ImdbId);
        Assert.Single(response.Ratings);
    }

    [Fact]
    public async Task SearchMovies_ValidTitle_ReturnsOkWithExpectedJsonContract()
    {
        var mockRepository = new Mock<IMovieRepository>();
        mockRepository.Setup(repo => repo.SearchMoviesAsync(It.IsAny<MovieFilter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ListResult<Movie>
            {
                Search = [new Movie("The Matrix", "1999", "tt0133093", "movie", "https://example.com/matrix.jpg")],
                TotalResults = 1
            });
        var controller = new MoviesController(mockRepository.Object);

        var result = await controller.SearchMovies("Matrix");

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<MovieSearchResponse>(okResult.Value);
        Assert.False(response.HasError);
        Assert.Equal(1, response.TotalResults);
        Assert.Single(response.Search);

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        using var doc = JsonDocument.Parse(json);
        Assert.True(doc.RootElement.TryGetProperty("search", out _));
        Assert.True(doc.RootElement.TryGetProperty("totalResults", out var totalProp));
        Assert.Equal(1, totalProp.GetInt32());
        Assert.True(doc.RootElement.TryGetProperty("hasError", out var hasErrorProp));
        Assert.False(hasErrorProp.GetBoolean());
        Assert.False(doc.RootElement.TryGetProperty("errorMessage", out _));
    }

    [Fact]
    public async Task SearchMovies_RepositoryReturnsError_ThrowsNotFoundException()
    {
        var mockRepository = new Mock<IMovieRepository>();
        mockRepository.Setup(repo => repo.SearchMoviesAsync(It.IsAny<MovieFilter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ListResult<Movie>
            {
                ErrorMessage = "Movie not found!"
            });
        var controller = new MoviesController(mockRepository.Object);

        var ex = await Assert.ThrowsAsync<NotFoundException>(() => controller.SearchMovies("NonExistentMovie"));
        Assert.Equal("Movie not found!", ex.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("a")]
    public async Task SearchMovies_InvalidTitle_ReturnsBadRequest(string title)
    {
        var mockRepository = new Mock<IMovieRepository>();
        var controller = new MoviesController(mockRepository.Object);

        var result = await controller.SearchMovies(title);

        Assert.IsType<BadRequestObjectResult>(result.Result);
        mockRepository.Verify(
            repo => repo.SearchMoviesAsync(It.IsAny<MovieFilter>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
