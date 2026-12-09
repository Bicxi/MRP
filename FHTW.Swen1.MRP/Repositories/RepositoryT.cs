namespace FHTW.Swen1.MRP.Repositories;

using FHTW.Swen1.MRP;
using System.Data;
using Npgsql;


public abstract class Repository<T> : IRepository<T> where T : class, IAtom, new()
{
    protected static IDbConnection _GetConnection()
    {
        var connection = new NpgsqlConnection(
            "Host=localhost;" +
            "Port=5432;" +
            "Database=mrp;" +
            "Username=postgres;" +
            "Password=mysecretpassword;");

        connection.Open();

        Console.WriteLine("Database connection successful!");
            
        return connection;
    }


    public static IRepository<Z> For<Z>() where Z : class, IAtom, new()
    {
        if (typeof(Z) == typeof(User)) 
        { 
            return (IRepository<Z>)(object)new UserRepository(); 
        }

        if(typeof(Z) == typeof(Media))
        {
            return (IRepository<Z>)(object)new MediaRepository();
        }

        if(typeof(Z) == typeof(Rating))
        {
            return (IRepository<Z>)(object)new RatingRepository();
        }

        throw new NotSupportedException($"No repository registered for {typeof(Z).Name}.");
    }


    protected virtual string _Pk
    {
        get { return "ID"; }
    }

    protected abstract string _TableName { get; }

    protected abstract T _Refresh(T obj, IDataReader re);


    public virtual T? Get(object id, Session? session = null)
    {
        using IDbConnection cn = _GetConnection();
        using IDbCommand cmd = cn.CreateCommand($"SELECT * FROM {_TableName} WHERE {_Pk} = @pk");
        using IDataReader reader = cmd.WithParam("@pk", id).ExecuteReader();

        if (reader.Read())
        {
            return _Refresh(new T(), reader);
        }
        return null;
    }

    public virtual IEnumerable<T> GetAll(Session? session = null)
    {
        using IDbConnection cn = _GetConnection();
        using IDbCommand cmd = cn.CreateCommand($"SELECT * FROM {_TableName}");
        using IDataReader re = cmd.ExecuteReader();

        List<T> rval = new();
        while (re.Read())
        {
            rval.Add(_Refresh(new T(), re));
        }
        return rval;
    }

    public virtual void Refresh(T obj, Session? session = null)
    {
        using IDbConnection cn = _GetConnection();
        using IDbCommand cmd = cn.CreateCommand($"SELECT * FROM {_TableName} WHERE {_Pk} = @pk");
        using IDataReader re = cmd.WithParam("@pk", ((_IAtom)obj).ObjectID).ExecuteReader();

        if (re.Read()) { _Refresh(obj, re); }
    }

    public abstract void Save(T obj, Session? session = null);

    public virtual void Delete(T obj, Session? session = null)
    {
        using IDbConnection cn = _GetConnection();
        using IDbCommand cmd = cn.CreateCommand($"DELETE FROM {_TableName} WHERE {_Pk} = @pk");
        cmd.WithParam("@pk", ((_IAtom)obj).ObjectID).ExecuteNonQuery();
    }
}
