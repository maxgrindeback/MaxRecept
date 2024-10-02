using Mapster;
using MapsterMapper;
using MaxRecept.Application.CQRS.Recipe.Queries;
using MaxRecept.Application.Services;
using MaxRecept.Application.ViewModels;
using MaxRecept.Domain.DTOs;
using MediatR;

namespace MaxRecept.Infrastructure.Services;
public class RecipeService : IRecipeService
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public RecipeService(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    public async Task<RecipeViewModel> GetRecipeByIdAsync(int id)
    {
        var model = await _mediator.Send(new GetRecipeById(id));
        var test = model.Adapt<RecipeViewModel>();
        return test;
    }
    
    public async Task<IEnumerable<AutocompleteOption>> IngredientAutocomplete(string term)
    {
        return await _mediator.Send(new GetIngredientsAutocomplete(term));
    }
    
    public async Task<IEnumerable<AutocompleteOption>> RecipeAutocomplete(string term)
    {
        return await _mediator.Send(new GetRecepiesAutocomplete(term));
    }
    
    public async Task<IEnumerable<AutocompleteOption>> UnitAutocomplete(string term)
    {
        return await _mediator.Send(new GetUnitsAutocomplete(term));
    }
}
