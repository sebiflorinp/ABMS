using Domain.InformationRetrieval;

namespace Application.Parsers;

public static class InformationRequestTypeParser
{
    public static InformationRequestType Parse(string request)
    {
        switch (request)
        {
            case "FieldAggregate":
                return InformationRequestType.FieldAggregate;
            case "ParticularAgentFieldValue":
                return InformationRequestType.ParticularAgentFieldValue;
            default:
                throw new NotImplementedException($"Unknown Information Request Type: {request}");
        }
    }
}