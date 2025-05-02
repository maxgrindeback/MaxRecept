namespace MaxRecept.Domain.Services;

public interface IImageStorage
{
    Task<string> UploadImageAsync(string fileName, Stream fileStream);
}