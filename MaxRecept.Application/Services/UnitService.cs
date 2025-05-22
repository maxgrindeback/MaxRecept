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
    public async Task<IEnumerable<UnitDto>> GetAllUnitsAsync()
    {
        return await _unitRepository.GetAllUnitsAsync();
    }

    public async Task<int> AddUnitAsync(UnitDto dto)
    {
        return await _unitRepository.AddUnitAsync(dto);
    }
    
    public async Task<bool> DeleteUnitAsync(int id)
    {
        return await _unitRepository.DeleteUnitAsync(id);
    }

    public async Task UpdateUnitAsync(UnitDto dto)
    {
        await _unitRepository.UpdateUnitAsync(dto);
    }
}