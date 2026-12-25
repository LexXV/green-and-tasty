using System.Net;
using Amazon.S3;
using Amazon.S3.Model;

namespace APIHandler.Storage;

internal sealed class ProfileImageStore(IProfileImageRepository mappings, string table,
    IAmazonS3 objects, string bucket, TimeProvider clock)
{
    private Task<string> SignAsync(string key) =>
        objects.GetPreSignedURLAsync(new GetPreSignedUrlRequest
        {
            BucketName = bucket,
            Key = key,
            Verb = HttpVerb.GET,
            Expires = clock.GetUtcNow().AddHours(1).UtcDateTime
        });

    internal async Task<string?> GetUrlAsync(string subject)
    {
        var image = await mappings.GetAsync(table, subject);
        return image == null ? null : await SignAsync(image.ImageKey);
    }

    // A URL confirms identical bytes. A new or replaced image needs a fresh lookup.
    internal async Task<string?> SaveAsync(string subject, byte[] bytes)
    {
        var key = $"profile-img/user_{subject}";
        var previous = await mappings.GetAsync(table, subject);
        if (previous?.ImageKey == key && await MatchesAsync(key, bytes))
            return await SignAsync(key);

        using var stream = new MemoryStream(bytes, writable: false);
        await objects.PutObjectAsync(new PutObjectRequest
        {
            BucketName = bucket,
            Key = key,
            InputStream = stream,
            ContentType = "image/png"
        });
        await mappings.SaveAsync(table, new ProfileImageEntity(subject, key));
        return null;
    }

    private async Task<bool> MatchesAsync(string key, byte[] bytes)
    {
        try
        {
            using var image = await objects.GetObjectAsync(bucket, key);
            using var existing = new MemoryStream();
            await image.ResponseStream.CopyToAsync(existing);
            return existing.GetBuffer().AsSpan(0, (int)existing.Length).SequenceEqual(bytes);
        }
        catch (AmazonS3Exception error) when (error.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }
    }
}
