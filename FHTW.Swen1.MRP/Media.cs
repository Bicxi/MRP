
namespace FHTW.Swen1.MRP;

public class Media
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public string MediaType { get; set; } = "";
    public int? ReleaseYear { get; set; }
    public List<string> Genres { get; set; } = new();
    public int AgeRestriction { get; set; }
    public int CreatedBy { get; set; }

    public bool IsValid()
    {
        if (string.IsNullOrWhiteSpace(Title))
            return false;

        if (Title.Length > 150)
            return false;

        if (MediaType == null)
            return false;

        string type = MediaType.ToUpperInvariant();

        if (type != "MOVIE" && type != "SERIES" && type != "GAME")
            return false;

        if (ReleaseYear.HasValue && ReleaseYear.Value <= 0)
            return false;

        if (Genres == null)
            return false;

        if (!new int[] { 0, 6, 12, 16, 18 }.Contains(AgeRestriction))
            return false;

        foreach (string genre in Genres)
        {
            if (string.IsNullOrWhiteSpace(genre))
                return false;
        }

        return true;
    }
}