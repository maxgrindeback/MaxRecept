using Mapster;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.Infrastructure.Persistence.Entities.Identity;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using MudBlazor;

namespace MaxRecept.WebUI.Components.Pages.Account.Manage;

public partial class Index : ComponentBase
{
    [Inject] public required IUserService UserService { get; set; }
    [Inject] public required UserManager<ApplicationUser> UserManager { get; set; }
    [Inject] public required ISnackbar Snackbar { get; set; }
    [Inject] public required IHttpContextAccessor HttpContextAccessor { get; set; }
    [Inject] public required NavigationManager NavigationManager { get; set; }
    [SupplyParameterFromQuery] public bool? Success { get; set; }
    public EditApplicationUserDto? User { get; set; }

    protected override async Task OnInitializedAsync()
    {
        User = await UserService.GetEditUserAsync();
    }
    protected override void OnParametersSet()
    {
        if (Success == true)
            Snackbar.Add("Ditt konto är uppdaterad", Severity.Success);
    }

    private async Task OnValidSubmitAsync()
    {
        var user = await UserManager.GetUserAsync(HttpContextAccessor.HttpContext!.User);
        if (user == null)
            return;

        User.Adapt(user);
        await UserManager.UpdateAsync(user);
        NavigationManager.NavigateTo("/Account/Manage?success=true", true, true);
    }

    private void HandleImageUpload((string originalFileName, string blobFileName, string url) result)
    {
        User!.ProfilePictureUrl = result.url;
    }
    private void RemoveImage()
    {
        User!.ProfilePictureUrl = null;
    }
}
