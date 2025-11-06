using MaxRecept.WebUI.IdentityTest;
using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Account.Shared;

public partial class StatusMessage : ComponentBase
{
    [Inject] public required IHttpContextAccessor HttpContextAccessor { get; set; }
    [Parameter] public string? Message { get; set; }
    private string? DisplayMessage => Message ?? _messageFromCookie;
    private string? _messageFromCookie;

    protected override void OnInitialized()
    {
        var http = HttpContextAccessor.HttpContext;
        if (http is null)
            return;

        //_messageFromCookie = http.Request.Cookies[IdentityRedirectManager.StatusCookieName];

        if (_messageFromCookie is not null)
        {
            //http.Response.Cookies.Delete(IdentityRedirectManager.StatusCookieName);
        }
    }
}
