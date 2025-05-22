using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;

namespace MaxRecept.Application.Services.Interfaces;

public interface IUnitService
{
	Task<UnitDto?> GetUnitByIdAsync(int id);
    Task<IEnumerable<AutocompleteOptionDto>> UnitAutocomplete(string term);
	Task<IEnumerable<UnitDto>> GetUnitsWithUnitType(UnitType unitType);
    Task<IEnumerable<UnitDto>> GetAllUnitsAsync();
    Task<int> AddUnitAsync(UnitDto dto);
    Task<bool> DeleteUnitAsync(int id);
    Task UpdateUnitAsync(UnitDto dto);
}