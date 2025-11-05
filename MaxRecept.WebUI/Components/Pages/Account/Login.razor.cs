using MaxRecept.Infrastructure.Persistence.Entities.Identity;
using MaxRecept.WebUI.IdentityTest;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.JSInterop;
using System.ComponentModel.DataAnnotations;

namespace MaxRecept.WebUI.Components.Pages.Account;

public partial class Login : ComponentBase
{
    [Inject] public required SignInManager<ApplicationUser> SignInManager { get; set; }
    [Inject] public required ILogger<Login> Logger { get; set; }
    [Inject] public required NavigationManager NavigationManager { get; set; }
    //[Inject] public required IdentityRedirectManager RedirectManager { get; set; }
    //[Inject] public required IHttpContextAccessor HttpContextAccessor { get; set; }
    //[Inject] HttpClient Http { get; set; } = default!;
    [Inject] public required IJSRuntime JS { get; set; }

    private IJSObjectReference? _authModule;

    private string? _errorMessage;

    [SupplyParameterFromForm]
    private InputModel Input { get; set; } = new();

    [SupplyParameterFromQuery]
    private string? ReturnUrl { get; set; }

    protected override async Task OnInitializedAsync()
    {
        // Clear the existing external cookie to ensure a clean login process
        //var http = HttpContextAccessor.HttpContext;
        //if (http != null && HttpMethods.IsGet(http.Request.Method))
        //    await http.SignOutAsync(IdentityConstants.ExternalScheme);

        //await Http.PostAsync("/auth/clear-external", content: null);

    }
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
            _authModule = await JS.InvokeAsync<IJSObjectReference>("import", "/js/auth.js");

        //await _authModule.InvokeVoidAsync("clearExternalCookie");
    }

    public async Task LoginUser()
    {
        // This doesn't count login failures towards account lockout
        // To enable password failures to trigger account lockout, set lockoutOnFailure: true
        //var result = await SignInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: false);
        //if (result.Succeeded)
        //{
        //    Logger.LogInformation("User logged in.");
        //    //RedirectManager.RedirectTo(ReturnUrl);
        //}
        //else if (result.RequiresTwoFactor)
        //{
        //    //RedirectManager.RedirectTo(
        //    //    "Account/LoginWith2fa",
        //    //    new() { ["returnUrl"] = ReturnUrl, ["rememberMe"] = Input.RememberMe });
        //}
        //else if (result.IsLockedOut)
        //{
        //    Logger.LogWarning("User account locked out.");
        //    //RedirectManager.RedirectTo("Account/Lockout");
        //}
        //else
        //{
        //    _errorMessage = "Error: Invalid login attempt.";
        //}


        /* ------------------------ */

        //var form = new FormUrlEncodedContent(new Dictionary<string, string>
        //{
        //    ["email"] = Input.Email,
        //    ["password"] = Input.Password,
        //    ["rememberMe"] = Input.RememberMe.ToString().ToLowerInvariant()
        //});

        //var resp = await Http.PostAsync("/auth/login", form);
        //if (resp.IsSuccessStatusCode)
        //{
        //    NavigationManager.NavigateTo(ReturnUrl ?? "/", forceLoad: true); // new circuit, fresh auth
        //    return;
        //}

        //_errorMessage = "Error: Invalid login attempt.";

        /* ------------------------ */

        //if (_authModule is null) return;

        //var result = await _authModule.InvokeAsync<object>(
        //    "login", Input.Email, Input.Password, Input.RememberMe, ReturnUrl);

        /* ------------------------ */


        //_errorMessage = null;

        //var form = new FormUrlEncodedContent(new Dictionary<string, string>
        //{
        //    ["email"] = Input.Email,
        //    ["password"] = Input.Password,
        //    ["rememberMe"] = Input.RememberMe.ToString().ToLowerInvariant()
        //});

        //var resp = await Http.PostAsync("/auth/login", form);

        //if (resp.IsSuccessStatusCode)
        //{
        //    // New cookie is set; force a hard reload so the Blazor circuit picks it up
        //    NavigationManager.NavigateTo(ReturnUrl ?? "/", forceLoad: true);
        //    return;
        //}

        //// Optional: inspect status to show a better message
        //_errorMessage = resp.StatusCode switch
        //{
        //    System.Net.HttpStatusCode.Unauthorized => "Invalid username/email or password.",
        //    (System.Net.HttpStatusCode)409 => "Two-factor required (not implemented here).",
        //    (System.Net.HttpStatusCode)423 => "Account is locked.",
        //    _ => "Login failed."
        //};

        /* ------------------------ */

        if (_authModule is null)
        {
            _errorMessage = "Auth module not loaded.";
            return;
        }

        _errorMessage = null;

        try
        {
            // Call our JavaScript 'login' function
            var loginSuccessful = await _authModule.InvokeAsync<bool>(
                "login", Input.Email, Input.Password, Input.RememberMe);

            if (loginSuccessful)
            {
                // IT WORKED. The browser has the cookie.
                // Now we force reload to get a new, authenticated circuit.
                NavigationManager.NavigateTo(ReturnUrl ?? "/", forceLoad: true);
            }
            else
            {
                // The fetch call returned a 401, 403, or other error.
                // Your /auth/login endpoint returned Unauthorized.
                _errorMessage = "Error: Invalid login attempt.";
            }
        }
        catch (Exception ex)
        {
            _errorMessage = $"Error: {ex.Message}";
        }
    }
    private sealed class InputModel
    {
        [Required]
        public string Email { get; set; } = "";

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }
    }
}
