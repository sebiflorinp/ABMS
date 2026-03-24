using Application.DTOs;
using Domain.Fields;

namespace Application.Factories.Interfaces;

public interface IFieldFactory
{
    IField CreateField(FieldConfigDto fieldConfigDto);
}