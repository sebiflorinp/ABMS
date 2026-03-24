using Application.DTOs;
using Application.Factories.Interfaces;
using Application.Parsers;
using Domain.Effects;
using Domain.Effects.FieldValueEffect;

namespace Application.Factories;

public class EffectFactory : IEffectFactory
{
    private readonly ITargetSelectorFactory _targetSelectorFactory;
    
    public EffectFactory(ITargetSelectorFactory targetSelectorFactory)
    {
        _targetSelectorFactory = targetSelectorFactory;
    }
    
    public IEffect CreateEffect(EffectConfigDto effectConfigDto)
    {
        switch (EffectTypeParser.Parse(effectConfigDto.Type))
        {
            case EffectType.FieldValueEffect:
                return new FieldValueEffect(
                    effectConfigDto.FieldName,
                    effectConfigDto.Value,
                    FieldValueOperationParser.Parse(effectConfigDto.Operation),
                    _targetSelectorFactory.CreateTargetSelector(effectConfigDto.Target)
                    );
            default:
                throw new ArgumentException();
        }
    }
}