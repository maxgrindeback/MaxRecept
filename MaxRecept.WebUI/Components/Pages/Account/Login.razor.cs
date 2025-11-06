using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MudBlazor;
using System.ComponentModel.DataAnnotations;

namespace MaxRecept.WebUI.Components.Pages.Account;

public partial class Login : ComponentBase
{
    [Inject] public required NavigationManager NavigationManager { get; set; }
    [Inject] public required IJSRuntime JS { get; set; }
    [Inject] public required ILogger<Login> Logger { get; set; }

    [SupplyParameterFromForm] private InputModel Input { get; set; } = new();
    [SupplyParameterFromQuery] public string? ReturnUrl { get; set; } // TODO denna är null om CookieAuthenticationOptions.ReturnUrlParameter har satt den, trots att den funkar när jag har satt den

    private string? _errorMessage;
    private bool _isBusy = false;
    private bool _showPassword;
    private InputType _passwordInputType = InputType.Password;
    private string _passwordInputIcon = Icons.Material.Filled.VisibilityOff;

    public async Task LoginUser()
    {
        _errorMessage = null;
        _isBusy = true;

        try
        {
            var auth = await JS.InvokeAsync<IJSObjectReference>("import", "/js/auth.js");
            var loginSuccessful = await auth.InvokeAsync<bool>(
                "login", Input.Email, Input.Password, Input.RememberMe);

            if (loginSuccessful)
            {
                NavigationManager.NavigateTo(ReturnUrl ?? "/", forceLoad: true);
            }
            else
            {
                _errorMessage = "Inloggningen misslyckades, kontrollera inloggningsuppgifterna";
            }
        }
        catch (Exception ex)
        {
            _errorMessage = "Något gick fel, vänligen försök igen senare.";
            Logger.LogError(ex, "Login failed for {Email}", Input.Email);
        }
        finally
        {
            _isBusy = false;
        }
    }

    private void ToggleShowPassword()
    {
        if(_showPassword)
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
        [Required (ErrorMessage = "E-postadress måste fyllas i")]
        [EmailAddress(ErrorMessage = "Fyll i en giltlig e-postadress")]
        public string Email { get; set; } = "";

        [Required (ErrorMessage = "Lösenord måste fyllas i")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        public bool RememberMe { get; set; }
    }
}
