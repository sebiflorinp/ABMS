using Application.DTOs;
using Domain.Conditions;

namespace Application.Factories.Interfaces;

public interface IConditionFactory
{
    ICondition CreateCondition(ConditionConfigDto conditionConfigDto);
}