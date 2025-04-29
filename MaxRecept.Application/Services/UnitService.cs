using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.Domain.Repositories;

namespace MaxRecept.Application.Services;
public class UnitService(IUnitRepository unitRepository) : IUnitService
{
    private readonly IUnitRepository _unitRepository = unitRepository;

	public async Task<UnitDto?> GetUnitByIdAsync(int id)
	{
        return await _unitRepository.GetUnitByIdAsync(id);
	}
    
    public async Task<IEnumerable<AutocompleteOptionDto>> UnitAutocomplete(string term)
    {
        return await _unitRepository.UnitAutocompleteAsync(term);
    }

	public async Task<IEnumerable<UnitDto>> GetUnitsWithUnitType(UnitType unitType)
    {
        return await _unitRepository.GetUnitsWithUnitTypeAsync(unitType);
	}
}