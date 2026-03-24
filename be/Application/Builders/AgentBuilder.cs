using Application.Builders.Interfaces;
using Application.DTOs;
using Application.Factories.Interfaces;
using Application.Parsers;
using Application.Utils;
using Domain.Agents;


namespace Application.Builders;

public class AgentBuilder : IAgentBuilder
{
    private readonly IFieldFactory _fieldFactory;
    private readonly IActionBuilder _actionBuilder;

    public AgentBuilder(IFieldFactory fieldFactory,  IActionBuilder actionBuilder)
    {
        _fieldFactory = fieldFactory;
        _actionBuilder = actionBuilder;
    }

    List<Agent> IAgentBuilder.Build(AgentConfigDto agentConfig)
    {
        List<Agent> newAgents = new List<Agent>();

        for (int i = 0; i < agentConfig.Count; i++)
        {
            var agentType = AgentTypeParser.Parse(agentConfig.Type);
            var fields = agentConfig.Fields
                .Select(field => _fieldFactory.CreateField(field))
                .ToList();
            
            var actions = agentConfig.Actions
                .Select(action => _actionBuilder.Build(action))
                .ToList();

            var agent = new Agent(
                IdCounter.GetId(),
                agentType,
                agentConfig.Name,
                fields,
                actions,
                agentConfig.X,
                agentConfig.Y);
            
            newAgents.Add(agent);
        }

        return newAgents;
    }
}