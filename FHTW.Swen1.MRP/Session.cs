using FHTW.Swen1.MRP.Repositories;
using System.Security.Cryptography;
using System.Text;

namespace FHTW.Swen1.MRP;



public sealed class Session
{
    private static readonly TimeSpan _SESSION_DURATION = TimeSpan.FromHours(24);

    private Session(string token, User? user)
    {
        Token = token;
        User = user;
        ExpiresAt = DateTime.UtcNow.Add(_SESSION_DURATION);
    }

    private Session(string token, User? user, DateTime expiresAt)
    {
        Token = token;
        User = user;
        ExpiresAt = expiresAt;
    }

    public static Session Create(string userName, string password)
    {
        User? user = ((UserRepository)User._Repository).LogonUser(userName, password);

        byte[] tokenBytes = RandomNumberGenerator.GetBytes(32);
        string token = Convert.ToBase64String(tokenBytes);

        Session session = new(token, user);

        if (user is not null)
        {
            SessionRepository.Save(
                _HashToken(token),
                Convert.ToInt32(((_IAtom)user).ObjectID),
                session.ExpiresAt);
        }

        return session;
    }


    public static Session? Get(string token)
    {
        if(string.IsNullOrWhiteSpace(token))
            return null;

        int? userId = SessionRepository.GetUserId(_HashToken(token));

        if (userId == null)
            return null;

        User? user = User._Repository.Get(userId.Value);

        if (user == null)
            return null;

        return new Session(token, user, DateTime.UtcNow.Add(_SESSION_DURATION));
    }

    private static string _HashToken(string token)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));

        return Convert.ToHexString(hash);
    }
    public string Token { get; }
    public User? User { get; private set; }
    public DateTime ExpiresAt { get; }
    public string? UserName
    {
        get { return User?.UserName; }
    }

    public bool Valid
    {
        get
        {
            return User is not null && ExpiresAt > DateTime.UtcNow && SessionRepository.GetUserId(_HashToken(Token)) is not null;
        }
    }

    public void Close()
    {
        SessionRepository.Delete(_HashToken(Token));
        User = null;
    }
}