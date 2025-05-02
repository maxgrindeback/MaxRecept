using Azure.Storage.Blobs;
using MaxRecept.Domain.Services;

namespace MaxRecept.Infrastructure.Services;
public class AzureBlobImageStorage : IImageStorage
{
    private readonly BlobContainerClient _containerClient;

    public AzureBlobImageStorage(string blobSasUrl, string containerName)
    {
        var serviceClient = new BlobServiceClient(new Uri(blobSasUrl));
        _containerClient = serviceClient.GetBlobContainerClient(containerName);
    }

    public async Task<string> UploadImageAsync(string fileName, Stream fileStream)
    {
        var blobClient = _containerClient.GetBlobClient(fileName);
        await blobClient.UploadAsync(fileStream, overwrite: true);
        return blobClient.Uri.ToString();
    }
}
