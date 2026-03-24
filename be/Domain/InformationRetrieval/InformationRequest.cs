using Domain.InformationRetrieval.InformationRunner.Resolvers;

namespace Domain.InformationRetrieval;

public class InformationRequest
{
    public InformationRequestType InformationRequestType { get; set; }
    public string InformationLabel { get; set; }
    
    public FieldAggregateOperation? FieldAggregateOperation { get; set; }
    public string? FieldToAggregate { get; set; }
    
    public int? AgentId { get; set; }
    public string? FieldName { get; set; }
}