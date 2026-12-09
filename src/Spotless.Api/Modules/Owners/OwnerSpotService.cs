using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NetTopologySuite.Geometries;
using Spotless.Api.Data;
using Spotless.Api.Data.Entities;
using Spotless.Api.Modules.Support;

namespace Spotless.Api.Modules.Owners;

/// <summary>
/// Etap 1 – „Moje miejsca”. Rola PrivateOwner widzi i zmienia TYLKO własne miejsca
/// (własność przez Parking.OwnerId, użytkownik z CurrentUser).
/// </summary>
public sealed class OwnerSpotService(SpotlessDbContext db, CurrentUser me, IOptions<OwnersOptions> options)
{
    private OwnersOptions Options => options.Value;

    /// <summary>Waliduje; rzuca OwnerValidationException z błędami pól.</summary>
    public async Task<OwnerSpotResponse> CreateAsync(CreateSpotRequest r, CancellationToken ct)
    {
        var ownerId = await RequireOwnerAsync(ct);
        ThrowIfInvalid(OwnerSpotRules.Validate(r, Options));

        var location = new Point(r.Longitude!.Value, r.Latitude!.Value) { SRID = 4326 };
        var parking = new Parking
        {
            Name = r.ParkingName.Trim(),
            Address = r.Address.Trim(),
            Location = location,
            OwnerId = ownerId,
        };
        var spot = new Spot
        {
            Parking = parking,
            Location = (Point)location.Copy(),
            Status = SpotStatus.Active,
        };
        Apply(spot, r.Number, r.Floor, r.HourlyRate, r.Deposit, r.BufferMinutes, r.AccessInstructions, r.Type, r.MaxHeightCm);

        db.Parkings.Add(parking);
        db.Spots.Add(spot);
        await db.SaveChangesAsync(ct);
        return ToResponse(spot);
    }

    public async Task<List<OwnerSpotResponse>> GetMineAsync(CancellationToken ct)
    {
        var ownerId = await RequireOwnerAsync(ct);
        var spots = await db.Spots.AsNoTracking()
            .Include(s => s.Parking)
            .Where(s => s.Parking.OwnerId == ownerId)
            .OrderBy(s => s.Parking.Name).ThenBy(s => s.Number)
            .ToListAsync(ct);
        return spots.Select(ToResponse).ToList();
    }

    public async Task<OwnerSpotResponse> UpdateAsync(Guid spotId, UpdateSpotRequest r, CancellationToken ct)
    {
        var ownerId = await RequireOwnerAsync(ct);
        var spot = await db.Spots.Include(s => s.Parking).FirstOrDefaultAsync(s => s.Id == spotId, ct)
            ?? throw new OwnersException(404, "Nie ma takiego miejsca.");
        if (spot.Parking.OwnerId != ownerId)
            throw new OwnersException(403, "To miejsce nie należy do Ciebie.");

        ThrowIfInvalid(OwnerSpotRules.Validate(r, Options));

        // Rezerwacje trzymają warunki z chwili zakupu – zmiana dotyczy tylko nowych rezerwacji.
        Apply(spot, r.Number, r.Floor, r.HourlyRate, r.Deposit, r.BufferMinutes, r.AccessInstructions, r.Type, r.MaxHeightCm);
        await db.SaveChangesAsync(ct);
        return ToResponse(spot);
    }

    /// <summary>Bieżący użytkownik musi istnieć i mieć rolę PrivateOwner.</summary>
    private async Task<Guid> RequireOwnerAsync(CancellationToken ct)
    {
        Guid id;
        try { id = me.Id; }
        catch (SupportException e) { throw new OwnersException(e.Status, e.Message); }

        var role = await db.Users.Where(u => u.Id == id).Select(u => (UserRole?)u.Role).FirstOrDefaultAsync(ct);
        if (role is null) throw new OwnersException(401, "Nie ma takiego użytkownika.");
        if (role != UserRole.PrivateOwner) throw new OwnersException(403, "Tylko prywatny właściciel może zarządzać miejscami.");
        return id;
    }

    private static void ThrowIfInvalid(Dictionary<string, string[]> errors)
    {
        if (errors.Count > 0) throw new OwnerValidationException(errors);
    }

    private static void Apply(Spot s, string number, string? floor, decimal hourlyRate, decimal deposit,
        int bufferMinutes, string? instructions, SpotType type, int? maxHeightCm)
    {
        s.Number = number.Trim();
        s.Floor = string.IsNullOrWhiteSpace(floor) ? null : floor.Trim();
        s.HourlyRate = hourlyRate;
        s.Deposit = deposit;
        s.BufferMinutes = bufferMinutes;
        s.AccessInstructions = string.IsNullOrWhiteSpace(instructions) ? null : instructions.Trim();
        s.Type = type;
        s.MaxHeightCm = maxHeightCm;
    }

    private static OwnerSpotResponse ToResponse(Spot s) => new(
        s.Id, s.ParkingId, s.Parking.Name, s.Parking.Address,
        s.Parking.Location.X, s.Parking.Location.Y,   // X = długość, Y = szerokość
        s.Number, s.Floor, s.Type, s.Status, s.HourlyRate, s.Deposit, s.BufferMinutes,
        s.AccessInstructions, s.MaxHeightCm);
}

/// <summary>Błędy walidacji pól – kontroler zamienia je na 400 ValidationProblem.</summary>
public sealed class OwnerValidationException(Dictionary<string, string[]> errors) : Exception("Niepoprawne dane.")
{
    public Dictionary<string, string[]> Errors { get; } = errors;
}
