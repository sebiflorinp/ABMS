using Domain.Actions;

namespace Domain.InformationRetrieval.InformationRunner.Resolvers;

public interface IInformationRequestResolver
{
    public InformationObject ResolveRequest();
}