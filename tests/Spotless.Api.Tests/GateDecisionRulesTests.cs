using Spotless.Api.Data.Entities;
using Spotless.Api.Modules.Access;

namespace Spotless.Api.Tests;

/// <summary>
/// Przypadki z kryteriów akceptacji: rezerwacja R-1024, tablica WE 4K721,
/// piątek 17:00–21:00, okno wjazdu 16:45–20:45, próg pewności 90%.
/// </summary>
public class GateDecisionRulesTests
{
    private const int Threshold = 90;
    private static readonly TimeSpan Warsaw = TimeSpan.FromHours(1); // grudzień – czas zimowy

    private static DateTimeOffset Friday(int hour, int minute) => new(2026, 12, 11, hour, minute, 0, Warsaw);

    private static AccessPermission Permission(
        PermissionStatus status = PermissionStatus.Active,
        VehiclePresence presence = VehiclePresence.Outside) => new()
    {
        PlateNumber = "WE4K721",
        EntryFrom = Friday(16, 45),
        EntryTo = Friday(20, 45),
        Status = status,
        Presence = presence
    };

    private static GateDecision Entry(string plate, int confidence, DateTimeOffset at, params AccessPermission[] permissions) =>
        GateDecisionRules.Decide(AccessDirection.Entry, new PlateRead(plate, confidence, at), permissions, Threshold);

    [Fact]
    public void Opens_for_matching_plate_inside_window()
    {
        var permission = Permission();

        var decision = Entry("WE4K721", 96, Friday(16, 50), permission);

        Assert.True(decision.Open);
        Assert.Same(permission, decision.Permission);
        Assert.Null(decision.Reason);
    }

    [Fact]
    public void Denies_one_minute_before_window_and_says_when_entry_is_possible()
    {
        var decision = Entry("WE4K721", 96, Friday(16, 44), Permission());

        Assert.False(decision.Open);
        Assert.Equal(DenyReason.OutsideWindow, decision.Reason);
        Assert.Contains("16:45", decision.Message);
    }

    [Theory]
    [InlineData(16, 45)]
    [InlineData(20, 45)]
    public void Opens_on_window_boundaries(int hour, int minute)
    {
        var decision = Entry("WE4K721", 96, Friday(hour, minute), Permission());

        Assert.True(decision.Open);
    }

    [Fact]
    public void Denies_after_window()
    {
        var decision = Entry("WE4K721", 96, Friday(20, 46), Permission());

        Assert.False(decision.Open);
        Assert.Equal(DenyReason.OutsideWindow, decision.Reason);
    }

    [Fact]
    public void Low_confidence_read_is_denied_with_low_confidence_reason()
    {
        var decision = Entry("WE4K72I", 78, Friday(17, 10), Permission());

        Assert.False(decision.Open);
        Assert.Equal(DenyReason.LowConfidence, decision.Reason);
    }

    [Theory]
    [InlineData(89, false)]
    [InlineData(90, true)]
    public void Confidence_threshold_is_inclusive(int confidence, bool expectedOpen)
    {
        var decision = Entry("WE4K721", confidence, Friday(17, 0), Permission());

        Assert.Equal(expectedOpen, decision.Open);
    }

    [Fact]
    public void Plate_differing_by_one_character_is_never_let_in()
    {
        var decision = Entry("WE4K724", 99, Friday(17, 0), Permission());

        Assert.False(decision.Open);
        Assert.Equal(DenyReason.NoPermission, decision.Reason);
    }

    [Fact]
    public void Read_plate_is_normalized_before_matching()
    {
        var decision = Entry("we 4k721", 96, Friday(17, 0), Permission());

        Assert.True(decision.Open);
    }

    [Fact]
    public void Second_entry_is_denied_while_vehicle_is_inside()
    {
        var decision = Entry("WE4K721", 96, Friday(18, 0), Permission(presence: VehiclePresence.Inside));

        Assert.False(decision.Open);
        Assert.Equal(DenyReason.AlreadyInside, decision.Reason);
    }

    [Fact]
    public void Revoked_permission_is_denied()
    {
        var decision = Entry("WE4K721", 96, Friday(17, 32), Permission(status: PermissionStatus.Revoked));

        Assert.False(decision.Open);
        Assert.Equal(DenyReason.Revoked, decision.Reason);
    }

    [Fact]
    public void Exit_is_always_allowed_even_after_revocation()
    {
        var permission = Permission(status: PermissionStatus.Revoked, presence: VehiclePresence.Inside);

        var decision = GateDecisionRules.Decide(
            AccessDirection.Exit, new PlateRead("WE4K721", 40, Friday(23, 0)), [permission], Threshold);

        Assert.True(decision.Open);
        Assert.Same(permission, decision.Permission);
    }
}
