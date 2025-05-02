using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.Services;

namespace MaxRecept.Application.Services;
public class ImageService : IImageService
{
    private readonly IImageStorage _imageStorage;

    public ImageService(IImageStorage imageStorage)
    {
        _imageStorage = imageStorage;
    }

    public async Task<string> UploadImageAsync(string fileName, Stream stream)
    {
        return await _imageStorage.UploadImageAsync(fileName, stream);
    }
}