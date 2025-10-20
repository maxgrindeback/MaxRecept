using MaxRecept.Application.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;

namespace MaxRecept.WebUI.Components.Shared;
public partial class ImagePicker : ComponentBase
{
    [Inject] public required IImageService ImageService { get; set; }
    [Parameter] public EventCallback<(string originalFileName, string blobFileName, string url)> OnImageUploaded { get; set; }

    //private readonly string uploaderId = $"file-uploader-{Guid.NewGuid()}";

    private const string DefaultDragClass = "relative rounded-lg border-2 border-dashed pa-4 mt-4 mud-width-full mud-height-full";
    private string _dragClass = DefaultDragClass;
    private MudFileUpload<IReadOnlyList<IBrowserFile>>? _fileUpload;

    private async Task ClearAsync()
    {
        await (_fileUpload?.ClearAsync() ?? Task.CompletedTask);
        ClearDragClass();
    }

    private async void OnInputFileChanged(InputFileChangeEventArgs e)
    {
        ClearDragClass();

        await using var stream = e.File.OpenReadStream(maxAllowedSize: 3 * 1024 * 1024);
        if (stream is null) return;

        var blobFileName = Guid.NewGuid().ToString() + Path.GetExtension(e.File.Name);
        var url = await ImageService.UploadImageAsync(blobFileName, stream);

        await OnImageUploaded.InvokeAsync((e.File.Name, blobFileName, url));
    }

    private void SetDragClass()
        => _dragClass = $"{DefaultDragClass} mud-border-primary";

    private void ClearDragClass()
        => _dragClass = DefaultDragClass;
}