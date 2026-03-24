using Microsoft.Data.Sqlite;

namespace Infrastructure.Persistence;

public abstract class BaseRepository
{
    private readonly string _connectionString;

    protected BaseRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    protected SqliteConnection CreateConnection()
        => new SqliteConnection(_connectionString);
}