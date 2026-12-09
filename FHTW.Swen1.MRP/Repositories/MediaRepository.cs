namespace FHTW.Swen1.MRP.Repositories;

using FHTW.Swen1.MRP;
using System.Data;

public sealed class MediaRepository: Repository<Media>, IRepository<Media>
{
    protected override string _TableName
    {
        get { return "MEDIA"; }
    }

    public override void Save(Media obj, Session? session = null)
    {
        using IDbConnection cn = _GetConnection();

        if (((_IAtom)obj).ObjectID is int id && id == 0)
        {
            using IDbCommand cmd = cn.CreateCommand(
                $"INSERT INTO {_TableName} " +
                "(TITLE, DESCRIPTION, MEDIATYPE, RELEASEYEAR, GENRES, AGERESTRICTION, CREATEDBY) " +
                "VALUES (@title, @description, @type, @year, @genres, @age, @createdBy) " +
                "RETURNING ID");

            object? newId = cmd
                .WithParam("@title", obj.Title)
                .WithParam("@description", (object?)obj.Description ?? DBNull.Value)
                .WithParam("@type", obj.MediaType.ToUpperInvariant())
                .WithParam("@year", (object?)obj.ReleaseYear ?? DBNull.Value)
                .WithParam("@genres", obj.Genres.ToArray())
                .WithParam("@age", obj.AgeRestriction)
                .WithParam("@createdBy", obj.CreatedBy)
                .ExecuteScalar();

            ((_IAtom)obj).ObjectID = Convert.ToInt32(newId);
        }
        else
        {
            using IDbCommand cmd = cn.CreateCommand(
                $"UPDATE {_TableName} SET " +
                "TITLE = @title, " +
                "DESCRIPTION = @description, " +
                "MEDIATYPE = @type, " +
                "RELEASEYEAR = @year, " +
                "GENRES = @genres, " +
                "AGERESTRICTION = @age " +
                "WHERE ID = @id AND CREATEDBY = @createdBy");

            cmd
                .WithParam("@title", obj.Title)
                .WithParam("@description", (object?)obj.Description ?? DBNull.Value)
                .WithParam("@type", obj.MediaType.ToUpperInvariant())
                .WithParam("@year", (object?)obj.ReleaseYear ?? DBNull.Value)
                .WithParam("@genres", obj.Genres.ToArray())
                .WithParam("@age", obj.AgeRestriction)
                .WithParam("@id", ((_IAtom)obj).ObjectID)
                .WithParam("@createdBy", obj.CreatedBy)
                .ExecuteNonQuery();
        }
    }

    protected override Media _Refresh(Media obj, IDataReader reader)
    {
        ((_IAtom)obj).ObjectID = reader.GetInt("ID");

        obj.Title = reader.GetString("TITLE");
        obj.Description = reader.IsDBNull(reader.GetOrdinal("DESCRIPTION"))
            ? null : reader.GetString(reader.GetOrdinal("DESCRIPTION"));
        obj.MediaType = reader.GetString("MEDIATYPE");
        int yearIndex = reader.GetOrdinal("RELEASEYEAR");
        obj.ReleaseYear = reader.IsDBNull(yearIndex)
            ? null : reader.GetInt32(yearIndex);
        obj.Genres = ((string[])reader.GetValue(reader.GetOrdinal("GENRES"))).ToList();
        obj.AgeRestriction = reader.GetInt("AGERESTRICTION");
        obj.CreatedBy = reader.GetInt("CREATEDBY");

        return obj;
    }

    public override void Delete(Media obj, Session? session = null)
    {
        using IDbConnection cn = _GetConnection();

        using IDbCommand cmd = cn.CreateCommand(
            $"DELETE FROM {_TableName} " +
            "WHERE ID = @id AND CREATEDBY = @createdBy");

        cmd.WithParam("@id", ((_IAtom)obj).ObjectID)
            .WithParam("@createdBy", obj.CreatedBy)
            .ExecuteNonQuery();
    }
}