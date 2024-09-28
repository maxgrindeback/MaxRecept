using MaxRecept.Domain.DTOs;
using MediatR;

namespace MaxRecept.Application.CQRS.Recipe.Queries;
public class GetIngredientsAutocomplete : IRequest<IEnumerable<AutocompleteOption>>
{
    public string Term { get; set; }

    public GetIngredientsAutocomplete(string term)
    {
        Term = term;
    }
}
