using Domain.Actions;
using Domain.Fields;
using Domain.Models;

namespace Domain.Agents;

public class Agent
{
    public int Id { get; set; }
    public AgentType AgentType { get; set; }
    public string Name { get; set; }
    public List<IField> Fields { get; set; }
    public List<IAction> Actions { get; set; }
    
    public int? X { get; set; }
    public int? Y { get; set; }

    public Agent(int id, AgentType agentType, string name, List<IField> fields, List<IAction> actions ,int? x, int? y)
    {
        Id = id;
        AgentType = agentType;
        Name = name;
        Fields = fields;
        Actions = actions;
        X = x;
        Y = y;
    }


}