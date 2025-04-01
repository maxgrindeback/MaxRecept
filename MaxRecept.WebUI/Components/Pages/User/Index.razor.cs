using MaxRecept.Application.Services;
using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.User
{
    public partial class Index : ComponentBase
    {
        [Parameter] public int Id { get; set; }

        [Inject] public required IUserService UserService { get; set; }

        public PublicUserInfo? PublicUserInfo { get; set; }
        protected override async Task OnInitializedAsync()
        {
            PublicUserInfo = await UserService.GetPublicUserInfo("769adaa3-8848-48e2-8a6b-cbe6d977e644");
        }
    }
}
