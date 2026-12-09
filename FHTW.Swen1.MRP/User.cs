using System.Security;
using System.Security.Cryptography;

namespace FHTW.Swen1.MRP;

public sealed class User : Atom<User>, IAtom, _IAtom
{
    internal string? _Passwd = null;
    private int _id;
    public int Id => _id;
    public User() { }

    protected override object _ObjectID
    {
        get { return _id; }
        set { _id = Convert.ToInt32(value); }
    }

    protected override void _CheckEditingSession(EditState state)
    {
        if (state == EditState.Saving && _id == 0 && _EditingSession is null) { return; }

        base._CheckEditingSession(state);

        if (state == EditState.Saving || state == EditState.Deleting)
        {
            if (_EditingSession!.UserName != UserName)
            {
                throw new SecurityException("User is not allowed to modify this user.");
            }
        }
    }

    public string UserName
    {
        get; set;
    } = string.Empty;

    public void SetPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Password can not be empty.");

        _Passwd = password;
    }

    internal static string? _HashPassword(string userName, string password)
    {
        if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password)) { return null; }

        byte[] salt = RandomNumberGenerator.GetBytes(16);

        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            100000,
            HashAlgorithmName.SHA256,
            32);

        return Convert.ToBase64String(salt) + "." + Convert.ToBase64String(hash);
    }

    internal static bool _VerifyPassword(string password, string storedHash)
    {
        string[] parts = storedHash.Split('.');

        if (parts.Length != 2)
            return false;

        try
        {
            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expectedHash = Convert.FromBase64String(parts[1]);

            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                100000,
                HashAlgorithmName.SHA256,
                32);

            return CryptographicOperations.FixedTimeEquals(
                actualHash, expectedHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}