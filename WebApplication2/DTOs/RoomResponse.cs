namespace WebApplication2.DTOs;

public record RoomResponse(
    string Id,
    bool HasTv,
    WardsResponse Wards);