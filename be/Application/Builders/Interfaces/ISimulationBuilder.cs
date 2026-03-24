using Application.DTOs;
using Domain.Simulation;

namespace Application.Builders.Interfaces;

public interface ISimulationBuilder
{
    Simulation Build(SimulationConfigDto config);
}