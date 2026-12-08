using Spotless.Api.Modules.Access;

namespace Spotless.Api.Tests;

public class PlateNumberTests
{
    [Theory]
    [InlineData("we 4k721", "WE4K721")]
    [InlineData("WE-4K721", "WE4K721")]
    [InlineData("  WE4K721 ", "WE4K721")]
    [InlineData("", "")]
    [InlineData(null, "")]
    public void Normalize_keeps_only_uppercase_letters_and_digits(string? input, string expected)
    {
        Assert.Equal(expected, PlateNumber.Normalize(input));
    }

    [Theory]
    [InlineData("WE 4K721", true)]
    [InlineData("KR1234", true)]
    [InlineData("WE1", false)]
    [InlineData("1WE4K72", false)]
    [InlineData("WE4K72199", false)]
    public void IsValid_accepts_polish_plates(string plate, bool expected)
    {
        Assert.Equal(expected, PlateNumber.IsValid(plate));
    }
}
