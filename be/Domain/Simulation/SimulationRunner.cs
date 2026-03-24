namespace Domain.Simulation;

public class SimulationRunner
{
    public Simulation Simulation { get; set; }

    public void Run()
    {
        for (int step = 0; step < Simulation.Steps; step++)
        {
            foreach (var agent in Simulation.Agents)
            {
                foreach (var action in agent.Actions)
                {
                    action.Execute(agent, Simulation.ActionContext);
                }
            }
            
            foreach (var resolver in Simulation.InformationRequests)
            {
                var result = resolver.ResolveRequest();
                
                Console.WriteLine($"Step {step + 1}. {result.InformationLabel}: {result.Value}");
            }
        }
    }
}