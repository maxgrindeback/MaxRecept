using MaxRecept.Domain.DTOs;
using MediatR;

namespace MaxRecept.Application.CQRS.Recipe.Queries;
public class GetUnitsAutocomplete : IRequest<IEnumerable<AutocompleteOption>>
{
	public string Term { get; set; }

	public GetUnitsAutocomplete(string term)
	{
		Term = term;
	}
}
