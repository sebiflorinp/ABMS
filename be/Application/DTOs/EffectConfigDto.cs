namespace Application.DTOs;

public class EffectConfigDto
{
    public string Type { get; set; }
    public string Operation { get; set; }
    public string FieldName { get; set; }
    public string Value { get; set; }
    
    public TargetSelectorConfigDto Target { get; set; }
}