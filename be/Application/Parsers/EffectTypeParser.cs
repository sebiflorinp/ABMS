using Domain.Effects;

namespace Application.Parsers;

public static class EffectTypeParser
{
    public static EffectType Parse(string effectType)
    {
        switch (effectType)
        {
            case "FieldEffect":
                return EffectType.FieldValueEffect;
            default:
                throw new NotImplementedException();
        }
    }
}