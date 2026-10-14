using Hammerhead.Server.Errors;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Processing;

namespace Hammerhead.Server.Helpers.ImageHelper;

public static class ImagePolicy
{
    public const long MaxBytes = 5L * 1024 * 1024;
    public const long MaxPixels = 20_000_000;
    public const long MaxRequestBytes = 6L * 1024 * 1024;
}

public sealed record StoredImage(
    byte[] Data, 
    string ContentType, 
    string OriginalFileName
);

public sealed class ImageInspector
{
    public async Task<StoredImage> InspectImageAsync(byte[] bytes, string fileName, CancellationToken ct)
    {
        if (bytes.Length == 0 || bytes.LongLength > ImagePolicy.MaxBytes)
        {
            throw new ApiException(400, "Image must contain 1 byte to 5 MiB.");
        }

        var safeName = Path.GetFileName(fileName.Replace('\\', '/'));
        if (string.IsNullOrWhiteSpace(safeName) || safeName.Length > 255)
        {
            throw new ApiException(400, "Invalid image filename.");
        }

        var ext = Path.GetExtension(safeName).ToLowerInvariant();
        bool png = bytes.Length >= 8 && bytes.AsSpan(0, 8)
            .SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        bool jpeg = bytes.Length >= 3 && bytes[0] == 255 && bytes[1] == 216 && bytes[2] == 255;
        if (!((png && ext == ".png") || (jpeg && (ext == ".jpg" || ext == ".jpeg"))))
        {
            throw new ApiException(400, "Image must be a PNG or JPEG.");
        }

        try
        {
            using var input = new MemoryStream(bytes, writable: false);
            var info = await Image.IdentifyAsync(input, ct);
            if (info is null || (long)info.Width * info.Height > ImagePolicy.MaxPixels)
            {
                throw new ApiException(400, "Image is too large.");
            }
            input.Position = 0;
            using var image = await Image.LoadAsync(input, ct);
            if (image.Frames.Count != 1)
            {
                throw new ApiException(400, "Animated images are not supported.");
            }
            image.Mutate(x => x.AutoOrient());
            image.Metadata.ExifProfile = null;
            image.Metadata.IptcProfile = null;
            image.Metadata.XmpProfile = null;

            using var output = new MemoryStream();
            if (png)
            {
                await image.SaveAsync(output, new PngEncoder(), ct);
            } else
            {
                await image.SaveAsync(output, new JpegEncoder { Quality = 90 }, ct);
            }
            
            if (output.Length > ImagePolicy.MaxBytes)
            {
                throw new ApiException(400, "Normalized image exceeds 5 MiB.");
            }
            
            return new StoredImage(output.ToArray(), png ? "image/png" : "image/jpeg", safeName);
        } catch (UnknownImageFormatException)
        {
            throw new ApiException(400, "The file is not a supported image.");
        } catch (InvalidImageContentException)
        {
            throw new ApiException(400, "The image is corrupt.");
        }
    }
}