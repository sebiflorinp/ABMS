using Domain.Agents;

namespace Domain.RNG;

public interface IRNG
{
    int RandomInt(int min, int max);
    double RandomDouble(double min, double max);
    bool RandomBool();
    bool Chance(double chanceOfSuccess);
    Agent RandomAgentExceptSelf(List<Agent> agentList, int selfId);
}