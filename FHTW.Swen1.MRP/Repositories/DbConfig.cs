namespace FHTW.Swen1.MRP.Repositories;

internal static class DbConfig
{
    public static readonly string ConnectionString =
        Environment.GetEnvironmentVariable("MRP_DB") ??
        "Host=localhost;Port=5432;Database=mrp;Username=postgres;Password=mysecretpassword;";
}