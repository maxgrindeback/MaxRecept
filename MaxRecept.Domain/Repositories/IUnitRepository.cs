using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;

namespace MaxRecept.Domain.Repositories;

public interface IUnitRepository
{
    /// <summary>
    /// Gets a Unit
    /// </summary>
    /// <param name="id">Unique Unit id</param>
    /// <returns>A <see cref="UnitDto"/> if found, otherwise, <see langword="null"/></returns>
    Task<UnitDto?> GetUnitByIdAsync(int id);

    /// <summary>
    /// Provides autocomplete suggestions for units based on a search term.
    /// </summary>
    /// <param name="term">The search term to filter units by.</param>
    /// <returns>An enumerable collection of <see cref="AutocompleteOptionDto"/> representing matching unit suggestions.</returns>
    Task<IEnumerable<AutocompleteOptionDto>> UnitAutocompleteAsync(string term);

    /// <summary>
    /// Get all <see cref="UnitDto"/> with a certain <see cref="UnitType"/>
    /// </summary>
    /// <param name="unitType">The <see cref="UnitType"/> to filter units by</param>
    /// <returns>IEnumerable of <see cref="UnitDto"/> with the specified <see cref="UnitType"/></returns>
	Task<IEnumerable<UnitDto>> GetUnitsWithUnitTypeAsync(UnitType unitType);

    /// <summary>
    /// Get all units
    /// </summary>
    /// <returns>IEnumerable of all <see cref="UnitDto"/></returns>
    Task<IEnumerable<UnitDto>> GetAllUnitsAsync();

    /// <summary>
    /// Add a new unit
    /// </summary>
    /// <param name="dto">The unit to add</param>
    /// <returns>Id of the added Unit</returns>
    Task<int> AddUnitAsync(UnitDto dto);

    /// <summary>
    /// Deletes a unit
    /// </summary>
    /// <param name="id">The units unique id</param>
    /// <returns>True if row was deleted</returns>
    Task<bool> DeleteUnitAsync(int id);

    /// <summary>
    /// Update an existing Unit
    /// </summary>
    /// <param name="dto">The unit to update</param>
    /// <returns></returns>
    Task UpdateUnitAsync(UnitDto dto);
}