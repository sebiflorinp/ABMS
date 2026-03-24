using Domain.Agents;

namespace Application.Parsers;

public static class AgentTypeParser
{
    public static AgentType Parse(string agentType)
    {
        switch (agentType)
        {
            case "Simple":
                return AgentType.Simple;
            default:
                return AgentType.Spatial;
        }
    }
}