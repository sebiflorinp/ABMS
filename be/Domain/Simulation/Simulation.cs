using Domain.Actions;
using Domain.Agents;
using Domain.InformationRetrieval.InformationRunner.Resolvers;

namespace Domain.Simulation;

public class Simulation
{
    public int Steps { get; set; }
    public List<Agent> Agents { get; set; }
    public List<IInformationRequestResolver>  InformationRequests { get; set; }
    public ActionContext ActionContext { get; set; }
}