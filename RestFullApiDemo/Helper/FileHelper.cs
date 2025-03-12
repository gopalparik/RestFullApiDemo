using Azure.Storage.Blobs;

namespace RestFullApiDemo.Helper
{
    public static class FileHelper
    {
        public static async Task<string> UploadImage(IFormFile file)
        {
            string guidName = Guid.NewGuid().ToString();
            string connectionString = "DefaultEndpointsProtocol=https;AccountName=shoppingstoragebs;AccountKey=D0a55MW2AArUW6tUqBJZLdyMxtlFHJemPb6T1TQ3JSVk8EuI3p9+RzSxEnkyCIZDVsB4PnMkV3Mk+AStadlfJA==;EndpointSuffix=core.windows.net";
            string container = "bookphotos";
            BlobContainerClient blobContainer = new BlobContainerClient(connectionString, container);
            BlobClient blobclient = blobContainer.GetBlobClient(guidName + file.FileName);

            MemoryStream ms = new MemoryStream();
            await file.CopyToAsync(ms);
            ms.Position = 0;
            
            await blobclient.UploadAsync(ms);
            return blobclient.Uri.AbsoluteUri;
        }

        public static async Task<string> UploadBookFile(IFormFile file)
        {
            string guidName = Guid.NewGuid().ToString();
            string connectionString = "DefaultEndpointsProtocol=https;AccountName=shoppingstoragebs;AccountKey=D0a55MW2AArUW6tUqBJZLdyMxtlFHJemPb6T1TQ3JSVk8EuI3p9+RzSxEnkyCIZDVsB4PnMkV3Mk+AStadlfJA==;EndpointSuffix=core.windows.net";
            string container = "bookfileurl";
            BlobContainerClient blobContainer = new BlobContainerClient(connectionString, container);
            BlobClient blobclient = blobContainer.GetBlobClient(guidName + file.FileName);

            MemoryStream ms = new MemoryStream();
            await file.CopyToAsync(ms);
            ms.Position = 0;

            await blobclient.UploadAsync(ms);
            return blobclient.Uri.AbsoluteUri;
        }
    }
}
