using MaxRecept.Application.CQRS.Recipe.Queries;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;
using MediatR;

namespace MaxRecept.Application.CQRS.Recipe.QueryHandlers;
public class GetRecepiesAutocompleteHandler : IRequestHandler<GetRecepiesAutocomplete, IEnumerable<AutocompleteOption>>
{
	private readonly IRecipeRepository _recipeRepository;

	public GetRecepiesAutocompleteHandler(IRecipeRepository recipeRepository)
	{
		_recipeRepository = recipeRepository;
	}

	public async Task<IEnumerable<AutocompleteOption>> Handle(GetRecepiesAutocomplete request, CancellationToken cancellationToken)
	{
		var test = await _recipeRepository.RecipeAutocomplete(request.Term);
		return test;
	}
}
