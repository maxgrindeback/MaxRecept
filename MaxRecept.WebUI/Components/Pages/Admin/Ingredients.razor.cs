using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.WebUI.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.FluentUI.AspNetCore.Components;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Diagnostics.Metrics;
using MaxRecept.Domain.Models;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using MaxRecept.Application.Services.Interfaces;

namespace MaxRecept.WebUI.Components.Pages.Admin;

public partial class Ingredients : ComponentBase
{

	[Inject] public required IIngredientService IngredientService { get; set; }

    private List<IngredientCategoryDto> categories;
    protected override async Task OnInitializedAsync() 
	{
         = await IngredientService.GetAllCategories();

    }

    FluentDataGrid<Ingredient>? grid;
    IQueryable<Ingredient>? ingredients;
    PaginationState pagination = new PaginationState { ItemsPerPage = 10 };

    public async ValueTask<ItemsProviderResult<Ingredient>> LoadIngredients(ItemsProviderRequest request)
    {
        var page = (request.StartIndex / request.Count) + 1;
        var pageSize = request.Count;

        var result = await IngredientService.GetIngredientsPagedAsync(page, pageSize);

        return new ItemsProviderResult<Ingredient>(result.Items, result.TotalCount);
    }

}
