using PearlPetal.Web.Constants;
using Microsoft.AspNetCore.Http;

namespace PearlPetal.Web.Services;

public static class ProductImageValidator
{
    public static string ValidateAndGetExtension(IFormFile file, long maxBytes)
    {
        if (file.Length == 0)
        {
            throw new InvalidOperationException("The uploaded file is empty.");
        }

        if (file.Length > maxBytes)
        {
            throw new InvalidOperationException($"The image must be smaller than {maxBytes / 1024 / 1024} MB.");
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!ProductImageRules.AllowedExtensions.Contains(extension))
        {
            throw new InvalidOperationException("Only JPG, PNG and WEBP images are allowed.");
        }

        var header = new byte[12];
        int bytesRead;
        using (var stream = file.OpenReadStream())
        {
            bytesRead = stream.ReadAtLeast(header, header.Length, throwOnEndOfStream: false);
        }

        if (bytesRead < 4)
        {
            throw new InvalidOperationException("The file is not a valid image.");
        }

        var expected = ProductImageRules.Signatures[extension];
        if (!header.Take(expected.Length).SequenceEqual(expected))
        {
            throw new InvalidOperationException("The file content does not match its extension.");
        }

        if (extension == ".webp" &&
            !(bytesRead >= 12 && header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50))
        {
            throw new InvalidOperationException("The file content does not match its extension.");
        }

        return extension;
    }
}
