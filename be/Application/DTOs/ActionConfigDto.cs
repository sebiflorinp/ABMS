using Domain.Conditions;
using Domain.Effects;
using Domain.TargetSelectors;

namespace Application.DTOs;

public class ActionConfigDto
{
    public string Name { get; set; }
    public List<ConditionConfigDto> Conditions { get; set; }
    public List<EffectConfigDto> Effects { get; set; }
}