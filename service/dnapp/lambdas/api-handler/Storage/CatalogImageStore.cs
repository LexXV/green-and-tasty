using Amazon.S3;
using Amazon.S3.Model;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;

namespace APIHandler.Storage;

internal sealed class CatalogImageStore(IAmazonS3 objects, string bucket, string region)
{
    internal async Task<string> SaveLocationAsync(string id, string imageBase64)
    {
        byte[] bytes;
        IImageFormat format;
        try
        {
            bytes = Convert.FromBase64String(imageBase64);
            // Preserve the original bytes. Only inspect the format header.
            format = Image.DetectFormat(bytes);
        }
        catch (Exception error) when (error is FormatException or UnknownImageFormatException)
        {
            throw new DomainException(400, "Provide a valid location image.");
        }

        var key = $"assets/img/locations/{id}.{format.FileExtensions.First()}";
        using var stream = new MemoryStream(bytes, writable: false);
        await objects.PutObjectAsync(new PutObjectRequest
        {
            BucketName = bucket,
            Key = key,
            InputStream = stream,
            ContentType = format.DefaultMimeType
        });
        var path = string.Join('/', key.Split('/').Select(Uri.EscapeDataString));
        return $"https://{bucket}.s3.{region}.amazonaws.com/{path}";
    }
}
