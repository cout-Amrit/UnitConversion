using UnitConversion.Domain.Entities;

namespace UnitConversion.Application.Interfaces;

public interface IUnitDefinitionRepository
{
    UnitDefinition GetUnit(string unitName);

    bool UnitExists(string unitName);
}