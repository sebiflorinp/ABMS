using Domain.Actions;
using Domain.InformationRetrieval;
using Domain.InformationRetrieval.InformationRunner.Resolvers;

namespace Application.Factories.Interfaces;

public interface IRequestResolverFactory
{
    public IInformationRequestResolver CreateResolver(InformationRequest informationRequest, ActionContext actionContext);
}