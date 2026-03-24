using Application.Builders.Interfaces;
using Application.DTOs;
using Application.Factories.Interfaces;
using Application.Parsers;
using Domain.Actions;
using Domain.Models;
using Domain.RNG;
using Domain.Simulation;

namespace Application.Builders;

public class SimulationBuilder : ISimulationBuilder
{
    private readonly IAgentBuilder _agentBuilder;
    private readonly IRequestResolverFactory _requestSolverFactory;
    private readonly IRNG _rng;

    public SimulationBuilder(IAgentBuilder agentBuilder,  IRequestResolverFactory requestSolverFactory, IRNG rng)
    {
        _agentBuilder = agentBuilder;
        _requestSolverFactory = requestSolverFactory;
        _rng = rng;
    }

    public Simulation Build(SimulationConfigDto config)
    {
        var agents = config.Agents
            .SelectMany(a => _agentBuilder.Build(a))
            .ToList();

        var actionContext = new ActionContext(agents, _rng);
        
        var informationRequests = config.InformationRequests
            .Select(r => _requestSolverFactory
                .CreateResolver(InformationRequestParser.Parse(r), actionContext))
            .ToList();
        
        
        
        return new Simulation()
        {
            Steps = 20,
            Agents = agents,
            ActionContext = actionContext,
            InformationRequests = informationRequests
        };
    }
}
