namespace PearlPetal.Web.Constants;

public static class ProductImageRules
{
    public static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

    public static readonly Dictionary<string, byte[]> Signatures = new()
    {
        [".jpg"] = new byte[] { 0xFF, 0xD8, 0xFF },
        [".jpeg"] = new byte[] { 0xFF, 0xD8, 0xFF },
        [".png"] = new byte[] { 0x89, 0x50, 0x4E, 0x47 },
        [".webp"] = new byte[] { 0x52, 0x49, 0x46, 0x46 }
    };
}
