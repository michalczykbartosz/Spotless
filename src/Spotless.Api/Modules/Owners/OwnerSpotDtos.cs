using Spotless.Api.Data.Entities;

namespace Spotless.Api.Modules.Owners;

/// <summary>Dodanie miejsca razem z parkingiem (notatka 28.10 – definicja miejsca).</summary>
public sealed record CreateSpotRequest(
    string ParkingName,             // np. "Garaż pod blokiem, Rejtana 12"
    string Address,                 // np. "al. Rejtana 12, Rzeszów"
    double? Longitude,              // długość geograficzna, np. 22.0004
    double? Latitude,               // szerokość geograficzna, np. 50.0262
    string Number,                  // np. "17"
    string? Floor,                  // np. "-1"
    decimal HourlyRate,             // zł/h, > 0
    decimal Deposit,                // zł, 50–200
    int BufferMinutes,              // 15, 30 lub 45
    string? AccessInstructions,     // nawigacja ostatniej mili
    SpotType Type = SpotType.Standard,
    int? MaxHeightCm = null);

/// <summary>Zmiana ustawień miejsca (pełna podmiana pól miejsca; parking bez zmian).</summary>
public sealed record UpdateSpotRequest(
    string Number,
    string? Floor,
    decimal HourlyRate,
    decimal Deposit,
    int BufferMinutes,
    string? AccessInstructions,
    SpotType Type = SpotType.Standard,
    int? MaxHeightCm = null);

public sealed record OwnerSpotResponse(
    Guid Id,
    Guid ParkingId,
    string ParkingName,
    string Address,
    double Longitude,
    double Latitude,
    string Number,
    string? Floor,
    SpotType Type,
    SpotStatus Status,
    decimal HourlyRate,
    decimal Deposit,
    int BufferMinutes,
    string? AccessInstructions,
    int? MaxHeightCm);
