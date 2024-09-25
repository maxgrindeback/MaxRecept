using Mapster;
using MapsterMapper;
using MaxRecept.Application.CQRS.Recipe.Queries;
using MaxRecept.Application.Services;
using MaxRecept.Application.ViewModels;
using MaxRecept.Domain.Repositories;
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
}
