using Application.Factories.Interfaces;
using Domain.Actions;
using Domain.InformationRetrieval;
using Domain.InformationRetrieval.InformationRunner.Resolvers;

namespace Application.Factories;

public class RequestResolverFactory : IRequestResolverFactory
{
    public IInformationRequestResolver CreateResolver(InformationRequest informationRequest, ActionContext actionContext)
    {
        switch (informationRequest.InformationRequestType)
        {
            case InformationRequestType.FieldAggregate:
                return new FieldAggregateRequestResolver(informationRequest, actionContext);
            case InformationRequestType.ParticularAgentFieldValue:
                return new ParticularAgentFieldValueResolver(informationRequest, actionContext);
            default:
                throw new NotImplementedException();
        }
    }
}