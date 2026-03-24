using Application.DTOs;
using Domain.Effects;

namespace Application.Factories.Interfaces;

public interface IEffectFactory
{
    IEffect CreateEffect(EffectConfigDto effectConfigDto);
}