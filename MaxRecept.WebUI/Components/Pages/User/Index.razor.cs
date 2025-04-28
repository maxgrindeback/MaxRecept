using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.User
{
    public partial class Index : ComponentBase
    {
        [Parameter] public string Id { get; set; }

        [Inject] public required IUserService UserService { get; set; }

        public PublicUserInfoDto? PublicUserInfo { get; set; }
        protected override async Task OnInitializedAsync()
        {
            PublicUserInfo = await UserService.GetPublicUserInfoAsync(Id);
        }
    }
}
