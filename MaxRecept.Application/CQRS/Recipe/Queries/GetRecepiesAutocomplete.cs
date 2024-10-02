using MaxRecept.Domain.DTOs;
using MediatR;

namespace MaxRecept.Application.CQRS.Recipe.Queries;
public class GetRecepiesAutocomplete : IRequest<IEnumerable<AutocompleteOption>>
{
	public string Term { get; set; }

	public GetRecepiesAutocomplete(string term)
	{
		Term = term;
	}
}
