using Mapster;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.Domain.Repositories;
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
}