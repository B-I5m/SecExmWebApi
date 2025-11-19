using SecExmWebApi.Models;

using Npgsql;


namespace SecExmWebApi.Data;

public class AppDbContext (ApplicationConfig config)
{
    public NpgsqlConnection Connection()
    {
        return new NpgsqlConnection(config.DbConnectionString);
    }
}