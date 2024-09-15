using MediatR;

namespace MaxRecept.Application.CQRS.Recipe.Queries;
public class GetRecipeById : IRequest<Domain.Models.Recipe>
{
    public int RecipeId { get; set; }

    public GetRecipeById(int recipeId)
    {
        RecipeId = recipeId;
    }
}
