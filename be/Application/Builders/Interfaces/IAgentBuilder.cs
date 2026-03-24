using Application.DTOs;
using Domain.Agents;
using Domain.Models;

namespace Application.Builders.Interfaces;

public interface IAgentBuilder
{
    public List<Agent> Build(AgentConfigDto agentConfigDto);
}