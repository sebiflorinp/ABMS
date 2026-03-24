namespace Application.DTOs;

public class InformationRequestConfigDto
{
    public string InformationLabel { get; set; }
    public string RequestType { get; set; }
    
    public string? FieldAggregateType { get; set; }
    public string? FieldToAggregate { get; set; }
    
    public int? AgentId { get; set; }
    public string? FieldName { get; set; }
}