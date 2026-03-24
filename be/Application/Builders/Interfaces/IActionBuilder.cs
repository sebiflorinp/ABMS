using Application.DTOs;
using Domain.Actions;

namespace Application.Builders.Interfaces;

public interface IActionBuilder
{
    public IAction Build(ActionConfigDto actionConfig);
}