using MaxRecept.Application.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Shared;
public partial class ImagePicker : ComponentBase
{
    [Inject] public required IImageService ImageService { get; set; }
    [Parameter] public EventCallback<(string originalFileName, string blobFileName, string url)> OnImageUploaded { get; set; }

    private readonly string uploaderId = $"file-uploader-{Guid.NewGuid()}";

    private async Task OnImageSelected(IEnumerable<FluentInputFileEventArgs> files)
    {
        var file = files.FirstOrDefault();
        if (file?.Stream == null) return;

        await using var stream = file.Stream;

        var blobFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.Name);
        var url = await ImageService.UploadImageAsync(blobFileName, stream);

        await OnImageUploaded.InvokeAsync((file.Name, blobFileName, url));
    }
}