using System.Security.Cryptography;
using Microsoft.Extensions.Options;

namespace Spotless.Api.Modules.Support;

/// <summary>
/// Zapis zdjęcia zgłoszenia. Skrót SHA-256 liczy serwer (zdjęcia nie da się potem podmienić bez śladu).
/// Na razie folder lokalny; później magazyn plików w chmurze (zdjęcia trzymamy ok. 30 dni – RODO).
/// </summary>
public sealed class PhotoStore(IWebHostEnvironment env, IOptions<SupportOptions> options)
{
    private static readonly string[] AllowedExtensions = ["jpg", "jpeg", "png", "webp", "heic"];

    public async Task<(string Path, string Sha256)> SaveAsync(Guid userId, IFormFile file, CancellationToken ct)
    {
        var o = options.Value;
        if (file.Length == 0) throw new SupportException(400, "Brak zdjęcia.");
        if (file.Length > o.MaxPhotoMb * 1024L * 1024L)
            throw new SupportException(400, $"Zdjęcie jest za duże (maks. {o.MaxPhotoMb} MB).");
        if (!(file.ContentType ?? "").StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            throw new SupportException(400, "To nie jest zdjęcie.");

        byte[] bytes;
        using (var ms = new MemoryStream())
        {
            await file.CopyToAsync(ms, ct);
            bytes = ms.ToArray();
        }
        var sha = Convert.ToHexStringLower(SHA256.HashData(bytes));

        var ext = Path.GetExtension(file.FileName).TrimStart('.').ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext)) ext = "jpg";

        var relative = $"{userId}/{Guid.NewGuid()}.{ext}";
        var full = Path.Combine(env.ContentRootPath, o.PhotoFolder, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        await File.WriteAllBytesAsync(full, bytes, ct);

        return ($"{o.PhotoFolder}/{relative}", sha);
    }
}
