using MaxRecept.Infrastructure.Persistence.Entities.Identity;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Identity;
using Microsoft.JSInterop;
using MudBlazor;
using System.ComponentModel.DataAnnotations;

namespace MaxRecept.WebUI.Components.Pages.Account;

public partial class Register : ComponentBase
{
    [Inject] public required NavigationManager NavigationManager { get; set; }
    [Inject] public required IUserStore<ApplicationUser> UserStore { get; set; }
    [Inject] public required UserManager<ApplicationUser> UserManager { get; set; }
    [Inject] public required IJSRuntime JS { get; set; }
    [Inject] public required ILogger<Register> Logger { get; set; }

    [SupplyParameterFromForm] private InputModel Input { get; set; } = new();
    [SupplyParameterFromQuery] private string? ReturnUrl { get; set; }

    private IEnumerable<IdentityError>? _identityErrors;
    private bool _isBusy = false;
    private bool _showPassword;
    private InputType _passwordInputType = InputType.Password;
    private string _passwordInputIcon = Icons.Material.Filled.VisibilityOff;

    private string? Message => _identityErrors is null ? null : $"Error: {string.Join(", ", _identityErrors.Select(error => error.Description))}";

    public async Task RegisterUser(EditContext editContext)
    {
        _isBusy = true;
        var user = Activator.CreateInstance<ApplicationUser>();
        await UserStore.SetUserNameAsync(user, Input.Username, CancellationToken.None);
        var emailStore = (IUserEmailStore<ApplicationUser>)UserStore;
        await emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);

        var result = await UserManager.CreateAsync(user, Input.Password);
        _isBusy = false;

        if (!result.Succeeded)
        {
            _identityErrors = result.Errors;
            return;
        }
        Logger.LogInformation("User with id {userId} was created", user.Id);

        // TODO email confirmation

        //var userId = await UserManager.GetUserIdAsync(user);
        //var code = await UserManager.GenerateEmailConfirmationTokenAsync(user);
        //code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
        //var callbackUrl = NavigationManager.GetUriWithQueryParameters(
        //    NavigationManager.ToAbsoluteUri("Account/ConfirmEmail").AbsoluteUri,
        //    new Dictionary<string, object?> { ["userId"] = userId, ["code"] = code, ["returnUrl"] = ReturnUrl });
        //await EmailSender.SendConfirmationLinkAsync(user, Input.Email, HtmlEncoder.Default.Encode(callbackUrl));
        //if (UserManager.Options.SignIn.RequireConfirmedAccount)
        //{
        // RedirectManager.RedirectTo(
        //     "Account/RegisterConfirmation",
        //     new() { ["email"] = Input.Email, ["returnUrl"] = ReturnUrl });
        //}

        // Log in
        var auth = await JS.InvokeAsync<IJSObjectReference>("import", "/js/auth.js");
        await auth.InvokeAsync<bool>("login", Input.Email, Input.Password, false);

        // Redirect
        var target = string.IsNullOrWhiteSpace(ReturnUrl) ? "/" : ReturnUrl;
        NavigationManager.NavigateTo(target, forceLoad: true);
    }

    private void ToggleShowPassword()
    {
        if (_showPassword)
        {
            _showPassword = false;
            _passwordInputIcon = Icons.Material.Filled.VisibilityOff;
            _passwordInputType = InputType.Password;
        }
        else
        {
            _showPassword = true;
            _passwordInputIcon = Icons.Material.Filled.Visibility;
            _passwordInputType = InputType.Text;
        }
    }

    private sealed class InputModel
    {
        [Required(ErrorMessage = "E-postadress måste fyllas i")]
        [EmailAddress(ErrorMessage = "Fyll i en giltlig e-postadress")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Användarnamn måste fyllas i")]
        public string Username { get; set; } = "";

        [Required(ErrorMessage = "Lösenord måste fyllas i")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Lösenorden matchar ej")]
        public string ConfirmPassword { get; set; } = "";
    }
}
