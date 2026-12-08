
namespace FHTW.Swen1.MRP.Repositories;

using Npgsql;

public static class SessionRepository
{
    private static readonly string _ConnectionString =
        "Host=localhost;" +
        "Port=5432;" +
        "Database=mrp;" +
        "Username=postgres;" +
        "Password=mysecretpassword;";

    public static void Save(string tokenHash, int userId, DateTime expiresAt)
    {
        using var cn = new NpgsqlConnection(_ConnectionString);
        cn.Open();

        using var cmd = new NpgsqlCommand(
            "INSERT INTO SESSIONS (TOKENHASH, USERID, EXPIRESAT) " +
            "VALUES (@hash, @userId, @expiresAt)", cn);

        cmd.Parameters.AddWithValue("@hash", tokenHash);
        cmd.Parameters.AddWithValue("@userId", userId);
        cmd.Parameters.AddWithValue("@expiresAt", expiresAt);

        cmd.ExecuteNonQuery();
    }

    public static int? GetUserId(string tokenHash)
    {
        using var cn = new NpgsqlConnection(_ConnectionString);
        cn.Open();

        using var cmd = new NpgsqlCommand(
            "SELECT USERID FROM SESSIONS " +
            "WHERE TOKENHASH = @hash AND EXPIRESAT > CURRENT_TIMESTAMP",
            cn);

        cmd.Parameters.AddWithValue("@hash", tokenHash);

        object? result = cmd.ExecuteScalar();

        return result is null || result == DBNull.Value ? null : Convert.ToInt32(result);
    }

    public static void Delete(string tokenHash)
    {
        using var cn = new NpgsqlConnection(_ConnectionString);
        cn.Open();

        using var cmd = new NpgsqlCommand("DELETE FROM SESSIONS WHERE TOKENHASH = @hash", cn);

        cmd.Parameters.AddWithValue("@hash", tokenHash);

        cmd.ExecuteNonQuery();
    }
}
