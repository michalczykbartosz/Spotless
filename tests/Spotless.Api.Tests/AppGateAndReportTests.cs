using Spotless.Api.Data.Entities;
using Spotless.Api.Modules.Access;

namespace Spotless.Api.Tests;

public class GeoDistanceTests
{
    private const double ParkingLat = 52.2318;
    private const double ParkingLng = 21.0110;

    [Fact]
    public void Same_point_is_zero_meters()
    {
        Assert.Equal(0, GeoDistance.Meters(ParkingLat, ParkingLng, ParkingLat, ParkingLng), 3);
    }

    [Fact]
    public void Phone_about_20_meters_away_is_close_enough()
    {
        var distance = GeoDistance.Meters(ParkingLat + 0.00018, ParkingLng, ParkingLat, ParkingLng);

        Assert.InRange(distance, 15, 25);
        Assert.True(distance <= AppGateController.MaxDistanceMeters);
    }

    [Fact]
    public void Phone_about_600_meters_away_is_too_far()
    {
        var distance = GeoDistance.Meters(ParkingLat + 0.0054, ParkingLng, ParkingLat, ParkingLng);

        Assert.InRange(distance, 580, 620);
        Assert.True(distance > AppGateController.MaxDistanceMeters);
    }
}

public class AccessReportCalculatorTests
{
    private static readonly DateTimeOffset From = new(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset To = new(2026, 12, 8, 0, 0, 0, TimeSpan.Zero);

    private static EntryEvent Opened(OpenSource source, bool withPermission = true) => new()
    {
        Result = EntryResult.Opened,
        Source = source,
        PermissionId = withPermission ? Guid.NewGuid() : null,
        OccurredAt = From.AddHours(1)
    };

    private static EntryEvent Denied(string reason) => new()
    {
        Result = EntryResult.Denied,
        DenyReason = reason,
        OccurredAt = From.AddHours(1)
    };

    [Fact]
    public void Share_counts_lpr_app_and_pin_as_automatic()
    {
        var events = Enumerable.Range(0, 95).Select(_ => Opened(OpenSource.Lpr))
            .Concat(Enumerable.Range(0, 4).Select(_ => Opened(OpenSource.App)))
            .Append(Opened(OpenSource.Manual));

        var report = AccessReportCalculator.Calculate(events, From, To);

        Assert.Equal(100, report.EntriesWithPermission);
        Assert.Equal(99, report.AutomaticEntries);
        Assert.Equal(0.99, report.AutomaticShare);
        Assert.True(report.TargetMet);
        Assert.Equal(95, report.EntriesBySource["Lpr"]);
        Assert.Equal(1, report.EntriesBySource["Manual"]);
    }

    [Fact]
    public void Target_is_not_met_below_99_percent()
    {
        var events = Enumerable.Range(0, 9).Select(_ => Opened(OpenSource.Lpr))
            .Append(Opened(OpenSource.Manual));

        var report = AccessReportCalculator.Calculate(events, From, To);

        Assert.Equal(0.9, report.AutomaticShare);
        Assert.False(report.TargetMet);
    }

    [Fact]
    public void No_entries_gives_no_share()
    {
        var report = AccessReportCalculator.Calculate([Denied("NoPermission")], From, To);

        Assert.Null(report.AutomaticShare);
        Assert.False(report.TargetMet);
    }

    [Fact]
    public void Entries_without_permission_are_not_counted()
    {
        var report = AccessReportCalculator.Calculate(
            [Opened(OpenSource.Lpr), Opened(OpenSource.Manual, withPermission: false)], From, To);

        Assert.Equal(1, report.EntriesWithPermission);
        Assert.Equal(1.0, report.AutomaticShare);
    }

    [Fact]
    public void Denials_are_grouped_by_reason()
    {
        var report = AccessReportCalculator.Calculate(
            [Denied("LowConfidence"), Denied("LowConfidence"), Denied("OutsideWindow")], From, To);

        Assert.Equal(2, report.DenialsByReason["LowConfidence"]);
        Assert.Equal(1, report.DenialsByReason["OutsideWindow"]);
    }
}
