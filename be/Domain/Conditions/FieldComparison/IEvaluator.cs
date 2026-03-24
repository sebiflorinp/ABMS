using System.Data;

namespace Domain.Conditions;

public interface IEvaluator
{
    bool Evaluate();
}