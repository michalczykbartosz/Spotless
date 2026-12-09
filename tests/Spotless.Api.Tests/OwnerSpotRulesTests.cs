using Spotless.Api.Data.Entities;
using Spotless.Api.Modules.Owners;

namespace Spotless.Api.Tests;

/// <summary>
/// Walidacja ustawień właściciela (notatka 19.11): stawka > 0, kaucja 50–200 zł, bufor 15/30/45 min.
/// </summary>
public class OwnerSpotRulesTests
{
    private static readonly OwnersOptions Options = new();

    private static CreateSpotRequest ValidCreate() => new(
        ParkingName: "Garaż pod blokiem", Address: "al. Rejtana 12, Rzeszów",
        Longitude: 22.0004, Latitude: 50.0262, Number: "17", Floor: "-1",
        HourlyRate: 8m, Deposit: 100m, BufferMinutes: 15,
        AccessInstructions: "Brama od strony parku, kod na miejscu.", Type: SpotType.Garage, MaxHeightCm: 210);

    private static UpdateSpotRequest ValidUpdate() => new(
        Number: "17", Floor: "-1", HourlyRate: 8m, Deposit: 100m, BufferMinutes: 30,
        AccessInstructions: null, Type: SpotType.Standard, MaxHeightCm: null);

    [Fact]
    public void Valid_create_request_has_no_errors() =>
        Assert.Empty(OwnerSpotRules.Validate(ValidCreate(), Options));

    [Fact]
    public void Valid_update_request_has_no_errors() =>
        Assert.Empty(OwnerSpotRules.Validate(ValidUpdate(), Options));

    // Stawka godzinowa > 0
    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("-0.01")]
    public void Hourly_rate_must_be_positive(string rate)
    {
        var errors = OwnerSpotRules.Validate(ValidUpdate() with { HourlyRate = decimal.Parse(rate, System.Globalization.CultureInfo.InvariantCulture) }, Options);
        Assert.Equal(["HourlyRate"], errors.Keys);
    }

    [Theory]
    [InlineData("0.01")]
    [InlineData("8")]
    [InlineData("150.50")]
    public void Positive_hourly_rate_is_valid(string rate) =>
        Assert.True(OwnerSpotRules.IsValidHourlyRate(decimal.Parse(rate, System.Globalization.CultureInfo.InvariantCulture)));

    // Kaucja 50–200 zł (granice włącznie)
    [Theory]
    [InlineData("50", true)]
    [InlineData("50.00", true)]
    [InlineData("125", true)]
    [InlineData("200", true)]
    [InlineData("49.99", false)]
    [InlineData("200.01", false)]
    [InlineData("0", false)]
    [InlineData("-100", false)]
    public void Deposit_must_be_between_50_and_200(string deposit, bool expected) =>
        Assert.Equal(expected, OwnerSpotRules.IsValidDeposit(decimal.Parse(deposit, System.Globalization.CultureInfo.InvariantCulture), Options));

    [Fact]
    public void Invalid_deposit_reports_deposit_field()
    {
        var errors = OwnerSpotRules.Validate(ValidCreate() with { Deposit = 20m }, Options);
        Assert.Equal(["Deposit"], errors.Keys);
    }

    // Bufor 15, 30 lub 45 min
    [Theory]
    [InlineData(15, true)]
    [InlineData(30, true)]
    [InlineData(45, true)]
    [InlineData(0, false)]
    [InlineData(10, false)]
    [InlineData(20, false)]
    [InlineData(60, false)]
    [InlineData(-15, false)]
    public void Buffer_must_be_15_30_or_45(int minutes, bool expected) =>
        Assert.Equal(expected, OwnerSpotRules.IsValidBuffer(minutes, Options));

    [Fact]
    public void Invalid_buffer_reports_buffer_field()
    {
        var errors = OwnerSpotRules.Validate(ValidUpdate() with { BufferMinutes = 20 }, Options);
        Assert.Equal(["BufferMinutes"], errors.Keys);
    }

    [Fact]
    public void Limits_come_from_options()
    {
        var custom = new OwnersOptions { MinDeposit = 10m, MaxDeposit = 300m, AllowedBufferMinutes = [60] };
        var errors = OwnerSpotRules.Validate(ValidUpdate() with { Deposit = 250m, BufferMinutes = 60 }, custom);
        Assert.Empty(errors);
    }

    // Pozostałe pola
    [Fact]
    public void All_invalid_settings_are_reported_together()
    {
        var errors = OwnerSpotRules.Validate(
            ValidUpdate() with { HourlyRate = 0m, Deposit = 500m, BufferMinutes = 5, Number = " ", MaxHeightCm = 0 }, Options);
        Assert.Equal(
            new[] { "BufferMinutes", "Deposit", "HourlyRate", "MaxHeightCm", "Number" },
            errors.Keys.Order());
    }

    [Fact]
    public void Missing_location_is_an_error()
    {
        var errors = OwnerSpotRules.Validate(ValidCreate() with { Longitude = null, Latitude = null }, Options);
        Assert.Equal(new[] { "Latitude", "Longitude" }, errors.Keys.Order());
    }

    [Theory]
    [InlineData(181, 50)]
    [InlineData(-181, 50)]
    [InlineData(22, 91)]
    [InlineData(22, -91)]
    public void Location_out_of_range_is_an_error(double lng, double lat) =>
        Assert.NotEmpty(OwnerSpotRules.Validate(ValidCreate() with { Longitude = lng, Latitude = lat }, Options));

    [Fact]
    public void Parking_name_and_address_are_required()
    {
        var errors = OwnerSpotRules.Validate(ValidCreate() with { ParkingName = "", Address = "   " }, Options);
        Assert.Equal(new[] { "Address", "ParkingName" }, errors.Keys.Order());
    }

    [Fact]
    public void Unknown_spot_type_is_an_error()
    {
        var errors = OwnerSpotRules.Validate(ValidUpdate() with { Type = (SpotType)99 }, Options);
        Assert.Equal(["Type"], errors.Keys);
    }

    [Fact]
    public void Too_long_access_instructions_are_an_error()
    {
        var errors = OwnerSpotRules.Validate(
            ValidUpdate() with { AccessInstructions = new string('x', OwnerSpotRules.MaxInstructionsLength + 1) }, Options);
        Assert.Equal(["AccessInstructions"], errors.Keys);
    }
}
