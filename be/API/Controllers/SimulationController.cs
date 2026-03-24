using Application.Builders.Interfaces;
using Application.DTOs;
using Application.Factories.Interfaces;
using Domain.Models;
using Domain.Simulation;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SimulationController : ControllerBase
    {
        private readonly ISimulationBuilder _simulationBuilder;

        public SimulationController(ISimulationBuilder simulationBuilder)
        {
            _simulationBuilder = simulationBuilder;
        }

        [HttpPost]
        public IActionResult Post([FromBody] SimulationConfigDto config)
        {
            if (config?.Agents == null || !config.Agents.Any())
                return BadRequest("No agents received");

            var agent = config.Agents.First();
            
            if (agent.Fields == null || !agent.Fields.Any())
                return BadRequest($"Agent '{agent.Name}' has no values");

            Console.WriteLine(agent.Name);

            var value = agent.Fields.First();
            Console.WriteLine(value.Type);
            Console.WriteLine(value.Value);

            var simulation = _simulationBuilder.Build(config);
            var simulationRunner = new SimulationRunner()
            {
                Simulation = simulation,
            };
            
            simulationRunner.Run();
            
            return Ok(simulation);
        }
    }
}