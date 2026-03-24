using Domain.Actions;
using Domain.Agents;

namespace Domain.InformationRetrieval.InformationRunner.Resolvers;

public class ParticularAgentFieldValueResolver : IInformationRequestResolver
{
    private InformationRequest _informationRequest;
    private ActionContext _actionContext;

    public ParticularAgentFieldValueResolver(InformationRequest informationRequest, ActionContext actionContext)
    {
        _informationRequest = informationRequest;
        _actionContext = actionContext;
    }
    
    public InformationObject ResolveRequest()
    {
        if (_informationRequest.AgentId == null)
            throw new InvalidOperationException("AgentId is required");

        if (string.IsNullOrEmpty(_informationRequest.FieldName))
            throw new InvalidOperationException("FieldName is required");

        var agent = _actionContext.Agents
            .FirstOrDefault(a => a.Id == _informationRequest.AgentId.Value);

        if (agent == null)
            throw new InvalidOperationException($"Agent with id {_informationRequest.AgentId} not found");

        var field = agent.Fields
            .FirstOrDefault(f => f.Name == _informationRequest.FieldName);

        if (field == null)
            throw new InvalidOperationException(
                $"Field '{_informationRequest.FieldName}' not found for agent {agent.Id}");

        var value = field.GetValue();

        if (value == null)
            throw new InvalidOperationException(
                $"Field '{_informationRequest.FieldName}' for agent {agent.Id} is null");

        return new InformationObject()
        {
            InformationLabel =  _informationRequest.InformationLabel,
            Value = value.ToString()
        };
    }
}