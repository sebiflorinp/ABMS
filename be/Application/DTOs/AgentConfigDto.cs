namespace Application.DTOs;

public class AgentConfigDto
{
    public string Type { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Count { get; set; } = 0;
    public List<FieldConfigDto> Fields { get; set; } = [];
    public List<ActionConfigDto> Actions { get; set; } = [];
    
    public int? X { get; set; } = null;
    public int? Y { get; set; } = null;
}