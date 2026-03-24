using Application.DTOs;
using Domain.TargetSelectors;

namespace Application.Factories.Interfaces;

public interface ITargetSelectorFactory
{
    public ITargetSelector CreateTargetSelector(TargetSelectorConfigDto targetSelectorConfigDto);
}