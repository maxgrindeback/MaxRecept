using Mapster;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class UnitRepository(IDbContextFactory<ApplicationDbContext> contextFactory) : IUnitRepository
{	public async Task<UnitDto?> GetUnitByIdAsync(int id)
	{
		await using var context = contextFactory.CreateDbContext();

		var entity = await context.Units
			.FirstOrDefaultAsync(t => t.Id == id);

		var model = entity?.Adapt<UnitDto>();
		return model;
	}
    
    public async Task<IEnumerable<AutocompleteOptionDto>> UnitAutocompleteAsync(string term)
	{
		await using var context = contextFactory.CreateDbContext();
		var options = await context.Units
			.Where(t => t.Name.ToLower().Contains(term.ToLower()))
			.Select(t => new AutocompleteOptionDto(t.Id.ToString(), t.Name, null))
			.ToListAsync();

		return options;
	}
    
	public async Task<IEnumerable<UnitDto>> GetUnitsWithUnitTypeAsync(UnitType unitType)
	{
		await using var context = contextFactory.CreateDbContext();
		var entities = await context.Units.Where(t => t.Type == unitType)
			.ToListAsync();

		return entities.Adapt<IEnumerable<UnitDto>>();
	}
    public async Task<IEnumerable<UnitDto>> GetAllUnitsAsync()
    {
        await using var context = contextFactory.CreateDbContext();

        var entities = await context.Units
            .OrderBy(i => i.Name)
            .ToListAsync();

        return entities.Adapt<IEnumerable<UnitDto>>();
    }

    public async Task<int> AddUnitAsync(UnitDto dto)
    {
        await using var context = contextFactory.CreateDbContext();

        var entity = dto.Adapt<Unit>();
        context.Units.Add(entity);

        await context.SaveChangesAsync();
        return entity.Id;
    }
    
    /// <summary>
    /// Deletes a unit
    /// </summary>
    /// <param name="id">The units unique id</param>
    /// <returns>True if row was deleted</returns>
    public async Task<bool> DeleteUnitAsync(int id)
    {
        await using var context = contextFactory.CreateDbContext();

        try
        {
            return (await context.Units
                .Where(t => t.Id == id)
                .ExecuteDeleteAsync()) > 0;
        }
        catch (SqlException)
        {
            return false; // Unit is probably being used so we can't delete it
        }
    }

    public async Task UpdateUnitAsync(UnitDto dto)
    {
        await using var context = contextFactory.CreateDbContext();

        var entity = await context.Units.FindAsync(dto.Id) ?? throw new Exception($"Unit {dto.Id} not found.");
        dto.Adapt(entity);

        await context.SaveChangesAsync();
    }
}