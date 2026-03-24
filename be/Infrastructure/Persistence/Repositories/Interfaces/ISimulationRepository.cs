using Domain.Models;
using Domain.Simulation;

namespace Infrastructure.Persistence.Repositories.Interfaces;

public interface ISimulationRepository
{
    Task<Simulation?> GetByIdAsync(int simulationId);
}