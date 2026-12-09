namespace FHTW.Swen1.MRP.Tests;

public class MediaTests
{
    private Media CreateValidMedia()
    {
        return new Media
        {
            Title = "Inception",
            Description = "Sci-fi thriller",
            MediaType = "MOVIE",
            ReleaseYear = 2010,
            Genres = new List<string> { "sci-fi" },
            AgeRestriction = 12
        };
    }

    [Fact]
    public void ValidMedia_ShouldReturnTrue()
    {
        Media media = CreateValidMedia();
        Assert.True(media.IsValid());
    }

    [Fact]
    public void LowercaseMediaType_ShouldBeValid()
    {
        Media media = CreateValidMedia();
        media.MediaType = "movie";

        Assert.True(media.IsValid());
    }

    [Theory]
    [InlineData("", "Description", "MOVIE", 2010, 12, "sci-fi")]
    [InlineData(" ", "Description", "MOVIE", 2010, 12, "sci-fi")]
    [InlineData("Title", "Description", "BOOK", 2010, 12, "sci-fi")]
    [InlineData("Title", "Description", "", 2010, 12, "sci-fi")]
    [InlineData("Title", "Description", "MOVIE", 3000, 12, "sci-fi")]
    [InlineData("Title", "Description", "MOVIE", 2010, -1, "sci-fi")]
    [InlineData("Title", "Description", "MOVIE", 2010, 19, "sci-fi")]
    [InlineData("Title", "Description", "MOVIE", 2010, 12, "")]
    [InlineData("Title", "Description", "MOVIE", 2010, 12, " ")]
    [InlineData("Title", "Description", "UNKNOWN", 2010, 12, "action")]
    [InlineData("Title", "Description", "MOVIE", 2010, -5, "drama")]
    [InlineData("Title", "Description", "MOVIE", 2010, 25, "drama")]
    public void InvalidMedia_ShouldReturnFalse(
        string title,
        string description,
        string type,
        int year,
        int age,
        string genre)
    {
        Media media = new Media
        {
            Title = title,
            Description = description,
            MediaType = type,
            ReleaseYear = year,
            Genres = new List<string> { genre },
            AgeRestriction = age
        };

        Assert.False(media.IsValid());
    }
}
