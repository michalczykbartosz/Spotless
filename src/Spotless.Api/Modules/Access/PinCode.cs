using System.Security.Cryptography;
using System.Text;

namespace Spotless.Api.Modules.Access;

/// <summary>
/// Jednorazowy 6-cyfrowy kod PIN do szlabanu – alternatywa dla odczytu tablicy.
/// W bazie trzymamy tylko skrót kodu, sam kod kierowca dostaje raz.
/// </summary>
public static class PinCode
{
    public const int Length = 6;

    public static string Generate() =>
        RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");

    /// <summary>Usuwa spacje i myślniki: "123 456" → "123456".</summary>
    public static string Normalize(string? pin) =>
        pin is null ? string.Empty : new string(pin.Where(char.IsDigit).ToArray());

    public static bool IsWellFormed(string? pin) => Normalize(pin).Length == Length;

    public static string Hash(string pin) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("spotless-pin:" + Normalize(pin))));
}
