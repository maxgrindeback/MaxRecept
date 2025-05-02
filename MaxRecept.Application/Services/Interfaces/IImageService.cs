namespace MaxRecept.Application.Services.Interfaces;

public interface IImageService
{
    Task<string> UploadImageAsync(string fileName, Stream stream);
}