using Spotless.Api.Data.Entities;

namespace Spotless.Api.Modules.Access;

public record AccessPermissionDto(
    Guid Id,
    Guid ReservationId,
    Guid ParkingId,
    string PlateNumber,
    DateTimeOffset EntryFrom,
    DateTimeOffset EntryTo,
    PermissionStatus Status,
    VehiclePresence Presence,
    DateTimeOffset UpdatedAt)
{
    public static AccessPermissionDto From(AccessPermission p) => new(
        p.Id, p.ReservationId, p.ParkingId, p.PlateNumber,
        p.EntryFrom, p.EntryTo, p.Status, p.Presence, p.UpdatedAt);
}
