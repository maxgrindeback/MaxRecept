using MaxRecept.Application.CQRS.Recipe.Queries;
using MaxRecept.Domain.Repositories;
using MediatR;

namespace MaxRecept.Application.CQRS.Recipe.QueryHandlers;
public class GetRecipeByIdHandler : IRequestHandler<GetRecipeById, Domain.Models.Recipe?>
{
    private readonly IRecipeRepository _recipeRepository;

    public GetRecipeByIdHandler(IRecipeRepository recipeRepository)
    {
        _recipeRepository = recipeRepository;
    }

    public async Task<Domain.Models.Recipe?> Handle(GetRecipeById request, CancellationToken cancellationToken)
    {
        var test = await _recipeRepository.GetRecipeById(request.RecipeId);
        return test;
    }
}
