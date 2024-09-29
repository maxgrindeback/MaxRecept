using MaxRecept.Application.CQRS.Recipe.Queries;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;
using MediatR;

namespace MaxRecept.Application.CQRS.Recipe.QueryHandlers;
public class GetUnitsAutocompleteHandler : IRequestHandler<GetUnitsAutocomplete, IEnumerable<AutocompleteOption>>
{
	private readonly IRecipeRepository _recipeRepository;

	public GetUnitsAutocompleteHandler(IRecipeRepository recipeRepository)
	{
		_recipeRepository = recipeRepository;
	}

	public async Task<IEnumerable<AutocompleteOption>> Handle(GetUnitsAutocomplete request, CancellationToken cancellationToken)
	{
		var test = await _recipeRepository.IngredientAutocomplete(request.Term);
		return test;
	}
}