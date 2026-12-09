namespace FHTW.Swen1.MRP.Repositories;

using FHTW.Swen1.MRP;
using System.Data;

public sealed class UserRepository : Repository<User>, IRepository<User>
{
    protected override string _TableName
    {
        get { return "USERS"; }
    }

    public override void Save(User obj, Session? session = null)
    {
        using IDbConnection cn = _GetConnection();

        if (((_IAtom)obj).ObjectID is int id && id == 0)
        {
            if (obj._Passwd is null)
            {
                throw new InvalidOperationException("A password is required for a new user.");
            }

            using IDbCommand cmd = cn.CreateCommand(
                $"INSERT INTO {_TableName} (USERNAME, PASSWORDHASH) " +
                "VALUES (@username, @hash) RETURNING ID");

            object? newId = cmd
                .WithParam("@username", obj.UserName)
                .WithParam("@hash", User._HashPassword(obj.UserName, obj._Passwd))
                .ExecuteScalar();

            ((_IAtom)obj).ObjectID = Convert.ToInt32(newId);

            obj._Passwd = null;
        }
        else if (obj._Passwd is not null)
        {
            UpdatePassword(obj);
        }
    }

    public void UpdatePassword(User obj)
    {
        if (obj._Passwd is null)
            return;

        using IDbConnection cn = _GetConnection();
        using IDbCommand cmd = cn.CreateCommand($"UPDATE {_TableName} SET PASSWORDHASH = @hash WHERE ID = @id");

        cmd.WithParam("@hash", User._HashPassword(obj.UserName, obj._Passwd))
           .WithParam("@id", ((_IAtom)obj).ObjectID)
           .ExecuteNonQuery();

        obj._Passwd = null;
    }

    protected override User _Refresh(User obj, IDataReader reader)
    {
        ((_IAtom)obj).ObjectID = reader.GetInt32(reader.GetOrdinal("ID"));

        obj.UserName = reader.GetString(reader.GetOrdinal("USERNAME"));

        return obj;
    }

    internal User? LogonUser(string name, string password)
    {
        using IDbConnection cn = _GetConnection();
        using IDbCommand cmd = cn.CreateCommand($"SELECT * FROM {_TableName} " + "WHERE USERNAME = @username");

        using IDataReader reader = cmd
            .WithParam("@username", name)
            .ExecuteReader();

        if (reader.Read())
        {
            string storedHash = reader.GetString(reader.GetOrdinal("PASSWORDHASH"));

            if (User._VerifyPassword(password, storedHash))
            {
                return _Refresh(new User(), reader);
            }
        }

        return null;
    }

    public User? GetById(int id)
    {
        using IDbConnection cn = _GetConnection();
        using IDbCommand cmd = cn.CreateCommand($"SELECT * FROM {_TableName} " + "WHERE ID = @id");

        using IDataReader reader = cmd
            .WithParam("@id", id)
            .ExecuteReader();

        if (reader.Read())
        {
            return _Refresh(new User(), reader);
        }

        return null;
    }

    public bool Delete(int userId)
    {
        using IDbConnection cn = _GetConnection();
        using IDbCommand cmd = cn.CreateCommand($"DELETE * FROM {_TableName} " + "WHERE ID = @id");

        cmd.WithParam("@id", userId);

        return cmd.ExecuteNonQuery() > 0;
    }

}
