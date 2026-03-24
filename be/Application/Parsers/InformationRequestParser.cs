using Application.DTOs;
using Domain.InformationRetrieval;

namespace Application.Parsers;

public static class InformationRequestParser
{
    public static InformationRequest Parse(InformationRequestConfigDto requestConfigDto)
    {
        return new InformationRequest()
        {
            InformationLabel = requestConfigDto.InformationLabel,
            InformationRequestType = InformationRequestTypeParser.Parse(requestConfigDto.RequestType),
            FieldAggregateOperation = FieldAggregateOperationParser.Parse(requestConfigDto.FieldAggregateType),
            FieldToAggregate = requestConfigDto.FieldToAggregate,
            AgentId = requestConfigDto.AgentId,
            FieldName = requestConfigDto.FieldName,
        };
    }
}