using System.Text.Json;
using Infrastructure.Mappers;
using Infrastructure.Models;
using Xunit;

namespace RestApi.Text.Infrastructure;

public class OmdbContractTests
{
    private static readonly JsonSerializerOptions WebJsonOptions = new(JsonSerializerDefaults.Web);

    [Fact]
    public void SearchResponse_SuccessJson_DeserializesAndMapsToDomain()
    {
        const string json = """
            {
              "Search": [
                {
                  "Title": "The Matrix",
                  "Year": "1999",
                  "imdbID": "tt0133093",
                  "Type": "movie",
                  "Poster": "https://example.com/matrix.jpg"
                }
              ],
              "totalResults": "148",
              "Response": "True"
            }
            """;

        var dto = JsonSerializer.Deserialize<OmdbSearchResponse>(json, WebJsonOptions);
        Assert.NotNull(dto);
        Assert.True(dto.IsSuccess);

        var domain = OmdbMapper.ToDomain(dto);

        Assert.False(domain.HasError);
        Assert.Null(domain.ErrorMessage);
        Assert.Equal(148, domain.TotalResults);
        var movie = Assert.Single(domain.Search);
        Assert.Equal("The Matrix", movie.Title);
        Assert.Equal("1999", movie.Year);
        Assert.Equal("tt0133093", movie.ImdbId);
        Assert.Equal("movie", movie.Type);
        Assert.Equal("https://example.com/matrix.jpg", movie.Poster);
    }

    [Fact]
    public void SearchResponse_ErrorJson_DeserializesOmdbErrorAndMapsToDomain()
    {
        const string json = """
            {
              "Response": "False",
              "Error": "Movie not found!"
            }
            """;

        var dto = JsonSerializer.Deserialize<OmdbSearchResponse>(json, WebJsonOptions);
        Assert.NotNull(dto);
        Assert.False(dto.IsSuccess);

        var domain = OmdbMapper.ToDomain(dto);

        Assert.True(domain.HasError);
        Assert.Equal("Movie not found!", domain.ErrorMessage);
        Assert.Empty(domain.Search);
        Assert.Equal(0, domain.TotalResults);
    }

    [Fact]
    public void SearchResponse_NonNumericTotalResults_MapsTotalResultsToZero()
    {
        const string json = """
            {
              "Search": [],
              "totalResults": "N/A",
              "Response": "True"
            }
            """;

        var dto = JsonSerializer.Deserialize<OmdbSearchResponse>(json, WebJsonOptions);
        Assert.NotNull(dto);

        var domain = OmdbMapper.ToDomain(dto);

        Assert.False(domain.HasError);
        Assert.Equal(0, domain.TotalResults);
        Assert.Empty(domain.Search);
    }

    [Fact]
    public void MovieDetailsResponse_SuccessJson_DeserializesAndMapsToDomain()
    {
        const string json = """
            {
              "Title": "The Matrix",
              "Year": "1999",
              "Rated": "R",
              "Released": "31 Mar 1999",
              "Runtime": "136 min",
              "Genre": "Action, Sci-Fi",
              "Director": "Lana Wachowski, Lilly Wachowski",
              "Writer": "Lilly Wachowski, Lana Wachowski",
              "Actors": "Keanu Reeves, Laurence Fishburne",
              "Plot": "A computer hacker learns about the true nature of reality.",
              "Language": "English",
              "Country": "United States",
              "Awards": "Won 4 Oscars.",
              "Poster": "https://example.com/matrix.jpg",
              "Ratings": [
                { "Source": "Internet Movie Database", "Value": "8.7/10" },
                { "Source": "Rotten Tomatoes", "Value": "83%" }
              ],
              "Metascore": "73",
              "imdbRating": "8.7",
              "imdbVotes": "2,000,000",
              "imdbID": "tt0133093",
              "Type": "movie",
              "DVD": "N/A",
              "BoxOffice": "$172,076,928",
              "Production": "N/A",
              "Website": "N/A",
              "Response": "True"
            }
            """;

        var dto = JsonSerializer.Deserialize<OmdbMovieDetailsResponse>(json, WebJsonOptions);
        Assert.NotNull(dto);
        Assert.True(dto.IsSuccess);

        var details = OmdbMapper.ToDomain(dto);

        Assert.NotNull(details);
        Assert.Equal("The Matrix", details.Title);
        Assert.Equal("tt0133093", details.ImdbId);
        Assert.Equal("R", details.Rated);
        Assert.Equal("N/A", details.Dvd);
        Assert.Equal(2, details.Ratings.Count);
        Assert.Equal("Internet Movie Database", details.Ratings[0].Source);
        Assert.Equal("8.7/10", details.Ratings[0].Value);
    }

    [Fact]
    public void MovieDetailsResponse_ErrorJson_MapsToNull()
    {
        const string json = """
            {
              "Response": "False",
              "Error": "Incorrect IMDb ID."
            }
            """;

        var dto = JsonSerializer.Deserialize<OmdbMovieDetailsResponse>(json, WebJsonOptions);
        Assert.NotNull(dto);
        Assert.False(dto.IsSuccess);

        var details = OmdbMapper.ToDomain(dto);

        Assert.Null(details);
    }
}
