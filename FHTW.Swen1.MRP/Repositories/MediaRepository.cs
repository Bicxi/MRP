using Npgsql;

namespace FHTW.Swen1.MRP.Repositories;

public class MediaRepository
{
    private readonly string _connectionString =
        "Host=localhost;" +
        "Port=5432;" +
        "Database=mrp;" +
        "Username=postgres;" +
        "Password=mysecretpassword;";

    public Media Create(Media media)
    {
        using var connection =new NpgsqlConnection(_connectionString);
        connection.Open();

        string sql = @"
            INSERT INTO MEDIA
            (TITLE, DESCRIPTION, MEDIATYPE, RELEASEYEAR,
             GENRES, AGERESTRICTION, CREATEDBY)
            VALUES
            (@title, @description, @type, @year,
             @genres, @age, @createdBy)
            RETURNING ID;
        ";

        using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("@title", media.Title);
        command.Parameters.AddWithValue("@description", (object?)media.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("@type", media.MediaType.ToUpperInvariant());
        command.Parameters.AddWithValue("@year", (object?)media.ReleaseYear ?? DBNull.Value);
        command.Parameters.AddWithValue("@genres", media.Genres.ToArray());
        command.Parameters.AddWithValue("@age", media.AgeRestriction);
        command.Parameters.AddWithValue("@createdBy", media.CreatedBy);

        media.Id = Convert.ToInt32(command.ExecuteScalar());

        return media;
    }

    public List<Media> GetAll()
    {
        List<Media> mediaList = new();

        using var connection =new NpgsqlConnection(_connectionString);
        connection.Open();

        string sql = "SELECT * FROM MEDIA ORDER BY ID";

        using var command = new NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            mediaList.Add(ReadMedia(reader));
        }

        return mediaList;
    }

    public Media? GetById(int id)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();

        string sql = "SELECT * FROM MEDIA WHERE ID = @id";

        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        using var reader = command.ExecuteReader();

        if (reader.Read())
            return ReadMedia(reader);

        return null;
    }


    public bool Update(Media media)
    {
        using var connection =new NpgsqlConnection(_connectionString);
        connection.Open();

        string sql = @"
            UPDATE MEDIA SET
                TITLE = @title,
                DESCRIPTION = @description,
                MEDIATYPE = @type,
                RELEASEYEAR = @year,
                GENRES = @genres,
                AGERESTRICTION = @age
            WHERE ID = @id AND CREATEDBY = @createdBy;
        ";

        using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("@title", media.Title);
        command.Parameters.AddWithValue("@description", (object?)media.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("@type", media.MediaType.ToUpperInvariant());
        command.Parameters.AddWithValue("@year", (object?)media.ReleaseYear ?? DBNull.Value);
        command.Parameters.AddWithValue("@genres", media.Genres.ToArray());
        command.Parameters.AddWithValue("@age", media.AgeRestriction);
        command.Parameters.AddWithValue("@id", media.Id);
        command.Parameters.AddWithValue("@createdBy", media.CreatedBy);

        return command.ExecuteNonQuery() > 0;
    }


    public bool Delete(int id, int userId)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();

        string sql = @"
            DELETE FROM MEDIA
            WHERE ID = @id AND CREATEDBY = @userId;
        ";

        using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@userId", userId);

        return command.ExecuteNonQuery() > 0;
    }

    private Media ReadMedia(NpgsqlDataReader reader)
    {
        return new Media
        {
            Id = reader.GetInt32(reader.GetOrdinal("ID")),
            Title = reader.GetString(reader.GetOrdinal("TITLE")),
            Description = reader.IsDBNull(reader.GetOrdinal("DESCRIPTION"))
                ? null : reader.GetString(reader.GetOrdinal("DESCRIPTION")),
            MediaType = reader.GetString(reader.GetOrdinal("MEDIATYPE")),
            ReleaseYear = reader.IsDBNull(reader.GetOrdinal("RELEASEYEAR"))
                ? null : reader.GetInt32(reader.GetOrdinal("RELEASEYEAR")),
            Genres = reader.GetFieldValue<string[]>(reader.GetOrdinal("GENRES")).ToList(),
            AgeRestriction = reader.GetInt32(reader.GetOrdinal("AGERESTRICTION")),
            CreatedBy = reader.GetInt32(reader.GetOrdinal("CREATEDBY"))
        };
    }
}