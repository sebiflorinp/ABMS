namespace Application.DTOs;

public class ConditionConfigDto
{
    public string Type { get; set; }
    
    public string? Operation { get; set; }
    public string? FieldToCompare { get; set; }
    public string? ValueToCompare { get; set; }
    
    public int? Chance { get; set; }
}