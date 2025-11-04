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
    [Inject] public required SignInManager<ApplicationUser> SignInManager { get; set; }
    [Inject] public required UserManager<ApplicationUser> UserManager { get; set; }
    [Inject] public required ISnackbar Snackbar { get; set; }
    [Inject] public required IHttpContextAccessor HttpContextAccessor { get; set; }

    public EditApplicationUserDto? User { get; set; }

    protected override async Task OnInitializedAsync()
    {
        User = await UserService.GetEditUserAsync();
    }

    private async Task OnValidSubmitAsync()
    {
        //var existingUser = await UserAccessor.GetRequiredUserAsync(HttpContextAccessor.HttpContext!);
        //User.Adapt(existingUser);
        //await UserManager.UpdateAsync(existingUser);
        //await SignInManager.RefreshSignInAsync(existingUser);

        Snackbar.Add("Din profil är uppdaterad", Severity.Success);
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
