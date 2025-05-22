using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;

namespace MaxRecept.Domain.Repositories;

public interface IUnitRepository
{

    Task<UnitDto?> GetUnitByIdAsync(int id);
    Task<IEnumerable<AutocompleteOptionDto>> UnitAutocompleteAsync(string term);
	Task<IEnumerable<UnitDto>> GetUnitsWithUnitTypeAsync(UnitType unitType);
    Task<IEnumerable<UnitDto>> GetAllUnitsAsync();
    Task<int> AddUnitAsync(UnitDto dto);
    Task<bool> DeleteUnitAsync(int id);
    Task UpdateUnitAsync(UnitDto dto);
}