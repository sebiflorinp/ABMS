namespace Application.DTOs;

public class SimulationConfigDto
{
    public string Name { get; set; } = string.Empty;
    public int Seed { get; set; }
    public List<AgentConfigDto> Agents { get; set; } = [];
    public List<InformationRequestConfigDto> InformationRequests { get; set; } = [];
}