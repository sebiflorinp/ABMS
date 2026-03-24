using Application.DTOs;
using Application.Factories.Interfaces;
using Application.Parsers;
using Domain.Agents;
using Domain.Conditions;
using Domain.Conditions.FieldComparison;
using Domain.Conditions.ProbabilityCondition;
using Domain.RNG;

namespace Application.Factories;

public class ConditionFactory : IConditionFactory
{
    private readonly IRNG _rng;

    public Agent Agent { get; set; }

    public ConditionFactory(IRNG rng)
    {
        _rng = rng;
    }
    
    public ICondition CreateCondition(ConditionConfigDto conditionConfigDto)
    {
        
        switch (ConditionTypeParser.Parse(conditionConfigDto.Type))
        {
            case ConditionType.FieldComparison:
                return new FieldComparison(
                    conditionConfigDto.FieldToCompare,
                    ComparisonOperationParser.Parse(conditionConfigDto.Operation),
                    conditionConfigDto.ValueToCompare
                    );
            case ConditionType.ProbabilityComparison:
                return new ProbabilityCondition(_rng, conditionConfigDto.Chance ?? 0);
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}