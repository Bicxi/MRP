namespace FHTW.Swen1.MRP;

using System.Security;

public class Media: Atom<Media>, IAtom, _IAtom
{
    private int _id;
    public int Id => _id;
    public Media() { }
    protected override object _ObjectID
    {
        get { return _id; }
        set { _id = Convert.ToInt32(value); }
    }

    protected override void _CheckEditingSession(EditState state)
    {
        if (state == EditState.Saving && _id == 0 && _EditingSession is null)
            return;

        base._CheckEditingSession(state);

        if (state == EditState.Saving || state == EditState.Deleting)
        {
            int userId = Convert.ToInt32(((_IAtom)_EditingSession!.User!).ObjectID);

            if (CreatedBy != userId)
                throw new SecurityException("User is not allowed to modify this media.");
        }
    }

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

        if (ReleaseYear is int year && (year <= 0 || year > DateTime.Now.Year + 1))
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