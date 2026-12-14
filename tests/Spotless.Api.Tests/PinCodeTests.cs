using Spotless.Api.Data.Entities;
using Spotless.Api.Modules.Access;

namespace Spotless.Api.Tests;

public class PinCodeTests
{
    [Fact]
    public void Generate_returns_six_digits()
    {
        for (var i = 0; i < 100; i++)
        {
            var pin = PinCode.Generate();

            Assert.Equal(PinCode.Length, pin.Length);
            Assert.All(pin, c => Assert.True(char.IsDigit(c)));
            Assert.True(PinCode.IsWellFormed(pin));
        }
    }

    [Theory]
    [InlineData("123 456", "123456")]
    [InlineData("123-456", "123456")]
    [InlineData(null, "")]
    public void Normalize_keeps_only_digits(string? input, string expected)
    {
        Assert.Equal(expected, PinCode.Normalize(input));
    }

    [Theory]
    [InlineData("12345", false)]
    [InlineData("1234567", false)]
    [InlineData("abcdef", false)]
    [InlineData("000123", true)]
    public void IsWellFormed_requires_exactly_six_digits(string pin, bool expected)
    {
        Assert.Equal(expected, PinCode.IsWellFormed(pin));
    }

    [Fact]
    public void Hash_is_deterministic_and_ignores_formatting()
    {
        Assert.Equal(PinCode.Hash("123456"), PinCode.Hash("123456"));
        Assert.Equal(PinCode.Hash("123456"), PinCode.Hash("123 456"));
        Assert.NotEqual(PinCode.Hash("123456"), PinCode.Hash("123457"));
    }

    [Fact]
    public void Hash_does_not_contain_the_pin()
    {
        Assert.DoesNotContain("123456", PinCode.Hash("123456"));
    }
}

/// <summary>Wjazd na PIN korzysta z tych samych reguł co odczyt kamery.</summary>
public class PinEntryRulesTests
{
    private static readonly TimeSpan Warsaw = TimeSpan.FromHours(1);
    private static DateTimeOffset Friday(int hour, int minute) => new(2026, 12, 11, hour, minute, 0, Warsaw);

    private static AccessPermission Permission(VehiclePresence presence = VehiclePresence.Outside) => new()
    {
        PlateNumber = "WE4K721",
        EntryFrom = Friday(16, 45),
        EntryTo = Friday(20, 45),
        Status = PermissionStatus.Active,
        Presence = presence,
        Pin = PinCode.Hash("123456")
    };

    private static GateDecision EnterWithPin(AccessPermission permission, DateTimeOffset at) =>
        GateDecisionRules.Decide(
            AccessDirection.Entry,
            new PlateRead(permission.PlateNumber, 100, at),
            [permission],
            confidenceThreshold: 90);

    [Fact]
    public void Pin_opens_inside_entry_window()
    {
        Assert.True(EnterWithPin(Permission(), Friday(17, 0)).Open);
    }

    [Fact]
    public void Pin_does_not_open_before_entry_window()
    {
        var decision = EnterWithPin(Permission(), Friday(16, 30));

        Assert.False(decision.Open);
        Assert.Equal(DenyReason.OutsideWindow, decision.Reason);
    }

    [Fact]
    public void Pin_does_not_open_when_vehicle_is_already_inside()
    {
        var decision = EnterWithPin(Permission(VehiclePresence.Inside), Friday(17, 0));

        Assert.False(decision.Open);
        Assert.Equal(DenyReason.AlreadyInside, decision.Reason);
    }
}
