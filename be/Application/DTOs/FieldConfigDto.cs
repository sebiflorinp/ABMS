namespace Application.DTOs;

public class FieldConfigDto
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Min { get; set; } =  string.Empty;
    public string? Max { get; set; } =  string.Empty;
}