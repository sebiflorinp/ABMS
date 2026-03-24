using Microsoft.Data.Sqlite;
using Dapper;
using Domain.Models;
using Domain.Simulation;
using Infrastructure.Persistence.Repositories.Interfaces;

namespace Infrastructure.Persistence.Repositories;

public sealed class SimulationRepository 
    : BaseRepository, ISimulationRepository
{
    public SimulationRepository(string connectionString)
        : base(connectionString)
    {
    }

    public async Task<Simulation?> GetByIdAsync(int id)
    {
        using SqliteConnection conn = CreateConnection();
        await conn.OpenAsync();

        const string sql = "SELECT Id, Code FROM Simulations WHERE Id = @Id";
        return await conn.QueryFirstOrDefaultAsync<Simulation>(sql, new { Id = id });
    }

    public async Task<IEnumerable<Simulation>> GetByCodeAsync(string code)
    {
        using SqliteConnection conn = CreateConnection();
        await conn.OpenAsync();

        const string sql = "SELECT Id, Code FROM Simulations WHERE Code = @Code";
        return await conn.QueryAsync<Simulation>(sql, new { Code = code });
    }
}